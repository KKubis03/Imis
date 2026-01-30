namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Microsoft.EntityFrameworkCore;

    public class InvoiceService
    {
        protected readonly MyDbContext _context;
        protected readonly PriceListService _priceListService;
        const string DraftStatusName = "Draft";
        const string IssuedStatusName = "Issued";
        const string PaidStatusName = "Paid";
        const string CancelledStatusName = "Cancelled";
        public InvoiceService(MyDbContext context, PriceListService priceListService)
        {
            _context = context;
            _priceListService = priceListService;
        }
        public async Task<InvoiceDto?> GetByIdAsync(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.InvoiceStatus)
                .Include(i => i.Discount)
                .Include(i => i.Appointment)
                .Include(i => i.PaymentMethod)
                .Include(i => i.InvoiceDetail).Where(i => i.IsActive)
                .Include(i => i.InvoiceItems.Where(ii => ii.IsActive))
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);
            return invoice == null ? null : ToDto(invoice);
        }
        public async Task<IEnumerable<InvoiceSummaryDto>> GetAllAsync(string? searchInput)
        {
            var query = _context.Invoices
                .Include(i => i.InvoiceStatus)
                .Include(i => i.Discount)
                .Include(i => i.Appointment)
                .Include(i => i.PaymentMethod)
                .Include(i => i.InvoiceDetail).Where(i => i.IsActive)
                .Include(i => i.InvoiceItems.Where(ii => ii.IsActive))
                .Where(p => p.IsActive);
            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();
                query = query.Where(d =>
                    d.InvoiceNumber.ToLower().Contains(searchInput));
            }
            var invoices = await query.ToListAsync();
            return invoices.Select(ToSummaryDto);
        }
        public async Task<InvoiceDto> CreateAsync(NewInvoiceDto newInvoiceDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var invoice = new Invoice
                {
                    DiscountId = newInvoiceDto.DiscountId,
                    IssueDate = newInvoiceDto.IssueDate,
                    DueDate = newInvoiceDto.DueDate,
                    InvoiceStatusId = 1,
                    InvoiceNumber = "",
                    PaymentMethodId = newInvoiceDto.PaymentMethodId,
                    Currency = newInvoiceDto.Currency,
                    IsActive = true,
                    CreationDateTime = DateTime.Now
                };

                invoice.InvoiceDetail = new InvoiceDetail
                {
                    BuyerName = newInvoiceDto.BuyerName,
                    BuyerAddress = newInvoiceDto.BuyerAddress,
                    BuyerTaxId = newInvoiceDto.BuyerTaxId,
                    SellerName = "Twoja Firma Sp. z o.o.",
                    SellerAddress = "ul. Programistów 1, 00-001 Warszawa",
                    SellerTaxId = "1234567890",
                    SellerBankAccount = "12 3456 7890 1234 5678 9012 3456",
                    SellerBankName = "Bank Programistów",
                    CreationDateTime = DateTime.Now,
                    IsActive = true
                };

                // 4. DODAJEMY POZYCJĘ (Na podstawie usługi z wizyty)
                foreach (var invoiceItem in newInvoiceDto.Items)
                {
                    invoice.InvoiceItems.Add(new InvoiceItem
                    {
                        Name = invoiceItem.Name,
                        Quantity = invoiceItem.Quantity,
                        UnitPrice = invoiceItem.UnitPrice,
                        VatRate = invoiceItem.VatRate,
                        Unit = invoiceItem.Unit,
                        CreationDateTime = DateTime.Now,
                        IsActive = true
                    });
                }

                // 5. OBLICZAMY SUMY
                decimal discountPercentage = 0;
                if (invoice.DiscountId.HasValue)
                {
                    var discount = await _context.Discounts
                        .FirstOrDefaultAsync(d => d.Id == invoice.DiscountId.Value);

                    if (discount != null)
                    {
                        discountPercentage = discount.Percentage;
                        invoice.Discount = discount;
                    }
                }

                CalculateTotals(invoice, discountPercentage);

                // 6. ZAPIS DO BAZY
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();

                // 7. GENEROWANIE NUMERU
                invoice.InvoiceNumber = $"FV/{DateTime.Now:yyyyMMdd}/{invoice.Id}";
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return await GetByIdAsync(invoice.Id);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        // Update invoice only if it is in Draft status
        public async Task<InvoiceDto> UpdateAsync(EditInvoiceDto editInvoiceDto)
        {
            if (!await IsInvoiceInDraftStatus(editInvoiceDto.Id))
            {
                throw new InvalidOperationException("Only invoices in Draft status can be edited.");
            }
            var invoice = await _context.Invoices.FindAsync(editInvoiceDto.Id);
            if (invoice == null || !invoice.IsActive)
            {
                throw new KeyNotFoundException($"Invoice with id {editInvoiceDto.Id} not found.");
            }
            invoice.IssueDate = editInvoiceDto.IssueDate;
            invoice.DueDate = editInvoiceDto.DueDate;
            invoice.PaymentMethodId = editInvoiceDto.PaymentMethodId;
            invoice.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return await GetByIdAsync(invoice.Id) ?? throw new Exception("Invoice update failed");
        }

        // Update InvoiceItems
        public async Task<InvoiceDto> UpdateInvoiceItemsAsync(int invoiceId, List<NewInvoiceItemDto> newItems)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Sprawdź status (tylko Draft można edytować)
                if (!await IsInvoiceInDraftStatus(invoiceId))
                    throw new InvalidOperationException("Only invoices in Draft status can be edited.");

                // 2. Pobierz fakturę wraz z pozycjami
                var invoice = await _context.Invoices
                    .Include(i => i.InvoiceItems)
                    .Include(i => i.Discount) // Potrzebny do ponownego przeliczenia
                    .FirstOrDefaultAsync(i => i.Id == invoiceId && i.IsActive);

                if (invoice == null) throw new KeyNotFoundException("Invoice not found.");

                // 3. Usuń stare pozycje (Soft Delete)
                foreach (var oldItem in invoice.InvoiceItems.Where(ii => ii.IsActive))
                {
                    oldItem.IsActive = false;
                    oldItem.DeleteDateTime = DateTime.Now;
                }

                // 4. Dodaj nowe pozycje z DTO
                foreach (var itemDto in newItems)
                {
                    invoice.InvoiceItems.Add(new InvoiceItem
                    {
                        Name = itemDto.Name,
                        Quantity = itemDto.Quantity,
                        UnitPrice = itemDto.UnitPrice,
                        VatRate = itemDto.VatRate,
                        Unit = itemDto.Unit,
                        CreationDateTime = DateTime.Now,
                        IsActive = true
                    });
                }

                // 5. Przelicz sumy od nowa (używamy Twojej wspólnej metody)
                decimal discountPercentage = invoice.Discount?.Percentage ?? 0;
                CalculateTotals(invoice, discountPercentage);

                // 6. Zapisz zmiany
                invoice.EditDateTime = DateTime.Now;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return await GetByIdAsync(invoice.Id) ?? throw new Exception("Error during data refresh");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Update Invoice Buyer Details
        public async Task<InvoiceDto> UpdateInvoiceBuyerDetailsAsync(int invoiceId, EditInvoiceBuyerDto invoiceBuyerDto)
        {
            // 1. Sprawdź status (Draft lock)
            if (!await IsInvoiceInDraftStatus(invoiceId))
                throw new InvalidOperationException("Only invoices in Draft status can be edited.");

            // 2. Pobierz fakturę
            var invoice = await _context.Invoices
                .Include(i => i.InvoiceDetail)
                .FirstOrDefaultAsync(i => i.Id == invoiceId && i.IsActive);

            if (invoice == null)
                throw new KeyNotFoundException($"Invoice not found");

            var now = DateTime.UtcNow;

            // 3. Obsługa detali (Update lub Create jeśli ich brak)
            if (invoice.InvoiceDetail == null)
            {
                invoice.InvoiceDetail = new InvoiceDetail
                {
                    InvoiceId = invoice.Id,
                    CreationDateTime = now,
                    IsActive = true
                };
            }

            // Mapowanie danych
            invoice.InvoiceDetail.BuyerName = invoiceBuyerDto.Name;
            invoice.InvoiceDetail.BuyerAddress = invoiceBuyerDto.Address;
            invoice.InvoiceDetail.BuyerTaxId = invoiceBuyerDto.TaxId;
            invoice.InvoiceDetail.EditDateTime = now;

            invoice.EditDateTime = now;

            // 4. Zapis
            await _context.SaveChangesAsync();

            return await GetByIdAsync(invoice.Id)
                   ?? throw new Exception("Error during data refresh.");
        }

        // Delete invoice (soft delete)
        public async Task<bool> DeleteAsync(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.InvoiceItems)
                .Include(i => i.InvoiceDetail)
                .FirstOrDefaultAsync(i => i.Id == id && i.IsActive);

            if (invoice == null || !invoice.IsActive)
            {
                throw new KeyNotFoundException($"Invoice with id {id} not found.");
            }

            var now = DateTime.UtcNow;

            invoice.IsActive = false;
            invoice.DeleteDateTime = now;

            if (invoice.InvoiceDetail != null)
            {
                invoice.InvoiceDetail.IsActive = false;
                invoice.InvoiceDetail.DeleteDateTime = now;
            }

            foreach (var item in invoice.InvoiceItems)
            {
                item.IsActive = false;
                item.DeleteDateTime = now;
            }

            await _context.SaveChangesAsync();
            return true;
        }
        // Function to update invoice status
        public async Task<bool> UpdateInvoiceStatus(int invoiceId, int statusId)
        {
            var invoice = await _context.Invoices.FindAsync(invoiceId);
            if (invoice == null || !invoice.IsActive)
            {
                throw new KeyNotFoundException($"Invoice with id {invoiceId} not found.");
            }

            if (statusId == 4)
            {
                invoice.PaymentDate = DateOnly.FromDateTime(DateTime.UtcNow);
            }
            invoice.InvoiceStatusId = statusId;
            invoice.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<int> GetInvoiceIdByAppointmentId(int appointmentId)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(i => i.AppointmentId == appointmentId && i.IsActive);
            if (invoice == null)
            {
                throw new KeyNotFoundException($"Invoice for appointment id {appointmentId} not found.");
            }
            return invoice.Id;
        }

        public async Task<InvoiceDto> CreateInvoiceFromAppointmentAsync(NewInvoiceByAppointmentId newInvoiceDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Pobierz dane wizyty wraz z klientem i usługą
                // (Dostosuj Include do swoich nazw w modelu Appointment)
                var appointment = await _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.AppointmentType)
                    .FirstOrDefaultAsync(a => a.Id == newInvoiceDto.AppointmentId);

                if (appointment == null) throw new Exception("Wizyta nie istnieje.");

                // Opcjonalnie: sprawdź czy faktura już nie istnieje
                if (await _context.Invoices.AnyAsync(i => i.AppointmentId == newInvoiceDto.AppointmentId && i.IsActive))
                    throw new Exception("Faktura do tej wizyty została już wystawiona.");

                // 2. TWORZYMY NAGŁÓWEK
                var invoice = new Invoice
                {
                    AppointmentId = newInvoiceDto.AppointmentId,
                    DiscountId = newInvoiceDto.DiscountId,
                    IssueDate = newInvoiceDto.IssueDate,
                    DueDate = newInvoiceDto.DueDate,
                    InvoiceStatusId = 1,
                    InvoiceNumber = "",
                    PaymentMethodId = newInvoiceDto.PaymentMethodId,
                    Currency = newInvoiceDto.Currency,
                    IsActive = true,
                    CreationDateTime = DateTime.Now
                };

                // 3. DODAJEMY DETALE (Snapshot z danych klienta i Twojej firmy)
                invoice.InvoiceDetail = new InvoiceDetail
                {
                    BuyerName = $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
                    BuyerAddress = "", // DO ZROBIUENA address
                    BuyerTaxId = "", // Do zrobienia TaxId
                    SellerName = "Twoja Firma Sp. z o.o.",
                    SellerAddress = "ul. Programistów 1, 00-001 Warszawa",
                    SellerTaxId = "1234567890",
                    SellerBankAccount = "12 3456 7890 1234 5678 9012 3456",
                    SellerBankName = "Bank Programistów",
                    CreationDateTime = DateTime.Now,
                    IsActive = true
                };

                // 4. DODAJEMY POZYCJĘ (Na podstawie usługi z wizyty)
                var item = new InvoiceItem
                {
                    Name = appointment.AppointmentType.Name,
                    Quantity = 1,
                    UnitPrice = await _priceListService.GetPriceByAppointmentTypeId(appointment.AppointmentTypeId),
                    VatRate = 23, // Możesz trzymać stawkę VAT w modelu Service
                    Unit = "usł.",
                    CreationDateTime = DateTime.Now,
                    IsActive = true
                };
                invoice.InvoiceItems.Add(item);

                // 5. OBLICZAMY SUMY
                decimal discountPercentage = 0;
                if (invoice.DiscountId.HasValue)
                {
                    var discount = await _context.Discounts
                        .FirstOrDefaultAsync(d => d.Id == invoice.DiscountId.Value);

                    if (discount != null)
                    {
                        discountPercentage = discount.Percentage;
                        invoice.Discount = discount;
                    }
                }

                CalculateTotals(invoice, discountPercentage);

                // 6. ZAPIS DO BAZY
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();

                // 7. GENEROWANIE NUMERU
                invoice.InvoiceNumber = $"FV/{DateTime.Now:yyyyMMdd}/{invoice.Id}";
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return await GetByIdAsync(invoice.Id);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        private void CalculateTotals(Invoice invoice, decimal discountPercentage)
        {
            // Pobieramy listę invoiceItems
            var invoiceItems = invoice.InvoiceItems.Where(item => item.IsActive);

            // 1. Suma bazowa Netto (przed rabatem)
            decimal totalNetBeforeDiscount = invoiceItems.Sum(item => item.Quantity * item.UnitPrice);

            if (totalNetBeforeDiscount <= 0) return;

            // 2. Wyliczenie kwoty rabatu dla całej faktury
            decimal totalDiscountAmount = Math.Round(totalNetBeforeDiscount * (discountPercentage / 100), 2);
            invoice.TotalDiscountAmount = totalDiscountAmount;

            // 3. Ostateczne Netto całej faktury
            invoice.TotalNet = totalNetBeforeDiscount - totalDiscountAmount;

            // 4. Obliczanie VAT metodą proporcjonalną
            // Wyliczamy współczynnik: ile "zostaje" z każdej złotówki po rabacie
            // Przykład: rabat 10% -> współczynnik 0.90
            decimal discountFactor = invoice.TotalNet / totalNetBeforeDiscount;

            decimal accumulatedVat = 0;

            foreach (var item in invoiceItems)
            {
                // Obliczamy netto pozycji po uwzględnieniu jej części rabatu
                decimal itemNetAfterDiscount = (item.Quantity * item.UnitPrice) * discountFactor;

                // Liczymy VAT od tej konkretnej, obniżonej kwoty
                decimal itemVatValue = itemNetAfterDiscount * (item.VatRate / 100);

                accumulatedVat += itemVatValue;
            }

            // 5. Zapisujemy zsumowany VAT i Brutto (z zaokrągleniem na końcu)
            invoice.TotalVat = Math.Round(accumulatedVat, 2);
            invoice.TotalGross = Math.Round(invoice.TotalNet + invoice.TotalVat, 2);
        }

        private static InvoiceSummaryDto ToSummaryDto(Invoice invoice)
        {
            return new InvoiceSummaryDto
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,
                PaymentDate = invoice.PaymentDate ?? null,
                StatusName = invoice.InvoiceStatus.StatusName,
                TotalGross = invoice.TotalGross,
                Currency = invoice.Currency
            };
        }


        // Convert Invoice to InvoiceDto
        private static InvoiceDto ToDto(Invoice invoice)
        {
            return new InvoiceDto
            {
                Id = invoice.Id,
                AppointmentId = invoice.AppointmentId ?? null,
                StatusName = invoice.InvoiceStatus.StatusName,
                DiscountPercentage = invoice.Discount?.Percentage ?? 0,
                DiscountName = invoice.Discount?.Name ?? string.Empty,
                InvoiceNumber = invoice.InvoiceNumber,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,
                PaymentDate = invoice.PaymentDate ?? null,
                PaymentMethodName = invoice.PaymentMethod.MethodName ?? string.Empty,
                TotalNet = invoice.TotalNet,
                TotalVat = invoice.TotalVat,
                TotalGross = invoice.TotalGross,
                TotalDiscountAmount = invoice.TotalDiscountAmount,
                Currency = invoice.Currency,
                Items = invoice.InvoiceItems
                    .Where(ii => ii.IsActive)
                    .Select(ii => new InvoiceItemDto
                    {
                        Name = ii.Name,
                        Quantity = ii.Quantity,
                        UnitPrice = ii.UnitPrice,
                        VatRate = ii.VatRate,
                        Unit = ii.Unit
                    }).ToList(),
                InvoiceDetails = invoice.InvoiceDetail == null ? null : new InvoiceDetailDto
                {
                    Id = invoice.InvoiceDetail.Id,
                    SellerName = invoice.InvoiceDetail.SellerName,
                    SellerAddress = invoice.InvoiceDetail.SellerAddress,
                    SellerTaxId = invoice.InvoiceDetail.SellerTaxId,
                    SellerBankAccount = invoice.InvoiceDetail.SellerBankAccount,
                    SellerBankName = invoice.InvoiceDetail.SellerBankName,
                    BuyerName = invoice.InvoiceDetail.BuyerName,
                    BuyerAddress = invoice.InvoiceDetail.BuyerAddress,
                    BuyerTaxId = invoice.InvoiceDetail.BuyerTaxId,
                }
            };
        }
        // Function to generate invoice number
        private async Task GenerateInvoiceNumber(Invoice invoice)
        {
            invoice.InvoiceNumber = $"FV/{DateTime.Now:yyyyMMdd}/{invoice.Id}";
            await _context.SaveChangesAsync();
        }
        // Helper method to check if invoice is in Draft status
        private async Task<bool> IsInvoiceInDraftStatus(int invoiceId)
        {
            var statusName = await _context.Invoices
                .Where(i => i.Id == invoiceId && i.IsActive)
                .Select(i => i.InvoiceStatus.StatusName)
                .FirstOrDefaultAsync();
            if (statusName == null) return false;
            return statusName == DraftStatusName;
        }
    }
}

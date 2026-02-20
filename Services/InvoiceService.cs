namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Constants;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.EntityFrameworkCore;
    using SelectPdf;
    using System;
    using System.Text;

    public class InvoiceService :
        BaseService<Invoice, InvoiceDto, InvoiceSummaryDto, NewInvoiceDto, EditInvoiceDto, InvoiceQueryParameters, LookupDto>
    {

        protected readonly PriceListService _priceListService;

        protected readonly TemplateService _templateService;

        protected readonly SettingService _settingService;

        public InvoiceService(
            MyDbContext dbContext,
            PriceListService priceListService,
            TemplateService TemplateService,
            SettingService settingService) : base(dbContext)
        {
            _priceListService = priceListService;
            _templateService = TemplateService;
            _settingService = settingService;
        }

        public override async Task<ServiceResult<InvoiceDto>> GetByIdAsync(int id)
        {
            try
            {
                var invoice = await _context.Invoices
                    .Include(invoice => invoice.InvoiceStatus)
                    .Include(invoice => invoice.Discount)
                    .Include(invoice => invoice.Appointment)
                    .Include(invoice => invoice.PaymentMethod)
                    .Include(invoice => invoice.InvoiceDetail)
                    .Include(invoice => invoice.InvoiceItems.Where(invoiceItems => invoiceItems.IsActive))
                    .Where(invoice => invoice.Id == id && invoice.IsActive)
                    .Select(invoice => new InvoiceDto
                    {
                        Id = invoice.Id,
                        AppointmentId = invoice.AppointmentId ?? null,
                        StatusName = invoice.InvoiceStatus.StatusName,
                        DiscountPercentage = invoice.Discount == null ? 0 : invoice.Discount.Percentage,
                        DiscountName = invoice.Discount == null ? string.Empty : invoice.Discount.Name,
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
                            .Where(invoiceItems => invoiceItems.IsActive)
                            .Select(invoiceItems => new InvoiceItemDto
                            {
                                Id = invoiceItems.Id,
                                Name = invoiceItems.Name,
                                Quantity = invoiceItems.Quantity,
                                UnitPrice = invoiceItems.UnitPrice,
                                VatRate = invoiceItems.VatRate,
                                Unit = invoiceItems.Unit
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
                    })
                    .FirstOrDefaultAsync();

                if (invoice == null)
                {
                    return ServiceResult<InvoiceDto>
                        .Failure("Invoice not found.");
                }
                return ServiceResult<InvoiceDto>
                    .Ok(invoice, "Invoice retrieved successfullly.");
            }
            catch (Exception)
            {
                return ServiceResult<InvoiceDto>
                    .Failure("An error occurred while retrieving the invoice.");
            }
        }

        public override async Task<ServiceResult<PagedResult<InvoiceSummaryDto>>> GetAllPagedAsync(InvoiceQueryParameters parameters)
        {
            try
            {
                var query = _context.Invoices
                    .Where(a => a.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(invoice =>
                        invoice.InvoiceNumber.Contains(search));
                }

                if (parameters.StatusId.HasValue)
                {
                    query = query.Where(invoice => invoice.InvoiceStatusId == parameters.StatusId.Value);
                }

                if (parameters.TotalGrossMin.HasValue)
                {
                    query = query.Where(invoice => invoice.TotalGross >= parameters.TotalGrossMin.Value);
                }

                if (parameters.TotalGrossMax.HasValue)
                {
                    query = query.Where(invoice => invoice.TotalGross <= parameters.TotalGrossMax.Value);
                }

                if (parameters.IssueDate.HasValue)
                {
                    query = query.Where(invoice => invoice.IssueDate == parameters.IssueDate.Value);
                }

                if (parameters.DueDate.HasValue)
                {
                    query = query.Where(invoice => invoice.DueDate == parameters.DueDate.Value);
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "issuedate" => isDesc ? query.OrderByDescending(invoice => invoice.IssueDate) : query.OrderBy(invoice => invoice.IssueDate),
                        "duedate" => isDesc ? query.OrderByDescending(invoice => invoice.DueDate) : query.OrderBy(invoice => invoice.DueDate),
                        "invoicenumber" => isDesc ? query.OrderByDescending(invoice => invoice.InvoiceNumber) : query.OrderBy(invoice => invoice.InvoiceNumber),
                        "totalgross" => isDesc ? query.OrderByDescending(invoice => invoice.TotalGross) : query.OrderBy(invoice => invoice.TotalGross),
                        _ => query.OrderByDescending(invoice => invoice.Id)
                    };
                }
                else
                {
                    query = query.OrderByDescending(invoice => invoice.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(invoice => new InvoiceSummaryDto
                    {
                        Id = invoice.Id,
                        InvoiceNumber = invoice.InvoiceNumber,
                        IssueDate = invoice.IssueDate,
                        DueDate = invoice.DueDate,
                        PaymentDate = invoice.PaymentDate ?? null,
                        StatusName = invoice.InvoiceStatus.StatusName,
                        TotalGross = invoice.TotalGross,
                        Currency = invoice.Currency
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<InvoiceSummaryDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<InvoiceSummaryDto>>
                    .Ok(pagedResult, "Invoices retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<InvoiceSummaryDto>>
                    .Failure("An error occurred while retrieving invoices.");
            }
        }

        public override async Task<ServiceResult<InvoiceDto>> CreateAsync(NewInvoiceDto newInvoiceDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var sellerName = await _settingService.GetByKeyAsync("CLINIC_NAME");
            var sellerAddress = await _settingService.GetByKeyAsync("CLINIC_ADDRESS");
            var sellerTaxId = await _settingService.GetByKeyAsync("CLINIC_TAX_ID");
            var sellerBankAccount = await _settingService.GetByKeyAsync("CLINIC_BANK_ACCOUNT_NUMBER");
            var sellerBankName = await _settingService.GetByKeyAsync("CLINIC_BANK_NAME");

            int? appointmentId = newInvoiceDto.AppointmentId;

           if(appointmentId.HasValue)
            {
                if (!await IsAppointmentInStatusAllowingInvoice(appointmentId.Value))
                {
                    return ServiceResult<InvoiceDto>
                        .Failure("Invoice can only be created for appointments in Completed status.");
                }

                bool invoiceExists = await _context.Invoices
                    .AnyAsync(invoice => invoice.AppointmentId == appointmentId.Value && invoice.IsActive);

                if (invoiceExists)
                {
                    return ServiceResult<InvoiceDto>
                        .Failure("An active invoice already exists for this appointment.");
                }
            }

            try
            {
                var invoice = new Invoice
                {
                    DiscountId = newInvoiceDto.DiscountId,
                    IssueDate = newInvoiceDto.IssueDate,
                    DueDate = newInvoiceDto.DueDate,
                    AppointmentId = appointmentId,
                    InvoiceStatusId = 1,
                    InvoiceNumber = "",
                    PaymentMethodId = newInvoiceDto.PaymentMethodId,
                    Currency = DefaultSettingsKeys.InvoiceCurrency,
                    IsActive = true,
                    CreationDateTime = DateTime.Now
                };

                invoice.InvoiceDetail = new InvoiceDetail
                {
                    BuyerName = newInvoiceDto.BuyerName,
                    BuyerAddress = newInvoiceDto.BuyerAddress,
                    BuyerTaxId = newInvoiceDto.BuyerTaxId,
                    SellerName = sellerName.Data ?? "Your Company Name",
                    SellerAddress = sellerAddress.Data ?? "Your Company address",
                    SellerTaxId = sellerTaxId.Data ?? "Your Company TaxId",
                    SellerBankAccount = sellerBankAccount.Data ?? "Your Company bank account",
                    SellerBankName = sellerBankName.Data ?? "Your Company bank name",
                    CreationDateTime = DateTime.Now,
                    IsActive = true
                };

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

                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();

                invoice.InvoiceNumber = $"FV/{DateTime.Now:yyyyMMdd}/{invoice.Id}";
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetByIdAsync(invoice.Id);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ServiceResult<InvoiceDto>
                    .Failure("An error occurred while creating the invoice.");
            }
        }

        public override async Task<ServiceResult<InvoiceDto>> UpdateAsync(EditInvoiceDto editInvoiceDto)
        {
            if (!await IsInvoiceInDraftStatus(editInvoiceDto.Id))
            {
                return ServiceResult<InvoiceDto>
                    .Failure("Only invoices in Draft status can be edited.");
            }

            var invoice = await _context.Invoices.FindAsync(editInvoiceDto.Id);

            if (invoice == null || !invoice.IsActive)
            {
                return ServiceResult<InvoiceDto>
                    .Failure("Invoice not found.");
            }

            try
            {
                invoice.IssueDate = editInvoiceDto.IssueDate;
                invoice.DueDate = editInvoiceDto.DueDate;
                invoice.PaymentMethodId = editInvoiceDto.PaymentMethodId;
                invoice.DiscountId = editInvoiceDto.DiscountId;
                invoice.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return await GetByIdAsync(invoice.Id);
            }
            catch (Exception)
            {
                return ServiceResult<InvoiceDto>
                    .Failure("An error occurred while updating the invoice.");
            }

        }

        public async Task<ServiceResult<InvoiceDto>> UpdateInvoiceItemsAsync(int invoiceId, List<NewInvoiceItemDto> newItems)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (!await IsInvoiceInDraftStatus(invoiceId))
                {
                    return ServiceResult<InvoiceDto>
                        .Failure("Only invoices in Draft status can be edited.");
                }

                var invoice = await _context.Invoices
                    .Include(invoice => invoice.InvoiceItems)
                    .Include(invoice => invoice.Discount)
                    .FirstOrDefaultAsync(invoice => invoice.Id == invoiceId && invoice.IsActive);

                if (invoice == null)
                {
                    return ServiceResult<InvoiceDto>
                        .Failure("Invoice not found.");
                }

                foreach (var oldItem in invoice.InvoiceItems.Where(invoiceItem => invoiceItem.IsActive))
                {
                    oldItem.IsActive = false;
                    oldItem.DeleteDateTime = DateTime.Now;
                }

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

                decimal discountPercentage = invoice.Discount?.Percentage ?? 0;
                CalculateTotals(invoice, discountPercentage);

                invoice.EditDateTime = DateTime.Now;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                try
                {
                    return await GetByIdAsync(invoice.Id);
                }
                catch (Exception)
                {
                    return ServiceResult<InvoiceDto>
                        .Failure("Error during data refresh after update.");
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ServiceResult<InvoiceDto>
                    .Failure("An error occurred while updating invoice items.");
            }
        }

        public async Task<ServiceResult<InvoiceDto>> UpdateInvoiceBuyerDetailsAsync(int invoiceId, EditInvoiceBuyerDto invoiceBuyerDto)
        {
            try
            {
                if (!await IsInvoiceInDraftStatus(invoiceId))
                {
                    return ServiceResult<InvoiceDto>
                            .Failure("Only invoices in Draft status can be edited.");
                }

                var invoice = await _context.Invoices
                    .Include(invoice => invoice.InvoiceDetail)
                    .FirstOrDefaultAsync(invoice => invoice.Id == invoiceId && invoice.IsActive);

                if (invoice == null)
                {
                    return ServiceResult<InvoiceDto>
                        .Failure("Invoice not found.");
                }

                var now = DateTime.UtcNow;

                if (invoice.InvoiceDetail == null)
                {
                    invoice.InvoiceDetail = new InvoiceDetail
                    {
                        InvoiceId = invoice.Id,
                        CreationDateTime = now,
                        IsActive = true
                    };
                }

                invoice.InvoiceDetail.BuyerName = invoiceBuyerDto.Name;
                invoice.InvoiceDetail.BuyerAddress = invoiceBuyerDto.Address;
                invoice.InvoiceDetail.BuyerTaxId = invoiceBuyerDto.TaxId;
                invoice.InvoiceDetail.EditDateTime = now;

                invoice.EditDateTime = now;

                await _context.SaveChangesAsync();

                try
                {
                    return await GetByIdAsync(invoice.Id);
                }
                catch (Exception)
                {
                    return ServiceResult<InvoiceDto>
                        .Failure("Error during data refresh after update.");
                }
            }
            catch (Exception)
            {
                return ServiceResult<InvoiceDto>
                    .Failure("An error occurred while updating invoice buyer details.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var invoice = await _context.Invoices
                    .Include(invoice => invoice.InvoiceItems)
                    .Include(invoice => invoice.InvoiceDetail)
                    .FirstOrDefaultAsync(invoice => invoice.Id == id && invoice.IsActive);

                if (invoice == null)
                {
                    return ServiceResult
                        .Failure("Invoice not found.");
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

                return ServiceResult.Ok("Invoice has been deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the invoice.");
            }
        }

        public async Task<ServiceResult> UpdateInvoiceStatus(int invoiceId, string statusName)
        {
            try
            {
                int statusId = await _context.InvoiceStatuses
                    .Where(status => status.StatusName == statusName)
                    .Select(status => status.Id)
                    .FirstOrDefaultAsync();

                var invoice = await _context.Invoices
                    .FirstOrDefaultAsync(invoice => invoice.Id == invoiceId && invoice.IsActive);

                if (invoice == null || !invoice.IsActive)
                {
                    return ServiceResult
                        .Failure("Invoice not found.");
                }

                if (statusName == DefaultSettingsKeys.InvoicePaidStatusName)
                {
                    invoice.PaymentDate = DateOnly.FromDateTime(DateTime.UtcNow);
                }

                invoice.InvoiceStatusId = statusId;
                invoice.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Invoice status has been updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while updating the invoice status.");
            }
        }

        public async Task<ServiceResult<int>> GetInvoiceIdByAppointmentId(int appointmentId)
        {
            try
            {
                var invoice = await _context.Invoices
                    .FirstOrDefaultAsync(invoice => invoice.AppointmentId == appointmentId && invoice.IsActive);

                if (invoice == null)
                {
                    return ServiceResult<int>
                        .Failure("Invoice not found for the given appointment.");
                }

                return ServiceResult<int>
                    .Ok(invoice.Id, "Invoice ID retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<int>
                    .Failure("An error occurred while retrieving the invoice ID.");
            }
        }

        public async Task<ServiceResult<byte[]>> GeneratePdfAsync(int invoiceId)
        {
            try
            {
                var defaultInvoiceTemplate = await _settingService.GetByKeyAsync(DefaultSettingsKeys.DefaultInvoiceTemplate);


                if (string.IsNullOrEmpty(defaultInvoiceTemplate.Data))
                {
                    return ServiceResult<byte[]>
                        .Failure("Default Template not found. Make sure INVOICE_TEMPLATE key setting is set");
                }

                var htmlTemplate = await _templateService.GetHtmlContentByCodeAsync(defaultInvoiceTemplate.Data);

                if (string.IsNullOrEmpty(htmlTemplate.Data))
                {
                    return ServiceResult<byte[]>
                        .Failure("Invoice template not found. Make sure the template assigned to INVOICE_TEMPLATE setting exists and has HTML content");
                }

                var invoice = await GetByIdAsync(invoiceId);

                if (invoice == null || !invoice.Success || invoice.Data == null)
                {
                    return ServiceResult<byte[]>
                        .Failure("Invoice not found");
                }

                if (invoice.Data.StatusName != DefaultSettingsKeys.InvoiceIssuedStatusName
                    && invoice.Data.StatusName != DefaultSettingsKeys.InvoicePaidStatusName)
                {
                    return ServiceResult<byte[]>
                        .Failure("To generate PDF invoice must be in Issued or Paid status");
                }

                var activeItems = invoice.Data.Items;
                string finalHtml = htmlTemplate.Data;

                int markerPos = finalHtml.IndexOf("{{ItemN}}");

                if (markerPos != -1 && activeItems.Any())
                {
                    int startRow = finalHtml.LastIndexOf("<tr", markerPos);
                    int endRow = finalHtml.IndexOf("</tr>", markerPos) + 5;

                    if (startRow != -1 && endRow > startRow)
                    {
                        string rowTemplate = finalHtml.Substring(startRow, endRow - startRow);

                        StringBuilder sb = new StringBuilder();
                        foreach (var item in activeItems)
                        {
                            decimal itemNet = item.Quantity * item.UnitPrice;
                            decimal itemVat = itemNet * (item.VatRate / 100m);
                            decimal itemGross = itemNet + itemVat;

                            string filledRow = rowTemplate
                                .Replace("{{ItemN}}", item.Name)
                                .Replace("{{ItemQ}}", item.Quantity.ToString())
                                .Replace("{{ItemU}}", item.Unit)
                                .Replace("{{UnitPr}}", item.UnitPrice.ToString("N2"))
                                .Replace("{{VatR}}", $"{item.VatRate}%")
                                .Replace("{{Vat}}", itemVat.ToString("N2"))
                                .Replace("{{Gross}}", itemGross.ToString("N2"));

                            sb.Append(filledRow);
                        }

                        finalHtml = finalHtml.Replace(rowTemplate, sb.ToString());
                    }
                }

                finalHtml = finalHtml
                    .Replace("{{INVOICENR}}", invoice.Data.InvoiceNumber)
                    .Replace("{{INVOICENR}}", invoice.Data.InvoiceNumber)
                    .Replace("{{InvoiceNumber}}", invoice.Data.InvoiceNumber)
                    .Replace("{{ISSUEDATE}}", invoice.Data.IssueDate.ToString("dd.MM.yyyy"))
                    .Replace("{{DUEDATE}}", invoice.Data.DueDate.ToString("dd.MM.yyyy"))
                    .Replace("{{PAYMENTMETHOD}}", invoice.Data.PaymentMethodName ?? "-")
                    .Replace("{{PaymentDate}}", invoice.Data.PaymentDate?.ToString("dd.MM.yyyy") ?? "-")
                    .Replace("{{SellerName}}", invoice.Data.InvoiceDetails?.SellerName)
                    .Replace("{{SellerAddress}}", invoice.Data.InvoiceDetails?.SellerAddress)
                    .Replace("{{SellerTaxId}}", invoice.Data.InvoiceDetails?.SellerTaxId)
                    .Replace("{{SellerBankName}}", invoice.Data.InvoiceDetails?.SellerBankName)
                    .Replace("{{SellerBankAccount}}", invoice.Data.InvoiceDetails?.SellerBankAccount)
                    .Replace("{{BuyerName}}", invoice.Data.InvoiceDetails?.BuyerName)
                    .Replace("{{BuyerAddress}}", invoice.Data.InvoiceDetails?.BuyerAddress)
                    .Replace("{{BuyerTaxId}}", invoice.Data.InvoiceDetails?.BuyerTaxId)
                    .Replace("{{TotalNet}}", invoice.Data.TotalNet.ToString("N2"))
                    .Replace("{{TotalVat}}", invoice.Data.TotalVat.ToString("N2"))
                    .Replace("{{DiscountAmount}}", invoice.Data.TotalDiscountAmount.ToString("N2"))
                    .Replace("{{TotalGross}}", invoice.Data.TotalGross.ToString("N2"));

                HtmlToPdf converter = new HtmlToPdf();

                converter.Options.WebPageFixedSize = false;
                converter.Options.InternalLinksEnabled = false;
                converter.Options.ExternalLinksEnabled = false;
                converter.Options.MinPageLoadTime = 0;
                converter.Options.MaxPageLoadTime = 30;
                converter.Options.PdfPageSize = PdfPageSize.A4;
                converter.Options.MarginLeft = 15;
                converter.Options.MarginRight = 15;
                converter.Options.MarginTop = 15;
                converter.Options.MarginBottom = 15;

                PdfDocument doc = converter.ConvertHtmlString(finalHtml);
                byte[] pdfBytes = doc.Save();
                doc.Close();

                return ServiceResult<byte[]>
                    .Ok(pdfBytes, "PDF generated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<byte[]>
                    .Failure("An error occurred while generating the PDF.");
            }
        }

        private void CalculateTotals(Invoice invoice, decimal discountPercentage)
        {
            var invoiceItems = invoice.InvoiceItems.Where(item => item.IsActive);

            decimal totalNetBeforeDiscount = invoiceItems.Sum(item => item.Quantity * item.UnitPrice);

            if (totalNetBeforeDiscount <= 0) return;

            decimal totalDiscountAmount = Math.Round(totalNetBeforeDiscount * (discountPercentage / 100), 2);
            invoice.TotalDiscountAmount = totalDiscountAmount;

            invoice.TotalNet = totalNetBeforeDiscount - totalDiscountAmount;

            decimal discountFactor = invoice.TotalNet / totalNetBeforeDiscount;

            decimal accumulatedVat = 0;

            foreach (var item in invoiceItems)
            {
                decimal itemNetAfterDiscount = (item.Quantity * item.UnitPrice) * discountFactor;

                decimal itemVatValue = itemNetAfterDiscount * (item.VatRate / 100);

                accumulatedVat += itemVatValue;
            }

            invoice.TotalVat = Math.Round(accumulatedVat, 2);
            invoice.TotalGross = Math.Round(invoice.TotalNet + invoice.TotalVat, 2);
        }

        private async Task<bool> IsInvoiceInDraftStatus(int invoiceId)
        {
            var statusName = await _context.Invoices
                .Where(invoice => invoice.Id == invoiceId && invoice.IsActive)
                .Select(invoice => invoice.InvoiceStatus.StatusName)
                .FirstOrDefaultAsync();

            if (statusName == null) return false;

            return statusName == DefaultSettingsKeys.InvoiceDraftStatusName;
        }

        private async Task<bool> IsAppointmentInStatusAllowingInvoice(int appointmentId)
        {
            string allowedStatus = DefaultSettingsKeys.AppointmentCompletedStatusName;

            var statusName = await _context.Appointments
                .Where(appointment => appointment.Id == appointmentId)
                .Select(appointment => appointment.AppointmentStatus.StatusName)
                .FirstOrDefaultAsync();

            if (statusName == null) return false;

            if (statusName != allowedStatus)
            {
                return false;
            }
            return true;
        }
    }
}

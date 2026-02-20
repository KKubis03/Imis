using Imis.Data.Models;
using Imis.Data.Models.Constants;
using Imis.Data.Models.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class ManagerService
    {
        protected readonly MyDbContext _context;

        public ManagerService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<ManagerStatsDto>> GetManagerStatsAsync(StatsRangeEnum scope)
        {
            try
            {
                var (startDate, endDate) = GetDateRange(scope);

                var appointmentsQuery = await _context.Appointments
                    .Where(appointment => appointment.AppointmentDate >= startDate && appointment.AppointmentDate <= endDate && appointment.IsActive)
                    .Select(appointment => new
                    {
                        Status = appointment.AppointmentStatus.StatusName
                    })
                    .ToListAsync();

                int planned = appointmentsQuery.Count(appointment => appointment.Status == DefaultSettingsKeys.AppointmentPlannedStatusName);
                int completed = appointmentsQuery.Count(appointment => appointment.Status == DefaultSettingsKeys.AppointmentCompletedStatusName);
                int cancelled = appointmentsQuery.Count(appointment => appointment.Status == DefaultSettingsKeys.AppointmentCancelledStatusName);
                int totalAppointments = appointmentsQuery.Count;

                var invoicesQuery = await _context.Invoices
                    .Include(invoice => invoice.InvoiceStatus)
                    .Where(invoice => invoice.IssueDate >= DateOnly.FromDateTime(startDate) &&
                        invoice.IssueDate <= DateOnly.FromDateTime(endDate) &&
                        invoice.IsActive)
                    .Select(invoice => new
                    {
                        Status = invoice.InvoiceStatus.StatusName,
                        Gross = invoice.TotalGross
                    })
                    .ToListAsync();

                int issued = invoicesQuery
                    .Count(invoice => invoice.Status == DefaultSettingsKeys.InvoiceIssuedStatusName);

                int paid = invoicesQuery
                    .Count(invoice => invoice.Status == DefaultSettingsKeys.InvoicePaidStatusName);

                int totalInvoices = invoicesQuery
                    .Count;

                decimal totalIncome = invoicesQuery
                    .Where(invoice => invoice.Status == DefaultSettingsKeys.InvoicePaidStatusName).Sum(invoice => invoice.Gross);

                var resultDto = new ManagerStatsDto
                {
                    PlannedAppointments = planned,
                    CompletedAppointments = completed,
                    CancelledAppointments = cancelled,
                    TotalAppointments = totalAppointments,
                    IssuedInvoices = issued,
                    PaidInvoices = paid,
                    TotalInvoices = totalInvoices,
                    TotalIncome = totalIncome
                };

                return ServiceResult<ManagerStatsDto>
                    .Ok(resultDto, "Manager stats retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<ManagerStatsDto>
                    .Failure("An error occurred while retrieving manager stats.");
            }
        }

        public async Task<ServiceResult<List<ChartDto>>> GetIncomeStatsAsync()
        {
            try
            {
                var now = DateTime.UtcNow;
                var twelveMonthsAgo = now.AddMonths(-11);

                var incomeData = await _context.Invoices
                    .Where(invoice => invoice.IsActive && invoice.InvoiceStatus.StatusName == DefaultSettingsKeys.InvoicePaidStatusName &&
                        invoice.IssueDate >= DateOnly.FromDateTime(new DateTime(twelveMonthsAgo.Year, twelveMonthsAgo.Month, 1)))
                    .ToListAsync();

                var result = Enumerable.Range(0, 12)
                    .Select(rangeNr => {
                        var date = twelveMonthsAgo.AddMonths(rangeNr);
                        var total = incomeData
                            .Where(inv => inv.IssueDate.Year == date.Year && inv.IssueDate.Month == date.Month)
                            .Sum(inv => inv.TotalGross);

                        return new ChartDto
                        {
                            Label = date.ToString("MMM"),
                            Value = total,
                        };
                    })
                    .ToList();

                return ServiceResult<List<ChartDto>>
                    .Ok(result, "Income stats retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<ChartDto>>
                    .Failure("An error occurred while retrieving income stats.");
            }
        }

        private (DateTime Start, DateTime End) GetDateRange(StatsRangeEnum scope)
        {
            var now = DateTime.UtcNow;
            DateTime startDate;
            DateTime endDate;

            switch (scope)
            {
                case StatsRangeEnum.Day:
                    startDate = now.Date;
                    endDate = startDate.AddDays(1).AddTicks(-1);
                    break;
                case StatsRangeEnum.Week:
                    int diff = (7 + (now.DayOfWeek - DayOfWeek.Monday)) % 7;
                    startDate = now.Date.AddDays(-1 * diff);
                    endDate = startDate.AddDays(7).AddTicks(-1);
                    break;
                case StatsRangeEnum.Month:
                    startDate = new DateTime(now.Year, now.Month, 1);
                    endDate = startDate.AddMonths(1).AddTicks(-1);
                    break;
                case StatsRangeEnum.Year:
                    startDate = new DateTime(now.Year, 1, 1);
                    endDate = startDate.AddYears(1).AddTicks(-1);
                    break;
                default:
                    startDate = now.Date;
                    endDate = startDate.AddDays(1).AddTicks(-1);
                    break;
            }

            return (startDate, endDate);
        }
    }
}

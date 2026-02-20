using Imis.Data.Models.Helpers;

namespace Imis.Data.Models.Dtos
{
    public class ManagerDashboardDto
    {
        public List<ChartDto> IncomeChartData { get; set; } = new List<ChartDto>();
    }
}

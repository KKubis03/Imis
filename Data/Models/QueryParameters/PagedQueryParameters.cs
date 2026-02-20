using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.QueryParameters
{
    public class PagedQueryParameters
    {
        public string? Search { get; set; }

        [Range(1, int.MaxValue)]
        public int PageNr { get; set; } = 1;

        [Range(1, 50)]
        public int PageSize { get; set; } = 10;

        public string? SortBy { get; set; } = null;

        public string? SortOrder { get; set; } = null;
    }
}

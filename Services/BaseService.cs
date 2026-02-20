using Imis.Data.Models;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.QueryParameters;

namespace Imis.Services
{
    /// <summary>
    /// Base service class for all services
    /// </summary>
    /// <typeparam name="ModelType">Type of Model</typeparam>
    /// <typeparam name="Dto"> Type of Dto</typeparam>
    /// <typeparam name="SummaryDto"> Type of Dto to display part data</typeparam>
    /// <typeparam name="NewDto"> Type of Dto to create model</typeparam>
    /// <typeparam name="EditDto"> Type of Dto to update model</typeparam>
    /// <typeparam name="TQuery"> Query parameters </typeparam>
    /// <typeparam name="LookupDto"> Type of dto for displaying list of objects eg. select list etc. </typeparam>
    public abstract class BaseService<ModelType, Dto, SummaryDto, NewDto, EditDto, TQuery, LookupDto>
        where ModelType : class
        where TQuery : PagedQueryParameters
    {
        protected readonly MyDbContext _context;

        public BaseService(MyDbContext context)
        {
            _context = context;
        }

        public abstract Task<ServiceResult<Dto>> GetByIdAsync(int id);

        public abstract Task<ServiceResult<Dto>> CreateAsync(NewDto dto);

        public abstract Task<ServiceResult<Dto>> UpdateAsync(EditDto dto);

        public abstract Task<ServiceResult> DeleteAsync(int id);

        public virtual Task<ServiceResult<PagedResult<SummaryDto>>> GetAllPagedAsync(TQuery query)
        {
            throw new NotImplementedException("This service does not implement method (GetAllPaged).");
        }

        public virtual Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            throw new NotImplementedException("This service does not implement method (GetLookup).");
        }
    }
}

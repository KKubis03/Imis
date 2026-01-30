using AutoMapper;
using Imis.Data.Models;

namespace Imis.Services
{
    /// <summary>
    /// Base service class for all services
    /// </summary>
    /// <typeparam name="ModelType">Type of Model</typeparam>
    /// <typeparam name="Dto"> Type of Dto</typeparam>
    /// <typeparam name="NewDto"> Type of Dto to create model</typeparam>
    /// <typeparam name="EditDto"> Type of Dto to update model</typeparam>
    public abstract class BaseService<ModelType, Dto, NewDto, EditDto>
    {
        protected readonly MyDbContext _context;
        public BaseService(MyDbContext context)
        {
            _context = context;
        }

        public abstract Task<Dto?> GetByIdAsync(int id);

        public abstract Task<IEnumerable<Dto>> GetAllAsync(string searchInput);

        public abstract Task<Dto> CreateAsync(NewDto dto);

        public abstract Task<Dto> UpdateAsync(EditDto dto);

        public abstract Task<bool> DeleteAsync(int id);
    }
}

using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface IServicePricesRepo
    {
        Task<IEnumerable<ServicePrices>> GetAllServicePricesAsync();
        
        // CRUD Methods
        Task<ServicePrices?> GetServicePriceByIdAsync(long id);
        Task<long> CreateServicePriceAsync(ServicePrices price);
        Task<int> UpdateServicePriceAsync(ServicePrices price, long id);
        Task<int> DeleteServicePriceAsync(long id);
    }
}

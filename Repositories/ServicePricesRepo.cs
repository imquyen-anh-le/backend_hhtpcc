using Dapper;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public class ServicePricesRepo : BaseRepo,IServicePricesRepo
    {
        public ServicePricesRepo(IConfiguration configuration) : base(configuration)
        {
        }

        public async Task<IEnumerable<ServicePrices>> GetAllServicePricesAsync()
        {
            using var con = Getconnection();
            string query = "select ServicePriceId,ServiceType,UnitPrice,Unit from ServicePrices ";
            var servicePrices = await con.QueryAsync<ServicePrices>(query);
            return servicePrices;
        }

        public async Task<ServicePrices?> GetServicePriceByIdAsync(long id)
        {
            return await GetByIDAsync<ServicePrices>(id);
        }

        public async Task<long> CreateServicePriceAsync(ServicePrices price)
        {
            return await AddnewAsync<ServicePrices>(price);
        }

        public async Task<int> UpdateServicePriceAsync(ServicePrices price, long id)
        {
            return await UpdateAsync<ServicePrices>(price, id);
        }

        public async Task<int> DeleteServicePriceAsync(long id)
        {
            return await DeleteAsync<ServicePrices>(id);
        }
    }
}

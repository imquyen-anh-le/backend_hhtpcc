using Dapper;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public class TenantApartmentsRepo : BaseRepo,ITenantApartmentsRepo
    {
        public TenantApartmentsRepo(IConfiguration configuration) : base(configuration)
        {
        }
        public async Task<int> UpdateTenantApartmentsby2id(int userId,int departID, int departIDud)
        {
            using var con = Getconnection();
            var query = $@"Update TenantApartments set departID = {departIDud} where userId = {userId} and departID = {departID}";
            var res = await con.ExecuteAsync(query);
            return res;
        }
        public async Task<long> CreateTenantApartmentsRepoAsync(TenantApartments user)
        {
            return await AddnewAsync<TenantApartments>(user);
        }
        public async Task<int> UpdateTenantApartmentsRepoAsync(TenantApartments user, long id)
        {
            return await UpdateAsync<TenantApartments>(user, id);
        }
        public async Task<int> DeleteTenantApartmentsRepoAsync(long id)
        {
            return await DeleteAsync<TenantApartments>(id);
        }
        public async Task<IEnumerable<TenantApartments>> GetAllTenantApartmentsRepoAsync()
        {
            return await GetAllAsync<TenantApartments>();
        }
        public async Task<TenantApartments?> GetTenantApartmentsByIdAsync(long id)
        {
            return await GetByIDAsync<TenantApartments>(id);
        }
    }
}

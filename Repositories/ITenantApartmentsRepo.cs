using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface ITenantApartmentsRepo
    {
        Task<long> CreateTenantApartmentsRepoAsync(TenantApartments user);
        Task<int> UpdateTenantApartmentsRepoAsync(TenantApartments user, long id);
        Task<int> UpdateTenantApartmentsby2id(int userId, int departID, int departIDud);
        Task<int> DeleteTenantApartmentsRepoAsync(long id);
        Task<IEnumerable<TenantApartments>> GetAllTenantApartmentsRepoAsync();
        Task<TenantApartments?> GetTenantApartmentsByIdAsync(long id);
    }
}

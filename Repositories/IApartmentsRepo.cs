using QuanLyThuPhiChungCu.Model.DTOs;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface IApartmentsRepo
    {
        Task<IEnumerable<ApartmentWithTenantDto>> GetApartmentsWithTenantsAsync();
        Task<IEnumerable<ContractTypeDepart>> FillerApartmentbyStatus(string status);
        // CRUD Methods
        Task<Apartments?> GetApartmentByIdAsync(long id);
        Task<IEnumerable<Apartments>> GetAllApartmentsAsync();
        Task<long> CreateApartmentAsync(Apartments apartment);
        Task<int> UpdateApartmentAsync(Apartments apartment, long id);
        Task<int> DeleteApartmentAsync(long id);
        Task<IEnumerable<Apartments>> GetListApartmentsbyStatus(string status);
        Task<TenantDashbroad> GetFullAPi_4_DBU(Apartments u);
    }
}

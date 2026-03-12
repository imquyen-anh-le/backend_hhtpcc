using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface IAdditionalFeesRepo
    {
        Task<IEnumerable<AdditionalFees>> GetAllAdditionalFeesAsync();
        
        // CRUD Methods
        Task<AdditionalFees?> GetAdditionalFeeByIdAsync(long id);
        Task<long> CreateAdditionalFeeAsync(AdditionalFees fee);
        Task<int> UpdateAdditionalFeeAsync(AdditionalFees fee, long id);
        Task<int> DeleteAdditionalFeeAsync(long id);
    }
}

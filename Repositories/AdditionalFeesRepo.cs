using Dapper;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public class AdditionalFeesRepo : BaseRepo,IAdditionalFeesRepo
    {
        public AdditionalFeesRepo(IConfiguration configuration) : base(configuration)
        {
        }

        public async Task<IEnumerable<AdditionalFees>> GetAllAdditionalFeesAsync()
        {
            return await GetAllAsync<AdditionalFees>();
        }

        public async Task<AdditionalFees?> GetAdditionalFeeByIdAsync(long id)
        {
            return await GetByIDAsync<AdditionalFees>(id);
        }

        public async Task<long> CreateAdditionalFeeAsync(AdditionalFees fee)
        {
            return await AddnewAsync<AdditionalFees>(fee);
        }

        public async Task<int> UpdateAdditionalFeeAsync(AdditionalFees fee, long id)
        {
            return await UpdateAsync<AdditionalFees>(fee, id);
        }

        public async Task<int> DeleteAdditionalFeeAsync(long id)
        {
            return await DeleteAsync<AdditionalFees>(id);
        }
    }
}

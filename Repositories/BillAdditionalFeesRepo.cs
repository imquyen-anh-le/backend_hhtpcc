using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public class BillAdditionalFeesRepo : BaseRepo,IBillAdditionalFeesRepo
    {
        public BillAdditionalFeesRepo(IConfiguration configuration) : base(configuration)
        {
        }
        public async Task<BillAdditionalFees?> GetBillAdditionalFeesByIdAsync(long id)
        {
            return await GetByIDAsync<BillAdditionalFees>(id);
        }
        public async Task<List<BillAdditionalFees>> GetListBillAdditionalFeesAsync()
        {
            return await GetAllAsync<BillAdditionalFees>();
        }
        public async Task<long> CreatePaymentAsync(BillAdditionalFees baf)
        {
            return await AddnewAsync<BillAdditionalFees>(baf);
        }

        public async Task<int> UpdatePaymentAsync(BillAdditionalFees baf, long id)
        {
            return await UpdateAsync<BillAdditionalFees>(baf, id);
        }

        public async Task<int> DeletePaymentAsync(long id)
        {
            return await DeleteAsync<BillAdditionalFees>(id);
        }

    }
}

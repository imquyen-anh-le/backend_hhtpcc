using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface IBillAdditionalFeesRepo
    {
        Task<BillAdditionalFees?> GetBillAdditionalFeesByIdAsync(long id);
        Task<List<BillAdditionalFees>> GetListBillAdditionalFeesAsync();
        Task<long> CreatePaymentAsync(BillAdditionalFees baf);
        Task<int> UpdatePaymentAsync(BillAdditionalFees baf, long id);
        Task<int> DeletePaymentAsync(long id);
    }
}

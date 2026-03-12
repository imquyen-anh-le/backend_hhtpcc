using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Model.DTOs;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface IBillsRepo
    {
        Task<IEnumerable<BillDetailDto>> GetBillsByUserIdAsync(long id);
        Task<IEnumerable<BillWithDebtDto>> GetBillsWithDebtsAsync();
        Task<decimal> GetTotalPaidAsync();
        Task<IEnumerable<BillWithAllDetailsDto>> GetBillsWithAllDetailsAsync();
        Task<decimal> GetAverageTotalAmountAsync(int userid = 0);
        Task<decimal> GetTotalPaidByMonthAsync(int month, int userid = 0);
        Task<int> GetUnpaidBillCountAsync(int userid = 0);
        Task<IEnumerable<BillWithAllDetailsDto>> GetListDetailBillofAdmin();
        Task<DetailBills> DetailBillsusingAdmin(int billid);

        // CRUD Methods
        Task<Bills?> GetBillByIdAsync(long id);
        Task<IEnumerable<Bills>> GetAllBillsAsync();
        Task<long> CreateBillAsync(Bills bill);
        Task<int> UpdateBillAsync(Bills bill, long id);
        Task<int> DeleteBillAsync(long id);
        Task<IEnumerable<Bills>> GetRecentBill_of_User(int userid);
    }
}

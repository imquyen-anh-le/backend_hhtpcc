using QuanLyThuPhiChungCu.Model.DTOs;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface IDebtsRepo
    {
        Task<decimal> GetRemainingAmountByUserIdAsync(long id);
        Task<decimal> GetTotalRemainingAmountAsync();
        Task<int> GetDebtorCountAsync();
        
        // CRUD Methods
        Task<Debts?> GetDebtByIdAsync(long id);
        Task<IEnumerable<Debts>> GetAllDebtsAsync();
        Task<long> CreateDebtAsync(Debts debt);
        Task<int> UpdateDebtAsync(Debts debt, long id);
        Task<int> DeleteDebtAsync(long id);
        Task<decimal> GetDebtByMonthAsync(int month, long userid = 0);
        Task<decimal> GetSumDebtof_Apartments_Async(long DepartID);
        Task<IEnumerable<CongNoUsers>> GetLisstDebtsofUser(int UserId);
    }
}

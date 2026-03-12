using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Model.DTOs;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface IPaymentsRepo
    {
        Task<IEnumerable<Payments>> GetAllPaymentsAsync();
        Task<IEnumerable<PaymentWithBillDetailsDto>> GetPaymentsWithBillDetailsAsync();
        
        // CRUD Methods
        Task<Payments?> GetPaymentByIdAsync(long id);
        Task<long> CreatePaymentAsync(Payments payment);
        Task<int> UpdatePaymentAsync(Payments payment, long id);
        Task<int> DeletePaymentAsync(long id);
        Task<List<Payments>> GetListPayments(long id);
    }
}

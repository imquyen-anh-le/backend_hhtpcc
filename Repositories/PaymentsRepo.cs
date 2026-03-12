using Dapper;
using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Model.DTOs;

namespace QuanLyThuPhiChungCu.Repositories
{
    public class PaymentsRepo : BaseRepo,IPaymentsRepo
    {
        public PaymentsRepo(IConfiguration configuration) : base(configuration)
        {
        }

        public async Task<IEnumerable<Payments>> GetAllPaymentsAsync()
        {
            using var con = Getconnection();
            string query = "SELECT * FROM Payments";
            var payments = await con.QueryAsync<Payments>(query);
            return payments;
        }

        public async Task<IEnumerable<PaymentWithBillDetailsDto>> GetPaymentsWithBillDetailsAsync()
        {
            using var con = Getconnection();
            string query = @"select u.PaymentId,u.PaidAt,a.apartment_name,u.AmountPaid,
                            b.UserId,b.BillId,b.Status 
                            from Bills as b 
                            join Payments as u
                            on u.BillId = b.BillId
                            join TenantApartments as ta 
                            on b.TenantApartmentId = ta.TenantApartmentId
                            join Apartments as a
                            on a.DepartID = ta.DepartID
                            ";
            var result = await con.QueryAsync<PaymentWithBillDetailsDto>(query);
            return result;
        }

        public async Task<Payments?> GetPaymentByIdAsync(long id)
        {
            return await GetByIDAsync<Payments>(id);
        }

        public async Task<long> CreatePaymentAsync(Payments payment)
        {
            return await AddnewAsync<Payments>(payment);
        }

        public async Task<int> UpdatePaymentAsync(Payments payment, long id)
        {
            return await UpdateAsync<Payments>(payment, id);
        }

        public async Task<int> DeletePaymentAsync(long id)
        {
            return await DeleteAsync<Payments>(id);
        }
        public async Task<List<Payments>> GetListPayments(long id)
        {
            using var con = Getconnection();
            var query = $@"select p.* from Payments as p 
				        join Bills as b 
				        on b.BillId = p.BillId
				        where b.DepartID = {id}";
            var res = await con.QueryAsync<Payments>(query);
            return res.ToList();
        }
    }
}

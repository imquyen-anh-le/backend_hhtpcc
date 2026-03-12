using Dapper;
using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Model.DTOs;

namespace QuanLyThuPhiChungCu.Repositories
{
    public class BillsRepo : BaseRepo,IBillsRepo
    {
        public BillsRepo(IConfiguration configuration) : base(configuration)
        {
        }

        public async Task<int> GetUnpaidBillCountAsync(int userid = 0)
        {
            string condi2 = "";
            if (userid != 0)
            {
                condi2 = $@" And DepartID = {userid}";
            }
            using var con = Getconnection();
            string query = $"SELECT COUNT(*) FROM Bills WHERE Status = 'Unpaid'{condi2}";
            var count = await con.QuerySingleAsync<int>(query);
            return count;
        }

        public async Task<decimal> GetTotalPaidByMonthAsync(int month, int userid = 0)
        {
            string condi2 = "";
            if (userid != 0)
            {
                condi2 = $@" And UserId = {userid}";
            }
            using var con = Getconnection();
            string query = $"SELECT SUM(TotalAmount) FROM Bills WHERE Status = 'Paid' AND MONTH(BillMonth) = @month{condi2}";
            var total = await con.QuerySingleOrDefaultAsync<decimal?>(query, new { month });
            return total ?? 0;
        }

        public async Task<decimal> GetAverageTotalAmountAsync(int DepartID = 0)
        {
            string condi2 = "";
            if (DepartID != 0)
            {
                condi2 = $@" Where DepartID = {DepartID}";
            }
            using var con = Getconnection();
            string query = $"SELECT AVG(TotalAmount) FROM Bills{condi2}";
            var avg = await con.QuerySingleOrDefaultAsync<decimal?>(query);
            return avg ?? 0;
        }

        public async Task<IEnumerable<BillDetailDto>> GetBillsByUserIdAsync(long id)
        {
            using var con = Getconnection();
            string query = @"SELECT BillId, MONTH(BillMonth) AS Thang, YEAR(BillMonth) AS Nam,
                           ElectricNumber, WaterNumber, RoomFee, InternetFee, GarbageFee,
                           ParkingFee, TotalAmount, Status, EOMONTH(BillMonth) AS HanNop 
                           FROM Bills 
                           WHERE DepartID = @id";
            var bills = await con.QueryAsync<BillDetailDto>(query, new { id });
            return bills;
        }

        public async Task<IEnumerable<BillWithDebtDto>> GetBillsWithDebtsAsync()
        {
            using var con = Getconnection();
            string query = @"SELECT MONTH(b.BillMonth) AS Thang, YEAR(b.BillMonth) AS Nam,
                           b.TotalAmount, d.RemainingAmount  
                           FROM Bills AS b 
                           JOIN Debts AS d ON b.BillId = d.BillId";
            var result = await con.QueryAsync<BillWithDebtDto>(query);
            return result;
        }

        public async Task<IEnumerable<BillWithAllDetailsDto>> GetListDetailBillofAdmin()
        {
            using var con = Getconnection();
            string query = $@"select b.*,a.Apartment_name from Bills as b 
	                        join Apartments as a 
	                        on b.DepartID = a.DepartID";
            var listdtbills = await con.QueryAsync<BillWithAllDetailsDto>(query);
            return listdtbills;
        }
        public async Task<decimal> GetTotalPaidAsync()
        {
            using var con = Getconnection();
            string query = "SELECT SUM(TotalAmount) FROM Bills WHERE Status = 'Paid'";
            var total = await con.QuerySingleOrDefaultAsync<decimal?>(query);
            return total ?? 0;
        }

        public async Task<IEnumerable<BillWithAllDetailsDto>> GetBillsWithAllDetailsAsync()
        {
            using var con = Getconnection();
            string query = @"	SELECT b.BillId, a.Apartment_name,
                           MONTH(b.BillMonth) AS HoaDonThang,
                           b.TotalAmount, EOMONTH(b.BillMonth) AS HanTT, b.Status 
                           FROM Bills AS b 
                           JOIN Apartments AS a ON a.DepartID = b.DepartID";
            var result = await con.QueryAsync<BillWithAllDetailsDto>(query);
            return result;
        }
        public async Task<IEnumerable<Bills>> GetRecentBill_of_User(int DepartID)
        {
            using var con = Getconnection();
            var query = $@"select top 5 b.* from Apartments as a
                        join Bills as b
                        on b.DepartID = a.DepartID where a.DepartID = {DepartID} order by b.CreatedAt";
            var res = await con.QueryAsync<Bills>(query);
            return res;
        }
        public async Task<Bills?> GetBillByIdAsync(long id)
        {
            return await GetByIDAsync<Bills>(id);
        }

        public async Task<IEnumerable<Bills>> GetAllBillsAsync()
        {
            return await GetAllAsync<Bills>();
        }

        public async Task<long> CreateBillAsync(Bills bill)
        {
            return await AddnewAsync<Bills>(bill);
        }

        public async Task<int> UpdateBillAsync(Bills bill, long id)
        {
            return await UpdateAsync<Bills>(bill, id);
        }

        public async Task<int> DeleteBillAsync(long id)
        {
            return await DeleteAsync<Bills>(id);
        }
        public async Task<DetailBills> DetailBillsusingAdmin(int billid)
        {
            using var con = Getconnection();
            var bill = await GetBillByIdAsync(billid);
            var query = $@"select a.* from AdditionalFees as a 
                        join BillAdditionalFees as ba 
                        on a.AdditionalFeeId = ba.AdditionalFeeId 
                        where ba.BillId = {billid}";
            var res = await con.QueryAsync<AdditionalFees>(query);
            DetailBills detailBills = new DetailBills()
            {
                 BillId = bill.BillId,
                 BillMonth = bill.BillMonth,
                 ElectricNumber = bill.ElectricNumber,
                 WaterNumber = bill.WaterNumber,
                 RoomFee = bill.RoomFee,
                 InternetFee = bill.InternetFee,
                 GarbageFee = bill.GarbageFee,
                 ParkingFee = bill.GarbageFee,
                 TotalAmount = bill.TotalAmount,
                 Status = bill.Status,
                 CreatedAt = bill.CreatedAt,
                 DepartID = bill.DepartID,
                 additionalFees = res.ToList()
            };
            return detailBills;
        }
    }
}

using Dapper;
using Microsoft.AspNetCore.Identity.UI.Services;
using QuanLyThuPhiChungCu.Model.DTOs;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public class ApartmentsRepo : BaseRepo,IApartmentsRepo
    {
        private readonly IDebtsRepo debtsRepo;
        private readonly IBillsRepo billsRepo;
        public ApartmentsRepo(IConfiguration configuration) : base(configuration)
        {
            debtsRepo = new DebtsRepo(configuration);
            billsRepo = new BillsRepo(configuration);
        }

        public async Task<IEnumerable<ApartmentWithTenantDto>> GetApartmentsWithTenantsAsync()
        {
            using var con = Getconnection();
            string query = @"SELECT ta.*, a.RoomPrice, a.Floor, a.Dientich, a.apartment_name
                           FROM Apartments AS a 
                           JOIN TenantApartments AS ta ON a.DepartID = ta.DepartID";
            var result = await con.QueryAsync<ApartmentWithTenantDto>(query);
            return result;
        }
        public async Task<IEnumerable<ContractTypeDepart>> FillerApartmentbyStatus(string status)
        {
            using var con = Getconnection();
            var query = $@"select a.*,ta.ContractType from Apartments as a
			            join TenantApartments as ta 
			            on a.DepartID = ta.DepartID where ta.ContractType = '{status}'";
            var listdepart = await con.QueryAsync<ContractTypeDepart>(query);
            return listdepart;
        }
        public async Task<Apartments?> GetApartmentByIdAsync(long id)
        {
            return await GetByIDAsync<Apartments>(id);
        }

        public async Task<IEnumerable<Apartments>> GetAllApartmentsAsync()
        {
            return await GetAllAsync<Apartments>();
        }

        public async Task<long> CreateApartmentAsync(Apartments apartment)
        {
            return await AddnewAsync<Apartments>(apartment);
        }

        public async Task<int> UpdateApartmentAsync(Apartments apartment, long id)
        {
            return await UpdateAsync<Apartments>(apartment, id);
        }

        public async Task<int> DeleteApartmentAsync(long id)
        {
            return await DeleteAsync<Apartments>(id);
        }

        public async Task<IEnumerable<Apartments>> GetListApartmentsbyStatus(string status)
        {
            using var con = Getconnection();
            var query = $@"	select * from Apartments 
	                    where Status = '{status}'";
            var res = await con.QueryAsync<Apartments>(query);
            return res;
        }
        public async Task<TenantDashbroad> GetFullAPi_4_DBU(Apartments u)
        {
            if (u == null || u.DepartID == null)
                throw new ArgumentException("User is null or UserId is missing");

            var userId = u.DepartID.Value;
            var now = DateTime.Now;
            // Tổng nợ
            var totalDebt = await debtsRepo.GetSumDebtof_Apartments_Async(userId);
            // Số hóa đơn chưa thanh toán
            var unpaidBills = await billsRepo.GetUnpaidBillCountAsync((int)userId);
            // Nợ phải trả tháng này
            var mustPaidThisMonth = await debtsRepo.GetDebtByMonthAsync(now.Month, userId);
            // Trung bình chi tiêu hàng tháng
            var avgMonthly = await billsRepo.GetAverageTotalAmountAsync((int)userId);
            // 5 hóa đơn gần nhất
            var recentBill = (await billsRepo.GetRecentBill_of_User((int)userId))?.ToList() ?? new List<Bills>();

            return new TenantDashbroad
            {
                totalDebt = (int)totalDebt,
                unpaidBills = unpaidBills,
                must_paidThisMonth = (int)mustPaidThisMonth,
                avgMonthly = (double)avgMonthly,
                recent_bill = recentBill
            };
        }
    }
}

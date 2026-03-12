using QuanLyThuPhiChungCu.Model.Nor;
namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class TenantDashbroad
    {
        public int totalDebt {  get; set; } // GetSumDebtofUserAsync
        public int unpaidBills { get; set; } // GetUnpaidBillCountAsync
        public int must_paidThisMonth { get; set; } // GetDebtByMonthAsync
        public double avgMonthly { get; set; } // GetAverageTotalAmountAsync
        public List<Bills> recent_bill { get; set; } // GetRecentBill_of_User
    }
}

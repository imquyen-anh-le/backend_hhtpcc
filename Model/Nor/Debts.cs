namespace QuanLyThuPhiChungCu.Model.Nor
{
    public class Debts
    {
        public long? DebtId { get; set; }
        public long? BillId { get; set; }
        public decimal? RemainingAmount { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.Now;
        public string? Status { get; set; } = "Active";
    }
}

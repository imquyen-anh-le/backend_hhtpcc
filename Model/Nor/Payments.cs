namespace QuanLyThuPhiChungCu.Model.Nor
{
    public class Payments
    {
        public long? PaymentId { get; set; }
        public long? BillId { get; set; }
        public decimal? AmountPaid { get; set; }
        public string? PaymentMethod { get; set; }
        public string? note { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.Now;
    }
}

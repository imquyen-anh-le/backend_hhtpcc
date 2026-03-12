namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class PaymentWithBillDetailsDto
    {
        public long PaymentId { get; set; }
        public DateTime PaidAt { get; set; }
        public decimal AmountPaid { get; set; }
        public long UserId { get; set; }
        public long BillId { get; set; }
        public DateTime HanTT { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}

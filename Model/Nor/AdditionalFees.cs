namespace QuanLyThuPhiChungCu.Model.Nor
{
    public class AdditionalFees
    {
        public long? AdditionalFeeId { get; set; }
        public string? Title { get; set; } 
        public decimal? Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

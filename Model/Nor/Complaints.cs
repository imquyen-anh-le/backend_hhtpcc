namespace QuanLyThuPhiChungCu.Model.Nor
{
    public class Complaints
    {
        public long? ComplaintId { get; set; }
        public long? BillId { get; set; }
        public long? UserId { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? TypeCP { get; set; }
        public string? Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

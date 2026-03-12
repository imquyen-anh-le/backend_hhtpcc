namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class DetailComplaints
    {
        public long? ComplaintId { get; set; }
        public long? BillId { get; set; }
        public long? UserId { get; set; }
        public string Username { get; set; }
        public string Phone { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? TypeCP { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; } 
    }
}

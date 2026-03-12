namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class Login
    {
        public long? UserId { get; set; }
        public string? Username { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? password { get; set; }
        public int DepartId { get; set; }
    }
}

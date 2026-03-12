using QuanLyThuPhiChungCu.Repositories;

namespace QuanLyThuPhiChungCu.Model.Nor
{
    public class Users
    {
        public long? UserId { get; set; }
        public string? Username { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? Status { get; set; } = "Active";
        public string? password { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

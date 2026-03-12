namespace QuanLyThuPhiChungCu.Model.Nor
{
    public class Apartments
    {
        public long? DepartID { get; set; }
        public int? Floor { get; set; }
        public string? Status { get; set; } = "Available";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? apartment_name { get; set; }
        public int? DienTich { get; set; }
        public double? RoomPrice { get; set; }
    }
}

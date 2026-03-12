namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class ContractTypeDepart
    {
        public long? DepartID { get; set; }
        public int? Floor { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? apartment_name { get; set; }
        public int? DienTich { get; set; }
        public double? RoomPrice { get; set; }
        public string ContractType { get; set; }
    }
}

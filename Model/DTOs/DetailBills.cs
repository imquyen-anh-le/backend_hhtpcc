using QuanLyThuPhiChungCu.Repositories;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class DetailBills
    {
        public long? BillId { get; set; }
        public DateTime? BillMonth { get; set; }
        public decimal? ElectricNumber { get; set; }
        public decimal? WaterNumber { get; set; }
        public decimal? RoomFee { get; set; }
        public decimal? InternetFee { get; set; }
        public decimal? GarbageFee { get; set; }
        public decimal? ParkingFee { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? Status { get; set; } = "Unpaid";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public long? DepartID { get; set; }
        public List<AdditionalFees> additionalFees { get; set; }
    }
}

namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class BillDetailDto
    {
        public long BillId { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public decimal ElectricNumber { get; set; }
        public decimal WaterNumber { get; set; }
        public decimal RoomFee { get; set; }
        public decimal InternetFee { get; set; }
        public decimal GarbageFee { get; set; }
        public decimal ParkingFee { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime HanNop { get; set; }
    }
}

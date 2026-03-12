namespace QuanLyThuPhiChungCu.Model.Nor
{
    public class Bills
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

    }
}

namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class BillWithAllDetailsDto
    {
        public long BillId { get; set; }
        public string Apartment_name { get; set; }
        public int HoaDonThang { get; set; } 
        public decimal TotalAmount { get; set; }
        public DateTime HanTT { get; set; }
        public string Status { get; set; }
    }
}

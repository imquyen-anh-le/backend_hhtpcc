    namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class ApartmentWithTenantDto
    {
        public long TenantApartmentId { get; set; }
        public long UserId { get; set; }
        public long DepartID { get; set; }
        public string ContractType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public decimal RoomPrice { get; set; }
        public int Floor { get; set; }
        public int Dientich { get; set; }
        public string Apartment_name { get; set; } = string.Empty;
    }
}

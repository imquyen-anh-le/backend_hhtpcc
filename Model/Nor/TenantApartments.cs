namespace QuanLyThuPhiChungCu.Model.Nor
{
    public class TenantApartments
    {
        public long? TenantApartmentId { get; set; }
        public long? UserId { get; set; }
        public long? DepartID { get; set; }
        public string? ContractType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsActive { get; set; }
    }
}

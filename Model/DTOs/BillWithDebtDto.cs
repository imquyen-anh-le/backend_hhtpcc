namespace QuanLyThuPhiChungCu.Model.DTOs
{
    public class BillWithDebtDto
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal RemainingAmount { get; set; }
    }
}

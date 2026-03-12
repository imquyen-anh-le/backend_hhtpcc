using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Repositories;
using QuanLyThuPhiChungCu.Model.DTOs;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillsController : ControllerBase
    {
        private readonly IBillsRepo _billsRepo;

        public BillsController(IBillsRepo billsRepo)
        {
            _billsRepo = billsRepo;
        }

        /// <summary>
        /// Lấy số lượng hóa đơn chưa thanh toán
        /// </summary>
        [HttpGet("unpaid/count")]
        public async Task<ActionResult<int>> GetUnpaidBillCount()
        {
            var count = await _billsRepo.GetUnpaidBillCountAsync();
            return Ok(count);
        }

        /// <summary>
        /// Lấy tổng tiền đã thanh toán theo tháng
        /// </summary>
        [HttpGet("paid/month/{month}")]
        public async Task<ActionResult<decimal>> GetTotalPaidByMonth(int month)
        {
            if (month < 1 || month > 12)
            {
                return BadRequest("Tháng phải từ 1 đến 12");
            }
            var total = await _billsRepo.GetTotalPaidByMonthAsync(month);
            return Ok(total);
        }

        /// <summary>
        /// Lấy số tiền trung bình của hóa đơn
        /// </summary>
        [HttpGet("average")]
        public async Task<ActionResult<decimal>> GetAverageTotalAmount()
        {
            var average = await _billsRepo.GetAverageTotalAmountAsync();
            return Ok(average);
        }

        /// <summary>
        /// Lấy danh sách hóa đơn theo ID người dùng
        /// </summary>
        [HttpGet("user/{id}")]
        public async Task<ActionResult<IEnumerable<BillDetailDto>>> GetBillsByUserId(long id)
        {
            var bills = await _billsRepo.GetBillsByUserIdAsync(id);
            return Ok(bills);
        }

        /// <summary>
        /// Lấy danh sách hóa đơn kèm thông tin công nợ
        /// </summary>
        [HttpGet("with-debts")]
        public async Task<ActionResult<IEnumerable<BillWithDebtDto>>> GetBillsWithDebts()
        {
            var bills = await _billsRepo.GetBillsWithDebtsAsync();
            return Ok(bills);
        }

        /// <summary>
        /// Lấy tổng tiền đã thanh toán
        /// </summary>
        [HttpGet("total-paid")]
        public async Task<ActionResult<decimal>> GetTotalPaid()
        {
            var total = await _billsRepo.GetTotalPaidAsync();
            return Ok(total);
        }

        /// <summary>
        /// Lấy danh sách hóa đơn với đầy đủ thông tin chi tiết
        /// </summary>
        [HttpGet("all-details")]
        public async Task<ActionResult<IEnumerable<BillWithAllDetailsDto>>> GetBillsWithAllDetails()
        {
            var bills = await _billsRepo.GetBillsWithAllDetailsAsync();
            return Ok(bills);
        }

        /// <summary>
        /// Lấy thông tin hóa đơn theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Bills>> GetBillById(long id)
        {
            var bill = await _billsRepo.GetBillByIdAsync(id);
            if (bill == null)
            {
                return NotFound("Không tìm thấy hóa đơn");
            }
            return Ok(bill);
        }

        /// <summary>
        /// Lấy danh sách tất cả hóa đơn
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bills>>> GetAllBills()
        {
            var bills = await _billsRepo.GetAllBillsAsync();
            return Ok(bills);
        }

        /// <summary>
        /// Tạo hóa đơn mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<long>> CreateBill([FromBody] Bills bill)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            bill.CreatedAt = DateTime.Now;
            var newId = await _billsRepo.CreateBillAsync(bill);
            return CreatedAtAction(nameof(GetBillById), new { id = newId }, newId);
        }

        /// <summary>
        /// Cập nhật thông tin hóa đơn
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateBill(long id, [FromBody] Bills bill)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = await _billsRepo.GetBillByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy hóa đơn");
            }
            var result = await _billsRepo.UpdateBillAsync(bill, id);
            if (result > 0)
            {
                return Ok("Cập nhật thành công");
            }
            return BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Xóa hóa đơn
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBill(long id)
        {
            var existing = await _billsRepo.GetBillByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy hóa đơn");
            }
            var result = await _billsRepo.DeleteBillAsync(id);
            if (result > 0)
            {
                return Ok("Xóa thành công");
            }
            return BadRequest("Xóa thất bại");
        }
        // Lấy danh sách chi tiết hóa đơn của admin 
        [HttpGet("Bills/get_list_detail_bill_admin")]
        public async Task<ActionResult<List<BillWithAllDetailsDto>>> GetBillsWithAllDetailsAsync(){
            try
            {
                var list = await _billsRepo.GetBillsWithAllDetailsAsync();
                return list.ToList();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("Bills/get_detail_bill_byid_admin")]
        public async Task<ActionResult<DetailBills>> DetailBillsusingAdmin(int billId)
        {
            try
            {
                var list = await _billsRepo.DetailBillsusingAdmin(billId);
                return list;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

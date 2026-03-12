using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Repositories;
using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Model.DTOs;

namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentsRepo _paymentsRepo;

        public PaymentsController(IPaymentsRepo paymentsRepo)
        {
            _paymentsRepo = paymentsRepo;
        }

        /// <summary>
        /// Lấy danh sách tất cả các khoản thanh toán
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Payments>>> GetAllPayments()
        {
            var payments = await _paymentsRepo.GetAllPaymentsAsync();
            return Ok(payments);
        }

        /// <summary>
        /// Lấy danh sách thanh toán kèm thông tin chi tiết hóa đơn
        /// </summary>
        [HttpGet("with-bill-details")]
        public async Task<ActionResult<IEnumerable<PaymentWithBillDetailsDto>>> GetPaymentsWithBillDetails()
        {
            var payments = await _paymentsRepo.GetPaymentsWithBillDetailsAsync();
            return Ok(payments);
        }

        /// <summary>
        /// Lấy thông tin thanh toán theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Payments>> GetPaymentById(long id)
        {
            var payment = await _paymentsRepo.GetPaymentByIdAsync(id);
            if (payment == null)
            {
                return NotFound("Không tìm thấy khoản thanh toán");
            }
            return Ok(payment);
        }
        [HttpGet("GetallbyID")]
        public async Task<ActionResult<Payments>> GetListPayments(long id)
        {
            var payment = await _paymentsRepo.GetListPayments(id);
            if (payment == null)
            {
                return NotFound("Không tìm thấy danh sách khoản thanh toán");
            }
            return Ok(payment);
        }
        /// <summary>
        /// Tạo khoản thanh toán mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<long>> CreatePayment([FromBody] Payments payment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            payment.PaidAt = DateTime.Now;
            var newId = await _paymentsRepo.CreatePaymentAsync(payment);
            return CreatedAtAction(nameof(GetPaymentById), new { id = newId }, newId);
        }

        /// <summary>
        /// Cập nhật thông tin thanh toán
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdatePayment(long id, [FromBody] Payments payment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = await _paymentsRepo.GetPaymentByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy khoản thanh toán");
            }
            var result = await _paymentsRepo.UpdatePaymentAsync(payment, id);
            if (result > 0)
            {
                return Ok("Cập nhật thành công");
            }
            return BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Xóa khoản thanh toán
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePayment(long id)
        {
            var existing = await _paymentsRepo.GetPaymentByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy khoản thanh toán");
            }
            var result = await _paymentsRepo.DeletePaymentAsync(id);
            if (result > 0)
            {
                return Ok("Xóa thành công");
            }
            return BadRequest("Xóa thất bại");
        }
        
    }
}

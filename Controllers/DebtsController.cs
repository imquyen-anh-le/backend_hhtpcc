using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Repositories;
using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Model.DTOs;


namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebtsController : ControllerBase
    {
        private readonly IDebtsRepo _debtsRepo;

        public DebtsController(IDebtsRepo debtsRepo)
        {
            _debtsRepo = debtsRepo;
        }

        /// <summary>
        /// Lấy số tiền còn nợ theo ID người dùng
        /// </summary>
        [HttpGet("remaining/user/{id}")]
        public async Task<ActionResult<decimal>> GetRemainingAmountByUserId(long id)
        {
            var amount = await _debtsRepo.GetRemainingAmountByUserIdAsync(id);
            return Ok(amount);
        }

        /// <summary>
        /// Lấy tổng số tiền còn nợ
        /// </summary>
        [HttpGet("total-remaining")]
        public async Task<ActionResult<decimal>> GetTotalRemainingAmount()
        {
            var total = await _debtsRepo.GetTotalRemainingAmountAsync();
            return Ok(total);
        }

        /// <summary>
        /// Lấy số lượng người nợ
        /// </summary>
        [HttpGet("debtor/count")]
        public async Task<ActionResult<int>> GetDebtorCount()
        {
            var count = await _debtsRepo.GetDebtorCountAsync();
            return Ok(count);
        }

        /// <summary>
        /// Lấy số nợ theo tháng
        /// </summary>
        [HttpGet("month/{month}")]
        public async Task<ActionResult<decimal>> GetDebtByMonth(int month)
        {
            if (month < 1 || month > 12)
            {
                return BadRequest("Tháng phải từ 1 đến 12");
            }
            var debt = await _debtsRepo.GetDebtByMonthAsync(month);
            return Ok(debt);
        }

        /// <summary>
        /// Lấy thông tin công nợ theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Debts>> GetDebtById(long id)
        {
            var debt = await _debtsRepo.GetDebtByIdAsync(id);
            if (debt == null)
            {
                return NotFound("Không tìm thấy công nợ");
            }
            return Ok(debt);
        }

        /// <summary>
        /// Lấy danh sách tất cả công nợ
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Debts>>> GetAllDebts()
        {
            var debts = await _debtsRepo.GetAllDebtsAsync();
            return Ok(debts);
        }

        /// <summary>
        /// Tạo công nợ mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<long>> CreateDebt([FromBody] Debts debt)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            debt.CreatedAt = DateTime.Now;
            var newId = await _debtsRepo.CreateDebtAsync(debt);
            return CreatedAtAction(nameof(GetDebtById), new { id = newId }, newId);
        }

        /// <summary>
        /// Cập nhật thông tin công nợ
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateDebt(long id, [FromBody] Debts debt)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = await _debtsRepo.GetDebtByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy công nợ");
            }
            var result = await _debtsRepo.UpdateDebtAsync(debt, id);
            if (result > 0)
            {
                return Ok("Cập nhật thành công");
            }
            return BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Xóa công nợ
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDebt(long id)
        {
            var existing = await _debtsRepo.GetDebtByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy công nợ");
            }
            var result = await _debtsRepo.DeleteDebtAsync(id);
            if (result > 0)
            {
                return Ok("Xóa thành công");
            }
            return BadRequest("Xóa thất bại");
        }
        [HttpGet("GetListDebts_of_Users")]
        public async Task<ActionResult<List<CongNoUsers>>> GetLisstDebtsofUser(int id)
        {
            var listdebts_of_users = await _debtsRepo.GetLisstDebtsofUser(id);
            if(listdebts_of_users.ToList().Count == 0)
            {
                return NotFound("Danh sách rỗng");
            }
            return Ok(listdebts_of_users.ToList());
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Repositories;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdditionalFeesController : ControllerBase
    {
        private readonly IAdditionalFeesRepo _additionalFeesRepo;

        public AdditionalFeesController(IAdditionalFeesRepo additionalFeesRepo)
        {
            _additionalFeesRepo = additionalFeesRepo;
        }

        /// <summary>
        /// Lấy danh sách tất cả các khoản phí phát sinh
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdditionalFees>>> GetAllAdditionalFees()
        {
            var fees = await _additionalFeesRepo.GetAllAdditionalFeesAsync();
            return Ok(fees);
        }

        /// <summary>
        /// Lấy thông tin phí phát sinh theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<AdditionalFees>> GetAdditionalFeeById(long id)
        {
            var fee = await _additionalFeesRepo.GetAdditionalFeeByIdAsync(id);
            if (fee == null)
            {
                return NotFound("Không tìm thấy phí phát sinh");
            }
            return Ok(fee);
        }

        /// <summary>
        /// Tạo phí phát sinh mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<long>> CreateAdditionalFee([FromBody] AdditionalFees fee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            fee.CreatedAt = DateTime.Now;
            var newId = await _additionalFeesRepo.CreateAdditionalFeeAsync(fee);
            return CreatedAtAction(nameof(GetAdditionalFeeById), new { id = newId }, newId);
        }

        /// <summary>
        /// Cập nhật thông tin phí phát sinh
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAdditionalFee(long id, [FromBody] AdditionalFees fee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = await _additionalFeesRepo.GetAdditionalFeeByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy phí phát sinh");
            }
            var result = await _additionalFeesRepo.UpdateAdditionalFeeAsync(fee, id);
            if (result > 0)
            {
                return Ok("Cập nhật thành công");
            }
            return BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Xóa phí phát sinh
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAdditionalFee(long id)
        {
            var existing = await _additionalFeesRepo.GetAdditionalFeeByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy phí phát sinh");
            }
            var result = await _additionalFeesRepo.DeleteAdditionalFeeAsync(id);
            if (result > 0)
            {
                return Ok("Xóa thành công");
            }
            return BadRequest("Xóa thất bại");
        }
    }
}

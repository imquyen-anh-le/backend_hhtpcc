using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Repositories;
using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Model.DTOs;

namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplaintsController : ControllerBase
    {
        private readonly IComplaintsRepo _complaintsRepo;

        public ComplaintsController(IComplaintsRepo complaintsRepo)
        {
            _complaintsRepo = complaintsRepo;
        }

        /// <summary>
        /// Lấy danh sách khiếu nại theo ID người dùng
        /// </summary>
        [HttpGet("list_complaints_user/{id}")]
        public async Task<ActionResult<List<Complaints>>> GetComplaintsByUserId(long id)
        {
            var list_complaints = await _complaintsRepo.GetListComplaintByIdAsync(id);
            if(list_complaints.ToList().Count == 0)
            {
                return BadRequest("Danh sách khiếu nại rỗng");
            }
            return Ok(list_complaints);
        }

        /// <summary>
        /// Lấy tổng số lượng khiếu nại
        /// </summary>
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetComplaintCount()
        {
            var count = await _complaintsRepo.GetComplaintCountAsync();
            return Ok(count);
        }

        /// <summary>
        /// Lấy danh sách tất cả khiếu nại
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Complaints>>> GetAllComplaints()
        {
            var complaints = await _complaintsRepo.GetAllComplaintsAsync();
            return Ok(complaints);
        }

        /// <summary>
        /// Lấy thông tin khiếu nại theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Complaints>> GetComplaintById(long id)
        {
            var complaint = await _complaintsRepo.GetComplaintByIdAsync(id);
            if (complaint == null)
            {
                return NotFound("Không tìm thấy khiếu nại");
            }
            return Ok(complaint);
        }

        /// <summary>
        /// Tạo khiếu nại mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<long>> CreateComplaint([FromBody] Complaints complaint)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            complaint.CreatedAt = DateTime.Now;
            var newId = await _complaintsRepo.CreateComplaintAsync(complaint);
            return CreatedAtAction(nameof(GetComplaintById), new { id = newId }, newId);
        }

        /// <summary>
        /// Cập nhật thông tin khiếu nại
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateComplaint(long id, [FromBody] Complaints complaint)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = await _complaintsRepo.GetComplaintByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy khiếu nại");
            }
            var result = await _complaintsRepo.UpdateComplaintAsync(complaint, id);
            if (result > 0)
            {
                return Ok("Cập nhật thành công");
            }
            return BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Xóa khiếu nại
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteComplaint(long id)
        {
            var existing = await _complaintsRepo.GetComplaintByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy khiếu nại");
            }
            var result = await _complaintsRepo.DeleteComplaintAsync(id);
            if (result > 0)
            {
                return Ok("Xóa thành công");
            }
            return BadRequest("Xóa thất bại");
        }
        [HttpGet("Admin_get_dt_cp")]
        public async Task<ActionResult<List<DetailComplaints>>> AdminGetListComplaint()
        {
            var res = await _complaintsRepo.AdminGetListComplaint();
            return Ok(res);
        }
    }
}

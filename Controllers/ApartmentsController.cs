using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Repositories;
using QuanLyThuPhiChungCu.Model.DTOs;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApartmentsController : ControllerBase
    {
        private readonly IApartmentsRepo _apartmentsRepo;

        public ApartmentsController(IApartmentsRepo apartmentsRepo)
        {
            _apartmentsRepo = apartmentsRepo;
        }

        /// <summary>
        /// Lấy danh sách căn hộ kèm thông tin người thuê
        /// </summary>
        [HttpGet("with-tenants")]
        public async Task<ActionResult<IEnumerable<ApartmentWithTenantDto>>> GetApartmentsWithTenants()
        {
            var apartments = await _apartmentsRepo.GetApartmentsWithTenantsAsync();
            return Ok(apartments);
        }

        /// <summary>
        /// Lấy thông tin căn hộ theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Apartments>> GetApartmentById(long id)
        {
            var apartment = await _apartmentsRepo.GetApartmentByIdAsync(id);
            if (apartment == null)
            {
                return NotFound("Không tìm thấy căn hộ");
            }
            return Ok(apartment);
        }

        /// <summary>
        /// Lấy danh sách tất cả căn hộ
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Apartments>>> GetAllApartments()
        {
            var apartments = await _apartmentsRepo.GetAllApartmentsAsync();
            return Ok(apartments);
        }

        /// <summary>
        /// Tạo căn hộ mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<long>> CreateApartment([FromBody] Apartments apartment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            apartment.CreatedAt = DateTime.Now;
            var newId = await _apartmentsRepo.CreateApartmentAsync(apartment);
            return CreatedAtAction(nameof(GetApartmentById), new { id = newId }, newId);
        }

        /// <summary>
        /// Cập nhật thông tin căn hộ
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateApartment(long id, [FromBody] Apartments apartment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = await _apartmentsRepo.GetApartmentByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy căn hộ");
            }
            var result = await _apartmentsRepo.UpdateApartmentAsync(apartment, id);
            if (result > 0)
            {
                return Ok("Cập nhật thành công");
            }
            return BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Xóa căn hộ
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteApartment(long id)
        {
            var existing = await _apartmentsRepo.GetApartmentByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy căn hộ");
            }
            var result = await _apartmentsRepo.DeleteApartmentAsync(id);
            if (result > 0)
            {
                return Ok("Xóa thành công");
            }
            return BadRequest("Xóa thất bại");
        }
        [HttpGet("getDepartbyStatus")]
        public async Task<ActionResult<List<ContractTypeDepart>>> FillerApartmentbyStatus(string status)
        {
            var listdepart = await _apartmentsRepo.FillerApartmentbyStatus(status);
            if(listdepart.ToList().Count == 0)
            {
                return BadRequest("Danh Sách rỗng");
            }
            return Ok(listdepart.ToList());
        }
        [HttpGet("Get_list_apartments_by_status")]
        public async Task<ActionResult<List<Apartments>>> GetListApartmentsbyStatus(string status)
        {
            var list = await _apartmentsRepo.GetListApartmentsbyStatus(status);
            return list.ToList();
        }
        [HttpGet("dashbroad")]
        public async Task<ActionResult<TenantDashbroad>> GetTenantDashbroad(long DepartID)
        {
            var depart = await _apartmentsRepo.GetApartmentByIdAsync(DepartID);
            if (depart == null)
            {
                return NotFound("Không tìm thấy dữ liệu");
            }
            var dashbroad = await _apartmentsRepo.GetFullAPi_4_DBU(depart);
            return Ok(dashbroad);
        }
    }
}

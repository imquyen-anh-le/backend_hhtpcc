using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Repositories;
using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Model.DTOs;
using System.Numerics;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity.Data;

namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersRepo _usersRepo;
        
        public UsersController(IUsersRepo usersRepo)
        {
            _usersRepo = usersRepo;
        }

        /// <summary>
        /// Lấy tên người dùng theo ID
        /// </summary>
        [HttpGet("name/{id}")]
        public async Task<ActionResult<string>> GetUserNameById(int id)
        {
            var name = await _usersRepo.GetYourNameUser(id);
            if (name == null)
            {
                return NotFound("Không tìm thấy người dùng");
            }
            return Ok(name);
        }

        /// <summary>
        /// Lấy thông tin người dùng theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Users>> GetUserById(long id)
        {
            var user = await _usersRepo.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound("Không tìm thấy người dùng");
            }
            return Ok(user);
        }

        /// <summary>
        /// Lấy danh sách tất cả người dùng
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Users>>> GetAllUsers()
        {
            var users = await _usersRepo.GetAllUsersAsync();
            return Ok(users);
        }

        /// <summary>
        /// Lấy tổng số lượng người dùng
        /// </summary>
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetUserCount()
        {
            var count = await _usersRepo.GetUserCountAsync();
            return Ok(count);
        }

        /// <summary>
        /// Lấy người dùng kèm thông tin căn hộ
        /// </summary>
        [HttpGet("with-apartment")]
        public async Task<ActionResult<UserWithApartmentDto>> GetUsersWithApartment(long id)
        {
            var usersWithApartment = await _usersRepo.GetUsersWithApartmentAsync(id);
            if (usersWithApartment == null)
                return NotFound("Không tìm thấy thôngtin người dùng này");
            return Ok(usersWithApartment);
        }

        /// <summary>
        /// Tạo người dùng mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<long>> CreateUser([FromBody] Users user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            user.CreatedAt = DateTime.Now;
            var newId = await _usersRepo.CreateUserAsync(user);
            return CreatedAtAction(nameof(GetUserById), new { id = newId }, newId);
        }

        /// <summary>
        /// Cập nhật thông tin người dùng
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateUser(long id, [FromBody] Users user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingUser = await _usersRepo.GetUserByIdAsync(id);
            if (existingUser == null)
            {
                return NotFound("Không tìm thấy người dùng");
            }
            var result = await _usersRepo.UpdateUserAsync(user, id);
            if (result > 0)
            {
                return Ok("Cập nhật thành công");
            }
            return BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Xóa người dùng
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(long id)
        {
            var existingUser = await _usersRepo.GetUserByIdAsync(id);
            if (existingUser == null)
            {
                return NotFound("Không tìm thấy người dùng");
            }
            var result = await _usersRepo.DeleteUserAsync(id);
            if (result > 0)
            {
                return Ok("Xóa thành công");
            }
            return BadRequest("Xóa thất bại");
        }
        
        [HttpPost("users/login")]
        public async Task<ActionResult<Login>> Login([FromBody] MyLoginRequest loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.tk) || string.IsNullOrEmpty(loginRequest.mk))
            {
                return BadRequest("Vui lòng nhập đầy đủ thông tin");
            }
            var user = await _usersRepo.GetUserByEmail(loginRequest.tk);
            if (user == null)
            {
                return NotFound("Tài khoản chưa chính xác xin vui lòng nhập lại");
            }
            if (user.password.Equals(loginRequest.mk))
            {
                var token = _usersRepo.GenerateJwt(user);

                var isDev = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";

                Response.Cookies.Append("accessToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = !isDev,
                    SameSite = isDev ? SameSiteMode.Lax : SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });

                // Trả về cả token và user info trong response body
                return Ok(new
                {
                    token = token,
                    user = new
                    {
                        userId = user.UserId,
                        username = user.Username,
                        email = user.Email,
                        phone = user.Phone,
                        role = user.Role,
                        departID = user.DepartId
                    }
                });
            }
            return BadRequest("Mật khẩu chưa chính xác vui lòng thử lại");
        }
        [HttpGet("admin/dashbroad")]
        public async Task<ActionResult<AdminDashbroad>> GetAPIDashBroad()
        {
            var dashbroad = await _usersRepo.GetAPIDashBroad();
            if(dashbroad == null)
                return NotFound("Không tìm thấy dữ liệu");
            return Ok(dashbroad);
        }
        [HttpGet("admin/getlisttenant")]
        public async Task<ActionResult<List<UserWithApartmentDto>>> GetListUsersWithApartmentAsync()
        {
            var listtenant = await _usersRepo.GetListUsersWithApartmentAsync();
            if (listtenant.Count == 0)
                return NotFound("Danh sách rỗng");
            return Ok(listtenant);
        }
        [HttpGet("me")]
        public async Task<ActionResult> Me()
        {
            try
            {
                Console.WriteLine("[API] 🔍 /me endpoint called");

                // Try to get token from cookie first
                var token = Request.Cookies["accessToken"];
                Console.WriteLine($"[API] Token from cookie: {(string.IsNullOrEmpty(token) ? "MISSING" : "EXISTS (length: " + token.Length + ")")}");

                // If not in cookie, try Authorization header
                if (string.IsNullOrEmpty(token))
                {
                    var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                    Console.WriteLine($"[API] Authorization header: {(string.IsNullOrEmpty(authHeader) ? "MISSING" : authHeader.Substring(0, Math.Min(20, authHeader.Length)) + "...")}");

                    if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                    {
                        token = authHeader.Substring("Bearer ".Length).Trim();
                        Console.WriteLine($"[API] ✅ Token extracted from header (length: {token.Length})");
                    }
                }

                if (string.IsNullOrEmpty(token))
                {
                    Console.WriteLine("[API] ❌ No token found in cookie or header");
                    return Unauthorized(new { message = "Không tìm thấy token đăng nhập" });
                }

                Console.WriteLine("[API] 🔓 Decoding JWT token...");
                var user = _usersRepo.DecodeJwt(token);
                Console.WriteLine($"[API] ✅ Token decoded. UserId: {user.UserId}, Username: {user.Username}, Role: {user.Role}");

                // Kiểm tra user có tồn tại trong DB không (optional)
                var existingUser = await _usersRepo.GetUserByIdAsync(user.UserId ?? 0);
                if (existingUser == null)
                {
                    Console.WriteLine($"[API] ❌ User {user.UserId} not found in database");
                    return Unauthorized(new { message = "Người dùng không tồn tại trong hệ thống" });
                }

                Console.WriteLine($"[API] ✅ User found in DB. Returning user info.");
                return Ok(new
                {
                    userId = user.UserId,
                    username = user.Username,
                    email = user.Email,
                    phone = existingUser.Phone,
                    role = user.Role
                });
            }
            catch (Exception ex)
            {
                // Log lỗi
                Console.WriteLine($"[API] ❌ Exception in /me endpoint: {ex.Message}");
                Console.WriteLine($"[API] Stack trace: {ex.StackTrace}");
                return Unauthorized(new { message = "Token không hợp lệ hoặc đã hết hạn", error = ex.Message });
            }
        }
        [HttpPost("users/logout")]
        public ActionResult Logout()
        {
            var isDev = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";

            Response.Cookies.Delete("accessToken", new CookieOptions
            {
                HttpOnly = true,
                Secure = !isDev,
                SameSite = isDev ? SameSiteMode.Lax : SameSiteMode.None
            });

            return Ok(new { message = "Logged out" });
        }
    }
}

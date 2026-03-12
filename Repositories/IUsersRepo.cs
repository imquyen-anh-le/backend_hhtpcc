using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Model.DTOs;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface IUsersRepo
    {
        Task<string> GetYourNameUser(int iduser);
        Task<Users> GetUserByIdAsync(long id);
        Task<IEnumerable<Users>> GetAllUsersAsync();
        Task<int> GetUserCountAsync();
        Task<UserWithApartmentDto> GetUsersWithApartmentAsync(long id);
        Task<List<UserWithApartmentDto>> GetListUsersWithApartmentAsync();

        // CRUD Methods
        Task<long> CreateUserAsync(Users user);
        Task<int> UpdateUserAsync(Users user, long id);
        Task<int> DeleteUserAsync(long id);
        Task<Login> GetUserByEmail(string email);
        Task<AdminDashbroad> GetAPIDashBroad();
        string GenerateJwt(Login user);
        Users DecodeJwt(string token);
    }
}

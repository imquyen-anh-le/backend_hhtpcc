using System.Data.SqlClient;
using System.Data;
using Dapper;
using Microsoft.IdentityModel.Tokens;
using QuanLyThuPhiChungCu.Model.Nor;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace QuanLyThuPhiChungCu.Repositories
{
    public abstract class BaseRepo
    {
        public readonly IConfiguration _configuration;
        public BaseRepo(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public IDbConnection Getconnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("MyConnection"));
        }
        public async Task<T?> GetByIDAsync<T>(long id) where T : class
        {
            using var con = Getconnection();
            string idField = typeof(T).GetProperties().First().Name; 
            string nametable = typeof(T).Name;
            string query = $@"SELECT * FROM {nametable} WHERE {idField} = @id";
            var result = await con.QueryFirstOrDefaultAsync<T>(query, new { id });
            return result;
        }
        public async Task<List<T>> GetAllAsync<T>() where T : class
        {
            using var con = Getconnection();
            string nametable = typeof(T).Name;
            string query = $@"SELECT * FROM {nametable}";
            var result = await con.QueryAsync<T>(query);
            return result.ToList();
        }
        public async Task<long> AddnewAsync<T>(T entity) where T : class
        {
            using var con = Getconnection();
            string name_table = typeof(T).Name;
            var properties = typeof(T).GetProperties().Skip(1).ToList();
                                 //   .where(p =>
                                 //   !p.name.endswith("id", stringcomparison.ordinalignorecase) &&
                                 //   p.name.equals("userid", stringcomparison.ordinalignorecase));
            string list_field_insert = string.Join(", ", properties.Select(p => p.Name)); 
            string list_value_insert = string.Join(", ", properties.Select(p => "@" + p.Name)); 
            var query = $@"INSERT INTO {name_table}({list_field_insert})
                        VALUES ({list_value_insert}); SELECT CAST(SCOPE_IDENTITY() AS BIGINT);"; 
            var newid = await con.QuerySingleAsync<long>(query, entity);
            return newid;
        }
        public async Task<int> UpdateAsync<T>(T entity, long id) where T : class
        {
            using var con = Getconnection();
            string name_table = typeof(T).Name;
            string idField = typeof(T).GetProperties().First().Name;
            var check = entity.GetType().GetProperties().Where( p =>
                    {
                        if (p.GetValue(entity) == null)
                        {
                            return false;
                        }
                        return true;
                    }
                );
            var properties = check.Where(p => p.Name != idField).ToList();
            string list_field_update = string.Join(", ", properties.Select(p => p.Name + " = @" + p.Name));
            string query = $@"UPDATE {name_table} SET {list_field_update} WHERE {idField} = {id}";
            var result = await con.ExecuteAsync(query, entity);
            return result;
        }
        public async Task<int> DeleteAsync<T>(long id) where T : class
        {
            using var con = Getconnection();
            string name_table = typeof(T).Name;
            string idField = typeof(T).GetProperties().First().Name; 
            string query = $@"DELETE FROM {name_table} WHERE {idField} = @id";
            var result = await con.ExecuteAsync(query, new { id });
            return result;
        }
    }
}

using EfCoreDbsPerformance.Data;
using EfCoreDbsPerformance.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EfCoreDbsPerformance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private PgDbContext pgDbContext;
        private SqliteDbContext sqliteDbContext;

        public DepartmentsController(PgDbContext pgDbContext, SqliteDbContext sqliteDbContext)
        {
            this.pgDbContext = pgDbContext;
            this.sqliteDbContext = sqliteDbContext;
        }

        [HttpGet]
        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await pgDbContext.Departments.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<Department?> GetDepartmentAsync(int id)
        {
            return await pgDbContext.Departments.FirstOrDefaultAsync(department => department.Id == id);
        }

        [HttpPost]
        public async Task<bool> AddDepartmentAsync([FromQuery] string name, [FromQuery] string description)
        {
            var department = new Department { Name = name, Description = description };

            pgDbContext.Departments.Add(department);
            await pgDbContext.SaveChangesAsync();

            return true;
        }
    }
}

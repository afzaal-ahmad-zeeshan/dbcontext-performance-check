using EfCoreDbsPerformance.Data;
using EfCoreDbsPerformance.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EfCoreDbsPerformance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private PgDbContext pgDbContext;
        private SqliteDbContext sqliteDbContext;

        public PeopleController(PgDbContext pgDbContext, SqliteDbContext sqliteDbContext)
        {
            this.pgDbContext = pgDbContext;
            this.sqliteDbContext = sqliteDbContext;
        }

        [HttpGet]
        public async Task<List<Person>> GetPeopleAsync()
        {
            return await pgDbContext.People.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<Person?> GetPersonAsync(int id)
        {
            return await pgDbContext.People.FirstOrDefaultAsync(person => person.Id == id);
        }

        [HttpPost]
        public async Task<bool> AddPersonAsync([FromBody] string name)
        {
            var person = new Person { Name = name };

            pgDbContext.People.Add(person);

            await pgDbContext.SaveChangesAsync();
            return true;
        }
    }
}

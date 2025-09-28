using EfCoreDbsPerformance.Data;
using EfCoreDbsPerformance.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EfCoreDbsPerformance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private PgDbContext pgDbContext;
        private SqliteDbContext sqliteDbContext;

        public MessagesController(PgDbContext pgDbContext, SqliteDbContext sqliteDbContext)
        {
            this.pgDbContext = pgDbContext;
            this.sqliteDbContext = sqliteDbContext; 
        }

        [HttpGet]
        public async Task<List<Message>> GetMessagesAsync()
        {
            return await pgDbContext.Messages.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<Message?> GetMessageAsync(int id)
        {
            return await pgDbContext.Messages.FirstOrDefaultAsync(message => message.Id == id);
        }

        [HttpPost]
        public async Task<bool> AddMessageAsync([FromQuery] int personId, [FromQuery] int departmentId, [FromQuery] string details)
        {
            var message = new Message { PersonId = personId, Description = details };

            pgDbContext.Messages.Add(message);
            await pgDbContext.SaveChangesAsync();

            return true;
        }
    }
}

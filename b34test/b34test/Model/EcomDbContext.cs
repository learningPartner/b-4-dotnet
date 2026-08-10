using Microsoft.EntityFrameworkCore;

namespace b34test.Model
{
    public class EcomDbContext:DbContext
    {
        public EcomDbContext(DbContextOptions<EcomDbContext> opt) : base(opt)
        {

        }
    }
}

using Microsoft.EntityFrameworkCore;

namespace b34test.Model
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> opt ) : base(opt) {

        }

        public DbSet<EmployeeNew> EmployeeNews { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<ProductMasteModel> ProductMasteModels { get; set; }

        public DbSet<TeacherModel> TeacherModels { get; set; }
        public DbSet<UserModel> UserModels { get; set; }



        public DbSet<EComProductDetails> EComProductDetailss { get; set; }
        public DbSet<EComProductExtraDetails> EComProductExtraDetailss { get; set; }


        public DbSet<EmployeeMasterModel> EmployeeMasterModels { get; set; }
        public DbSet<EmployeeIdentityMasterModel> EmployeeIdentityMasterModels { get; set; }

        public DbSet<CustomerModel> CustomerModels { get; set; }
        public DbSet<CustomerAddress> CustomerAddresss { get; set; }

        public DbSet<Dashboard> DashboardSummaries { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace b34test.Model
{
    public class Dashboard
    {
        [Key]
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalCategories { get; set; }
    }
}

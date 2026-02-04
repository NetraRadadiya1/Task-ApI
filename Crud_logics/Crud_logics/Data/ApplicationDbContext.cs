using Crud_logics.Models;
using Microsoft.EntityFrameworkCore;

namespace Crud_logics.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<EmployeeModel> Employees { get; set; }

    }
}

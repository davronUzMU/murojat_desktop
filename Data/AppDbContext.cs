using Microsoft.EntityFrameworkCore;
using murojat_application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Models.Admin> Admins { get; set; }

        public DbSet<AdminCodeLog> AdminCodes { get; set; }

        public DbSet<Applications> Applications { get; set; }

        public DbSet<ApplicationResponse> ApplicationResponses { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using murojat_application.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application
{
    public class AppDbContextFactory: IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseNpgsql("Host=192.168.1.99;Database=murojat_data;Username=postgres;Password=123456a");
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}

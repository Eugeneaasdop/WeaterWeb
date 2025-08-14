using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WeaterWeb.Models;

namespace WeaterWeb.Data
{
    public class WeaterWebContext : DbContext
    {
        public WeaterWebContext (DbContextOptions<WeaterWebContext> options)
            : base(options)
        {
        }

        public DbSet<WeaterWeb.Models.Cities> Cities { get; set; } = default!;
    }
}

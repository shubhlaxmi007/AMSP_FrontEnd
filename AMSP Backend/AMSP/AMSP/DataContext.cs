using AMSP.AMSP.Model;
using Microsoft.EntityFrameworkCore;
using System;

namespace AMSP.AMSP
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
        : base(options) { }

        public DbSet<Appointment> appointment { get; set; }
    }
}

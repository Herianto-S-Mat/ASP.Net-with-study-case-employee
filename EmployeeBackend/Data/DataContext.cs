using EmployeeBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Pegawai> Pegawais { get; set; }
        public DbSet<Cabang> Cabangs { get; set; }
        public DbSet<Jabatan> Jabatans { get; set; }
    }
}

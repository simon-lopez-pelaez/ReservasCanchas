using Microsoft.EntityFrameworkCore;
using ReservasCanchasMVC.Models;

namespace ReservasCanchasMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Reserva> Reservas { get; set; }
    }
}

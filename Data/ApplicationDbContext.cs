using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TiendaWed.Models;

namespace TiendaWed.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {

        public DbSet<Estilo> Estilos { get; set; } 
        public DbSet<Cerveza> Cerveza { get; set; }
    }
     
}

using Agenda.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Contato> Contatos => Set<Contato>();
}

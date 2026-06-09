using Microsoft.EntityFrameworkCore;
using SafeShelter.Api.Models;

namespace SafeShelter.Api.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

	public DbSet<Comunidade> Comunidades { get; set; }
	public DbSet<Dispositivo> Dispositivos { get; set; }
	public DbSet<SosLog> SosLogs { get; set; }
}
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InmobiliariaEpardo.Models
{
	public class DataContext : DbContext
	{
		public DataContext(DbContextOptions<DataContext> options) : base(options)
		{

		}
		public DbSet<Propietario> Propietarios { get; set; }
		public DbSet<Inquilino> Inquilinos { get; set; }
		//public DbSet<Inmueble> Inmuebles { get; set; }
		public DbSet<Usuario> Usuarios { get; set; }
		public DbSet<Conectado> Conectados { get; set; }
	}
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace InmobiliariaEpardo.Models
{
	public class Inquilino
	{
		[Key]
		[Display(Name = "Código")]
		public int IdInquilino { get; set; }
		[Required]
		public required string Nombre { get; set; }
		[Required]
		public required string Apellido { get; set; }
		[Required]
		public required string Dni { get; set; }
		public string? Telefono { get; set; }
		[Required, EmailAddress]
		public string Email { get; set; }
	}
}
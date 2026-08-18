using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InmobiliariaEpardo.Models
{
	public class Mensaje
	{
		public required string EmisorId { get; set; }
		public required string Emisor { get; set; }
		public required string Destinatario { get; set; }
		public required string Cuerpo { get; set; }
	}
}
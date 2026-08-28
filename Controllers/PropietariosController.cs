using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InmobiliariaEpardo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;

namespace InmobiliariaEpardo.Controllers
{
	public class PropietariosController : Controller
	{
		// Sin inyección de dependencias (crear dentro del ctor)
		//private readonly RepositorioPropietario repositorio;

		// Con inyección de dependencias (pedir en el ctor como parámetro)
		private readonly IRepositorioPropietario repositorio;
		private readonly IRepositorioUsuario repoUsuario;
        private readonly IRepositorioInquilino repoInquilino;
		   private readonly IRepositorioInmueble repoInmueble;
		private readonly IConfiguration config;
		private readonly ILogger<PropietariosController> logger;

		public PropietariosController(IRepositorioPropietario repo, IConfiguration config,IRepositorioUsuario repoUsuario, IRepositorioInquilino repoInquilino,IRepositorioInmueble repoInmueble, ILogger<PropietariosController> logger)
		{
			// Sin inyección de dependencias y sin usar el config (quitar el parámetro repo del ctor)
			//this.repositorio = new RepositorioPropietario();
			// Sin inyección de dependencias y pasando el config (quitar el parámetro repo del ctor)
			//this.repositorio = new RepositorioPropietario(config);
			// Con inyección de dependencias
			this.repositorio = repo;
			 this.repoUsuario = repoUsuario;
            this.repoInquilino = repoInquilino;
            this.repoInmueble = repoInmueble;
			this.config = config;
			this.logger = logger;
		}

		// GET: Propietarios
		[Route("[controller]/Index")]
		public ActionResult Index(int pagina=1)
		{
			try
			{
				var tamaño = 5;
				var lista = repositorio.ObtenerLista(Math.Max(pagina, 1), tamaño);
				ViewBag.Pagina = pagina;
				var total = repositorio.ObtenerCantidad();
				ViewBag.TotalPaginas = total % tamaño == 0 ? total / tamaño : total / tamaño + 1;
				ViewBag.Id = TempData["Id"];
				// TempData es para pasar datos entre acciones
				// ViewBag/Data es para pasar datos del controlador a la vista
				// Si viene alguno valor por el tempdata, lo paso al viewdata/viewbag
				if (TempData.ContainsKey("Mensaje"))
					ViewBag.Mensaje = TempData["Mensaje"];
				return View(lista);
			}
			catch (Exception ex)
			{// Poner breakpoints para detectar errores
				logger.LogError(ex, "Error en Index");
				throw;
			}
		}

		// GET: Propietarios/Details/5
		public ActionResult Details(int id)
		{
			try
			{
				var entidad = repositorio.ObtenerPorId(id);
				return View(entidad);
			}
			catch (Exception ex)
			{//poner breakpoints para detectar errores
				logger.LogError(ex, "Error en Details");
				throw;
			}
		}

		// GET: Propietarios/Obtener/5
		public IActionResult Obtener(int id)
		{
			try
			{
				var res = repositorio.ObtenerPorId(id);
				return Ok(res);
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		// GET: Propietarios/Busqueda
		public IActionResult Busqueda()
		{
			try
			{
				return View();
			}
			catch (Exception ex)
			{//poner breakpoints para detectar errores
				logger.LogError(ex, "Error en Busqueda");
				throw;
			}
		}

		// GET: Propietarios/Buscar/5
		[Route("[controller]/Buscar/{q}", Name = "Buscar")]
		public IActionResult Buscar(string q)
		{
			try
			{
				var res = repositorio.BuscarPorNombre(q);
				return Json(new { Datos = res });
			}
			catch (Exception ex)
			{
				return Json(new { Error = ex.Message });
			}
		}

		// GET: Propietarios/Create
		public ActionResult Create()
		{
			try
			{
				return View();
			}
			catch (Exception ex)
			{//poner breakpoints para detectar errores
				logger.LogError(ex, "Error en Create");
				throw;
			}
		}

	 // POST: PropietarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Create(Propietario propietario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var prop = repositorio.ObtenerPorEmail(propietario.Email);
                    var user = repoUsuario.ObtenerPorEmail(propietario.Email);
                    var inqui = repoInquilino.ObtenerPorEmail(propietario.Email);

                    if (user == null && inqui == null && prop == null)
                    {
                       propietario.Clave = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                       password: propietario.Clave,
                       salt: System.Text.Encoding.ASCII.GetBytes(config["Salt"]),
                       prf: KeyDerivationPrf.HMACSHA1,
                       iterationCount: 1000,
                       numBytesRequested: 256 / 8));
                        repositorio.Alta(propietario);
                        TempData["Id"] = propietario.Id;
                        return RedirectToAction(nameof(Index));

                    }
                    else
                    {
                        TempData["Error"] = "El Email ingresado ya se encuentra registrado en el sistema! ";
                        ViewBag.Error = TempData["Error"];
                        return View();
                    }
                }
                else
                    return View(propietario);
                 }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.StackTrace = ex.StackTrace;
                return View(propietario);
            }
        }

		[HttpGet]
  		[Authorize]
        public ActionResult Edit(int id)
        {
            var p = repositorio.ObtenerPorId(id);
            if (TempData.ContainsKey("Mensaje"))
                ViewBag.Mensaje = TempData["Mensaje"];
            if (TempData.ContainsKey("Error"))
                ViewBag.Error = TempData["Error"];
            return View(p);
        }

   // POST: PropietarioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]

        public ActionResult Edit(int id, Propietario p)
        {
            try
            {
                var prop = repositorio.ObtenerPorEmail(p.Email);
                var user = repoUsuario.ObtenerPorEmail(p.Email);
                var inqui = repoInquilino.ObtenerPorEmail(p.Email);

                if (user == null && inqui == null && (prop == null || prop.Email == p.Email))
                {
                    repositorio.Modificacion(p);
                    TempData["Mensaje"] = "Datos guardados correctamente";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "El Email ingresado ya se encuentra registrado en el sistema! ";
                    ViewBag.Error = TempData["Error"];
                    return View(p);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.StackTrate = ex.StackTrace;
                return View(p);
            }
        }



		// POST: Propietarios/Guardar/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Guardar(int id, Propietario entidad)
		{
			try
			{
				if(!ModelState.IsValid)
					return BadRequest(ModelState);
				if(id == 0) 
				{
					id = repositorio.Alta(entidad);
				}
				else
				{
					var p = repositorio.ObtenerPorId(id);
					p.Nombre = entidad.Nombre;
					p.Apellido = entidad.Apellido;
					p.Dni = entidad.Dni;
					p.Email = entidad.Email;
					p.Telefono = entidad.Telefono;
					repositorio.Modificacion(p);
				}
				var res = repositorio.ObtenerPorId(id);
				return Ok(res);
			}
			catch (Exception ex)
			{//poner breakpoints para detectar errores
				return BadRequest(ex.Message);
			}
		}

		// POST: Propietarios/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult CambiarPass(int id, CambioClaveView cambio)
		{
			Propietario? propietario = null;
			try
			{
				// recuperar propietario original
				propietario = repositorio.ObtenerPorId(id);
				// verificar clave antigüa
				var pass = Convert.ToBase64String(KeyDerivation.Pbkdf2(
					password: cambio.ClaveVieja ?? "",
					salt: System.Text.Encoding.ASCII.GetBytes(config["Salt"] ?? ""),
					prf: KeyDerivationPrf.HMACSHA1,
					iterationCount: 1000,
					numBytesRequested: 256 / 8));
				if (propietario?.Clave != pass)
				{
					TempData["Error"] = "Clave incorrecta";
					// se rederige porque no hay vista de cambio de pass, está compartida con Edit
					return RedirectToAction("Edit", new { id = id });
				}
				if (ModelState.IsValid)
				{
					propietario.Clave = Convert.ToBase64String(KeyDerivation.Pbkdf2(
							password: cambio.ClaveNueva,
							salt: System.Text.Encoding.ASCII.GetBytes(config["Salt"] ?? ""),
							prf: KeyDerivationPrf.HMACSHA1,
							iterationCount: 1000,
							numBytesRequested: 256 / 8));
					repositorio.Modificacion(propietario);
					TempData["Mensaje"] = "Contraseña actualizada correctamente";
					return RedirectToAction(nameof(Index));
				}
				else//estado inválido
				{//pasaje de los errores del modelstate a un string en tempData
					foreach (ModelStateEntry modelState in ViewData.ModelState.Values)
					{
						foreach (ModelError error in modelState.Errors)
						{
							TempData["Error"] += error.ErrorMessage + "\n";
						}
					}
					return RedirectToAction("Edit", new { id = id });
				}
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error en CambiarPass");
				TempData["Error"] = ex.Message;
				TempData["StackTrace"] = ex.StackTrace;
				return RedirectToAction("Edit", new { id = id });
			}
		}

	    // GET: PropietarioController/Delete/5
		[HttpGet]
        [Authorize(Policy = "Administrador")]
        public ActionResult Delete(int id)
        {
            var p = repositorio.ObtenerPorId(id);
            if (TempData.ContainsKey("Mensaje"))
                ViewBag.Mensaje = TempData["Mensaje"];
            if (TempData.ContainsKey("Error"))
                ViewBag.Error = TempData["Error"];
            return View(p);
        }

		      // POST: PropietarioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Administrador")]
        public ActionResult Delete(int id, Propietario entidad)
        {
            try
            {
                var inmuebles = repoInmueble.BuscarPorPropietario(id);
                entidad = repositorio.ObtenerPorId(id);
                if (inmuebles.Count() == 0)
                {
                    repositorio.Baja(id);
                    TempData["Mensaje"] = "Eliminación realizada correctamente";
                    return RedirectToAction(nameof(Index));
                }
                else 
                {
                    ViewBag.Error = "No se puede eliminar el propietario ya que posee inmuebles registrados";
                    return View(entidad);
                }
            }
                
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.StackTrate = ex.StackTrace;
                return View(entidad);
            }
        }
	}
}
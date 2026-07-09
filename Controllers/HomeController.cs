using Microsoft.AspNetCore.Mvc;
using MiPruebaTecnica.Data;
using MiPruebaTecnica.Models;
using System.Linq;
using System;

namespace MiPruebaTecnica.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // 1. Pantalla de Bienvenida (La que pusiste en la imagen 1)
        public IActionResult Bienvenida()
        {
            return View();
        }

        // 2. Pantalla de Login (Formulario)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == email);

            if (usuario == null)
            {
                ViewBag.Error = "Correo o contraseña incorrectos.";
                return View("Login");
            }

            // Verificación de bloqueo
            if (usuario.BloqueadoHasta.HasValue && usuario.BloqueadoHasta > DateTime.Now)
            {
                return View("CuentaBloqueada");
            }

            if (usuario.PasswordHash == password)
            {
                usuario.IntentosFallidos = 0;
                usuario.BloqueadoHasta = null;
                _context.SaveChanges();
                return RedirectToAction("Perfil", "Home");
            }
            else
            {
                usuario.IntentosFallidos++;
                if (usuario.IntentosFallidos >= 3)
                {
                    usuario.BloqueadoHasta = DateTime.Now.AddMinutes(15);
                }
                _context.SaveChanges();
                
                ViewBag.Error = $"Correo o contraseña incorrectos. Intento {usuario.IntentosFallidos} de 3.";
                return View("Login");
            }
        }

        public IActionResult Perfil()
        {
            return View();
        }
        
        public IActionResult CuentaBloqueada()
        {
            return View();
        }
    }
}
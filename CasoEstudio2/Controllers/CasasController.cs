using Microsoft.AspNetCore.Mvc;
using CasoEstudio2.Models;
using System.Data.SqlClient;
using Dapper;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CasoEstudio2.Controllers
{
    public class CasasController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public CasasController(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        }

        [HttpGet]
        public IActionResult Consultar()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var casas = connection.Query<CasasModel>(
                    "ConsultarCasas",
                    commandType: System.Data.CommandType.StoredProcedure
                ).ToList();

                return View(casas);
            }
        }

        [HttpGet]
        public IActionResult Alquilar()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var casasDisponibles = connection.Query<CasasModel>(
                    "ConsultarCasasDisponibles",
                    commandType: System.Data.CommandType.StoredProcedure
                ).ToList();

                ViewBag.Casas = casasDisponibles.Select(c => new SelectListItem
                {
                    Value = c.IdCasa.ToString(),
                    Text = c.DescripcionCasa
                }).ToList();

                return View();
            }
        }

        [HttpPost]
        public IActionResult Alquilar(CasasModel casa)
        {
            if (ModelState.IsValid)
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Execute(
                        "AlquilarCasa",
                        new
                        {
                            IdCasa = casa.IdCasa,
                            UsuarioAlquiler = casa.UsuarioAlquiler
                        },
                        commandType: System.Data.CommandType.StoredProcedure
                    );
                }

                return RedirectToAction("Consultar");
            }

            using (var connection = new SqlConnection(_connectionString))
            {
                var casasDisponibles = connection.Query<CasasModel>(
                    "ConsultarCasasDisponibles",
                    commandType: System.Data.CommandType.StoredProcedure
                ).ToList();

                ViewBag.Casas = casasDisponibles.Select(c => new SelectListItem
                {
                    Value = c.IdCasa.ToString(),
                    Text = c.DescripcionCasa
                }).ToList();

                return View(casa);
            }
        }

        [HttpGet]
        public IActionResult ObtenerPrecio(long IdCasa)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var casa = connection.QueryFirstOrDefault<CasasModel>(
                    "ObtenerPrecioCasa",
                    new { IdCasa = IdCasa },
                    commandType: System.Data.CommandType.StoredProcedure
                );

                return Json(casa);
            }
        }
    }
}

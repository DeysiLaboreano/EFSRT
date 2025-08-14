using Azure.Core;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Aplicacion.Servicios;
using ExperienciaFormativas.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ExperienciaFormativas.Controllers
{
    public class EFSRTController : Controller
    {
        private readonly IEFSRTAppServicio _servicio;

        public EFSRTController(IEFSRTAppServicio servicio)
        {
            _servicio = servicio;
        }

        // Listar todas las experiencias
        public async Task<IActionResult> Index()
        {
            var efsrt = await _servicio.Listar();
            return View(efsrt);
        }

        // Mostrar formulario de Crear o Editar
        public async Task<IActionResult> CrearEditar(int? id)
        {
            if (!id.HasValue || id.Value == 0)
            {
                return PartialView("CrearEditar", new EFSRTDTO());
            }

            var efsrt = await _servicio.ObtenerPorId(id.Value);
            return PartialView("CrearEditar", efsrt);
        }

        // Guardar nueva experiencia
        [HttpPost]
        public async Task<IActionResult> Guardar(EFSRTDTO efsrt)
        {
            if (ModelState.IsValid)
            {
                await _servicio.Crear(efsrt);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true, redirect = Url.Action("Index") });

                return RedirectToAction("Index");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("CrearEditar", efsrt);

            return View("CrearEditar", efsrt);
        }

        // Actualizar experiencia existente
        [HttpPost]
        public async Task<IActionResult> Actualizar(EFSRTDTO efsrt)
        {
            if (ModelState.IsValid)
            {
                await _servicio.Actualizar(efsrt);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true, redirect = Url.Action("Index") });

                return RedirectToAction("Index");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("CrearEditar", efsrt);

            return View("CrearEditar", efsrt);
        }

        // Eliminar experiencia
        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _servicio.Eliminar(id);
            return Json(new { success = true, message = "Experiencia eliminada con éxito" });
        }

        // Detalle de una experiencia
        public async Task<IActionResult> Detalle(int id)
        {
            var efsrt = await _servicio.ObtenerPorId(id);
            return View(efsrt);
        }
    }
}
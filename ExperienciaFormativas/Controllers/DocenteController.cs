using Azure.Core;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ExperienciaFormativas.Controllers
{
    public class DocenteController : Controller
    {
        private readonly IDocenteAppServicio _servicio;

        public DocenteController(IDocenteAppServicio servicio)
        {
            _servicio = servicio;
        }

        public async Task<IActionResult> Index()
        {
            var docentes = await _servicio.Listar();
            return View(docentes);
        }

        // Mostrar formulario de Crear o Editar
        public async Task<IActionResult> CrearEditar(int? id)
        {
            if (!id.HasValue || id.Value == 0)
            {
                return PartialView("CrearEditar", new DocenteDTO());
            }

            var docente = await _servicio.ObtenerPorId(id.Value);
            return PartialView("CrearEditar", docente);
        }

        // Guardar nuevo docente
        [HttpPost]
        public async Task<IActionResult> Guardar(DocenteDTO docente)
        {
            if (ModelState.IsValid)
            {
                await _servicio.Crear(docente);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true, redirect = Url.Action("Index") });

                return RedirectToAction("Index");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("CrearEditar", docente);

            return View("CrearEditar", docente);
        }

        // Actualizar docente existente
        [HttpPost]
        public async Task<IActionResult> Actualizar(DocenteDTO docente)
        {
            if (ModelState.IsValid)
            {
                await _servicio.Actualizar(docente);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true, redirect = Url.Action("Index") });

                return RedirectToAction("Index");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("CrearEditar", docente);

            return View("CrearEditar", docente);
        }

        // Eliminar
        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _servicio.Eliminar(id);
            return Json(new { success = true, message = "Docente eliminado con éxito" });
        }

        // Detalle
        public async Task<IActionResult> Detalle(int id)
        {
            var docente = await _servicio.ObtenerPorId(id);
            return View(docente);
        }
    }
}

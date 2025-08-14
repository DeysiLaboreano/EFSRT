using Azure.Core;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Aplicacion.Servicios;
using ExperienciaFormativas.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ExperienciaFormativas.Controllers
{
    public class EstudianteController : Controller
    {
        private readonly IEstudianteAppServicio _servicio;

        public EstudianteController(IEstudianteAppServicio servicio)
        {
            _servicio = servicio;
        }

        public async Task<IActionResult> Index()
        {
            var estudiante = await _servicio.Listar();
            return View(estudiante);
        }

        // Mostrar formulario de Crear o Editar
        public async Task<IActionResult> CrearEditar(int? id)
        {
            if (!id.HasValue || id.Value == 0)
            {
                return PartialView("CrearEditar", new EstudianteDTO());
            }

            var estudiante = await _servicio.ObtenerPorId(id.Value);
            return PartialView("CrearEditar", estudiante);
        }

        // Guardar nuevo docente
        [HttpPost]
        public async Task<IActionResult> Guardar(EstudianteDTO estudiante)
        {
            if (ModelState.IsValid)
            {
                await _servicio.Crear(estudiante);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true, redirect = Url.Action("Index") });

                return RedirectToAction("Index");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("CrearEditar", estudiante);

            return View("CrearEditar", estudiante);
        }

        // Actualizar docente existente
        [HttpPost]
        public async Task<IActionResult> Actualizar(EstudianteDTO estudiante)
        {
            if (ModelState.IsValid)
            {
                await _servicio.Actualizar(estudiante);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true, redirect = Url.Action("Index") });

                return RedirectToAction("Index");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("CrearEditar", estudiante);

            return View("CrearEditar", estudiante);
        }

        // Eliminar
        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _servicio.Eliminar(id);
            return Json(new { success = true, message = "Estudiante eliminado con éxito" });
        }

        // Detalle
        public async Task<IActionResult> Detalle(int id)
        {
            var estudiante = await _servicio.ObtenerPorId(id);
            return View(estudiante);
        }
    }
}

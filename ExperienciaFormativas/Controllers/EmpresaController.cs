using Azure.Core;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ExperienciaFormativas.Controllers
{
    public class EmpresaController: Controller
    {
        private readonly IEmpresaAppServicio _servicio;

    public EmpresaController(IEmpresaAppServicio servicio)
    {
        _servicio = servicio;
    }

    public async Task<IActionResult> Index()
    {
        var empresas = await _servicio.Listar();
        return View(empresas);
    }

    // Mostrar formulario de Crear o Editar
    public async Task<IActionResult> CrearEditar(int? id)
    {
        if (!id.HasValue || id.Value == 0)
        {
            return PartialView("CrearEditar", new EmpresaDTO());
        }

        var empresa = await _servicio.ObtenerPorId(id.Value);
        return PartialView("CrearEditar", empresa);
    }

    // Guardar nuevo docente
    [HttpPost]
    public async Task<IActionResult> Guardar(EmpresaDTO empresa)
    {
        if (ModelState.IsValid)
        {
            await _servicio.Crear(empresa);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { success = true, redirect = Url.Action("Index") });

            return RedirectToAction("Index");
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("CrearEditar", empresa);

        return View("CrearEditar", empresa);
    }

    // Actualizar docente existente
    [HttpPost]
    public async Task<IActionResult> Actualizar(EmpresaDTO empresa)
    {
        if (ModelState.IsValid)
        {
            await _servicio.Actualizar(empresa);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { success = true, redirect = Url.Action("Index") });

            return RedirectToAction("Index");
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("CrearEditar", empresa);

        return View("CrearEditar", empresa);
    }

    // Eliminar
    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.Eliminar(id);
        return Json(new { success = true, message = "Empresa eliminado con éxito" });
    }

    // Detalle
    public async Task<IActionResult> Detalle(int id)
    {
        var empresa = await _servicio.ObtenerPorId(id);
        return View(empresa);
    }
}
}

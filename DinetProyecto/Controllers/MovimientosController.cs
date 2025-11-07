using DinetProyecto.Data;
using DinetProyecto.Models;
using Microsoft.AspNetCore.Mvc;

namespace DinetProyecto.Controllers
{
    public class MovimientosController : Controller
    {
        private readonly IMovRepository _repo;
        public MovimientosController (IMovRepository repo) => _repo = repo;

        [HttpGet]
        public IActionResult Index(DateTime? fechaIni, DateTime? fechaFin, string? tipoMov, string? nroDoc)
        {
            var filtro = new MovInvFiltro
            {
                FechaIni = fechaIni,
                FechaFin = fechaFin,
                TipoMovimiento = string.IsNullOrWhiteSpace(tipoMov) ? null : tipoMov.Trim(),
                NroDocumento = string.IsNullOrWhiteSpace(nroDoc) ? null : nroDoc.Trim(),
            };

            var movimientos = _repo.Buscar(filtro) ??  new List<MovInvRow>();
            ViewBag.Filtro = filtro ?? new MovInvFiltro();
            return View(movimientos);
        }

        [HttpGet]
        public IActionResult Detalle(
            string codCia, string compania, string almacen,
            string tipoMov, string tipoDoc, string nroDoc, string codItem2)
        {
            var det = _repo.Detalle(codCia,compania, almacen, tipoMov, tipoDoc, nroDoc, codItem2)  ?? new List<UbicacionRow>();
            return PartialView("_Detalle",det);
        }
    }
}

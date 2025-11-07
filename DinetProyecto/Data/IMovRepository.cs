namespace DinetProyecto.Data
{
    using System.Collections.Generic;
    using DinetProyecto.Models;


    public interface IMovRepository
    {
        List<MovInvRow> Buscar(MovInvFiltro f);
        List<UbicacionRow> Detalle(
            string codCia, string compania, string almacen,
            string tipoMov, string tipoDoc, string nroDoc, string codItem2);

    }
}

namespace DinetProyecto.Models
{
    public class MovInvRow
    {
        public string? COD_CIA { get; set; } = "";
        public string? COMPANIA_VENTA_3 { get; set; } = "";

        public string? ALMACEN_VENTA { get; set; } = "";

        public string? TIPO_MOVIMIENTO { get; set; } = "";

        public string? TIPO_DOCUMENTO { get; set; } = "";

        public string? NRO_DOCUMENTO { get; set; } = "";

        public DateTime? FECHA_TRANSACCION { get; set; }

        public string? COD_ITEM_2 { get; set; } = "";

        public string? UM_ITEM_3 { get; set; } = "";

        public decimal? CANTIDAD { get; set; }




        public int? COD_LOTE { get; set; }

        public string? COD_ESTADO { get; set; }

        public string? ZONA { get; set; }

        public string? RACK { get; set; }

        public string? NIVEL { get; set; }

        public string? CASILLERO { get; set; }

        public string? PALLET { get; set; }

        public decimal? CANTIDAD_UBICACION { get; set; }

        public string? UM_UBICACION { get; set; }

    }
}

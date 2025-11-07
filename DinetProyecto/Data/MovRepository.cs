using Microsoft.Data.SqlClient;
using System.Data;
using DinetProyecto.Models;

namespace DinetProyecto.Data
{
    public class MovRepository : IMovRepository
    {
        private readonly string _cs;

        public MovRepository(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("Default")
                ?? throw new InvalidOperationException("Fallo la conexion con la BD");
        }

        public List<MovInvRow> Buscar(MovInvFiltro f)
        {
            var list = new List<MovInvRow>();

            using var con = new SqlConnection(_cs);
            using var cmd = con.CreateCommand();
            cmd.CommandText = "dbo.sp_Movimientos_Buscar";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@FechaIni", SqlDbType.Date)
            { Value = (object?)f.FechaIni ?? DBNull.Value });

            cmd.Parameters.Add(new SqlParameter("@FechaFin", SqlDbType.Date)
            { Value = (object?)f.FechaFin ?? DBNull.Value });

            cmd.Parameters.Add(new SqlParameter("@TipoMovimientos", SqlDbType.VarChar, 2) 
            { Value = (object?)f.TipoMovimiento ?? DBNull.Value });

            cmd.Parameters.Add(new SqlParameter("@NroDocumento", SqlDbType.VarChar, 8) 
            { Value = (object?)f.NroDocumento ?? DBNull.Value });

            con.Open();
            using var rd = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            while (rd.Read())
            {
                list.Add(new MovInvRow
                {
                    COD_CIA = rd.GetString(rd.GetOrdinal("COD_CIA")),
                    COMPANIA_VENTA_3 = rd.GetString(rd.GetOrdinal("COMPANIA_VENTA_3")),
                    ALMACEN_VENTA = rd.GetString(rd.GetOrdinal("ALMACEN_VENTA")),
                    TIPO_MOVIMIENTO = rd.GetString(rd.GetOrdinal("TIPO_MOVIMIENTO")),
                    TIPO_DOCUMENTO = rd.GetString(rd.GetOrdinal("TIPO_DOCUMENTO")),
                    NRO_DOCUMENTO = rd.GetString(rd.GetOrdinal("NRO_DOCUMENTO")),
                    FECHA_TRANSACCION = rd.IsDBNull(rd.GetOrdinal("FECHA_TRANSACCION"))
                                          ? (DateTime?)null
                                          : rd.GetDateTime(rd.GetOrdinal("FECHA_TRANSACCION")),
                    COD_ITEM_2 = rd.GetString(rd.GetOrdinal("COD_ITEM_2")),
                    UM_ITEM_3 = rd.IsDBNull(rd.GetOrdinal("UM_ITEM_3"))
                                          ? ""
                                          : rd.GetString(rd.GetOrdinal("UM_ITEM_3")),
                    CANTIDAD = rd.IsDBNull(rd.GetOrdinal("CANTIDAD"))
                                          ? (decimal?)null
                                          : rd.GetDecimal(rd.GetOrdinal("CANTIDAD"))
                });
            }

            return list; 
        }

        public List<UbicacionRow> Detalle(
            string codCia, string compania, string almacen,
            string tipoMov, string tipoDoc, string nroDoc, string codItem2)
        {
            var list = new List<UbicacionRow>();

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("dbo.sp_Movimiento_DetalleUbicacion", con) 
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddRange(new[]
            {
                new SqlParameter("@COD_CIA", SqlDbType.VarChar, 2){ Value = codCia },
                new SqlParameter("@COMPANIA_VENTA_3", SqlDbType.VarChar, 2){ Value = compania },
                new SqlParameter("@ALMACEN_VENTA", SqlDbType.VarChar, 2){ Value = almacen },
                new SqlParameter("@TIPO_MOVIMIENTO", SqlDbType.VarChar, 2){ Value = tipoMov },
                new SqlParameter("@TIPO_DOCUMENTO", SqlDbType.VarChar, 2){ Value = tipoDoc },
                new SqlParameter("@NRO_DOCUMENTO", SqlDbType.VarChar, 8){ Value = nroDoc },
                new SqlParameter("@COD_ITEM_2", SqlDbType.VarChar, 20){ Value = codItem2 }
            });

            con.Open();
            using var rd = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            while (rd.Read())
            {
                list.Add(new UbicacionRow
                {
                    COD_CIA = rd.GetString(rd.GetOrdinal("COD_CIA")),
                    COMPANIA_VENTA_3 = rd.GetString(rd.GetOrdinal("COMPANIA_VENTA_3")),
                    ALMACEN_VENTA = rd.GetString(rd.GetOrdinal("ALMACEN_VENTA")),
                    TIPO_MOVIMIENTO = rd.GetString(rd.GetOrdinal("TIPO_MOVIMIENTO")),
                    TIPO_DOCUMENTO = rd.GetString(rd.GetOrdinal("TIPO_DOCUMENTO")),
                    NRO_DOCUMENTO = rd.GetString(rd.GetOrdinal("NRO_DOCUMENTO")),
                    COD_ITEM_2 = rd.GetString(rd.GetOrdinal("COD_ITEM_2")),
                    COD_LOTE = rd.IsDBNull(rd.GetOrdinal("COD_LOTE")) ? (int?)null : rd.GetInt32(rd.GetOrdinal("COD_LOTE")),
                    COD_ESTADO = rd.IsDBNull(rd.GetOrdinal("COD_ESTADO")) ? null : rd.GetString(rd.GetOrdinal("COD_ESTADO")),
                    ZONA = rd.IsDBNull(rd.GetOrdinal("ZONA")) ? null : rd.GetString(rd.GetOrdinal("ZONA")),
                    RACK = rd.IsDBNull(rd.GetOrdinal("RACK")) ? null : rd.GetString(rd.GetOrdinal("RACK")),
                    NIVEL = rd.IsDBNull(rd.GetOrdinal("NIVEL")) ? null : rd.GetString(rd.GetOrdinal("NIVEL")),
                    CASILLERO = rd.IsDBNull(rd.GetOrdinal("CASILLERO")) ? null : rd.GetString(rd.GetOrdinal("CASILLERO")),
                    PALLET = rd.IsDBNull(rd.GetOrdinal("PALLET")) ? null : rd.GetString(rd.GetOrdinal("PALLET")),
                    UM_MOV = rd.IsDBNull(rd.GetOrdinal("UM_MOV")) ? null : rd.GetString(rd.GetOrdinal("UM_MOV")),
                    CANTIDAD = rd.IsDBNull(rd.GetOrdinal("CANTIDAD")) ? (decimal?)null : rd.GetDecimal(rd.GetOrdinal("CANTIDAD"))
                });
            }

            return list;
        }
    }
}

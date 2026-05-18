using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public class VoucherDatos
    {

        public Voucher ObtenerPorCodigo(string codigoVoucher)
        {

            Voucher voucherEncontrado = null;
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.SetearConsulta("SELECT CodigoVoucher, IdCliente, FechaCanje, IdArticulo FROM VOUCHERS WHERE CodigoVoucher = @Codigo");
                datos.SetearParametro("@Codigo", codigoVoucher);

                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    voucherEncontrado = new Voucher();
                    voucherEncontrado.CodigoVoucher = (string)datos.Lector["CodigoVoucher"];

                    if (!(datos.Lector["IdCliente"] is DBNull))
                    {
                        voucherEncontrado.IdCliente = (int)datos.Lector["IdCliente"];
                    }

                    if (!(datos.Lector["FechaCanje"] is DBNull))
                    {
                        voucherEncontrado.FechaCanje = (DateTime)datos.Lector["FechaCanje"];
                    }

                    if (!(datos.Lector["IdArticulo"] is DBNull))
                    {
                        voucherEncontrado.IdArticulo = (int)datos.Lector["IdArticulo"];
                    }
                }
                return voucherEncontrado;

            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }

        }

    }
}

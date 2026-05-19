using AccesoDatos;
using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class VoucherNegocio
    {

        private VoucherDatos datos = new VoucherDatos();

        public Voucher ValidarVoucher(string codigo)
        {

            Voucher voucher = datos.ObtenerPorCodigo(codigo);

            if (voucher == null)
            {
                throw new Exception("El codigo de voucher ingresado no existe.");
            }

            if (voucher.IdCliente.HasValue || voucher.FechaCanje.HasValue)
            {
                throw new Exception("Este voucher ya ha sido utilizado en la promocion.");
            }

            return voucher;

        }

        public void CanjearVoucher(string codigoVoucher, int idCliente, int idArticulo)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(codigoVoucher) || idCliente <= 0 || idArticulo <= 0)
                {
                    throw new Exception("Los datos para realizar el canje del voucher están incompletos.");
                }
                datos.ActualizarVoucher(codigoVoucher, idCliente, idArticulo);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

    }
}

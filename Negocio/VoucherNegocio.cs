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

    }
}

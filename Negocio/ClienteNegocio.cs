using AccesoDatos;
using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class ClienteNegocio
    {

        private ClienteDatos datosCliente = new ClienteDatos();
        
        public Cliente BuscarPorDni(string dni)
        {

            if (string.IsNullOrWhiteSpace(dni))
            {
                throw new Exception("El DNI es obligatorio para la consulta.");
            }
                return datosCliente.BuscarPorDocumento(dni);

        }

        public int RegistrarNuevo(Cliente nuevo)
        {

            if(string.IsNullOrWhiteSpace(nuevo.Documento) ||
               string.IsNullOrWhiteSpace(nuevo.Nombre) ||
               string.IsNullOrWhiteSpace(nuevo.Apellido) ||
               string.IsNullOrWhiteSpace(nuevo.Email))
            {
                throw new Exception("Todos los campos del formulario son obligatorios.");
            }

            if (!nuevo.Email.Contains("@") || !nuevo.Email.Contains("."))
            {
                throw new Exception("El formato del correo electrónico no es válido.");
            }

            return datosCliente.Insertar(nuevo);

        }

    }
}

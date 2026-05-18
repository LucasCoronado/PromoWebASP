using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public class ClienteDatos
    {
        public Cliente BuscarPorDocumento(string documento)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearConsulta("SELECT Id, Documento, Nombre, Apellido, Email, Direccion, Ciudad, CP FROM CLIENTES WHERE Documento = @documento");
                datos.SetearParametro("@documento", documento);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    Cliente aux = new Cliente();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.Documento = (string)datos.Lector["Documento"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Apellido = (string)datos.Lector["Apellido"];
                    aux.Email = (string)datos.Lector["Email"];
                    aux.Direccion = (string)datos.Lector["Direccion"];
                    aux.Ciudad = (string)datos.Lector["Ciudad"];
                    aux.CodigoPostal = (int)datos.Lector["CP"];

                    return aux; 
                }

                return null; // El Lector.Read() dio false cliente no existe
            }
            catch (Exception ex)
            {
                throw ex; 
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public int Insertar(Cliente nuevo)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                // Usamos OUTPUT INSERTED.Id para que la consulta devuelva el ID autogenerado
                datos.SetearConsulta("INSERT INTO CLIENTES (Documento, Nombre, Apellido, Email, Direccion, Ciudad, CP) OUTPUT INSERTED.Id VALUES (@doc, @nom, @ape, @email, @dir, @ciu, @cp)");

                datos.SetearParametro("@doc", nuevo.Documento);
                datos.SetearParametro("@nom", nuevo.Nombre);
                datos.SetearParametro("@ape", nuevo.Apellido);
                datos.SetearParametro("@email", nuevo.Email);
                datos.SetearParametro("@dir", nuevo.Direccion);
                datos.SetearParametro("@ciu", nuevo.Ciudad);
                datos.SetearParametro("@cp", nuevo.CodigoPostal);
                
                return (int)datos.EjecutarScalar();
            }
            catch (Exception ex)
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

using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public class ImagenDatos
    {

        public List<Imagen> ListarPorIdArticulo(int IdArticulo)
        {
            List<Imagen> lista = new List<Imagen>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                string consulta = "SELECT Id, IdArticulo, ImagenUrl from IMAGENES WHERE IdArticulo = @IdArticulo;";
                datos.SetearConsulta(consulta);
                datos.SetearParametro("@IdArticulo", IdArticulo);
                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    Imagen aux = new Imagen();

                    aux.Id = (int)datos.Lector["Id"];
                    aux.IdArticulo = (int)datos.Lector["IdArticulo"];
                    if (!(datos.Lector["ImagenUrl"] is DBNull))
                        aux.ImagenUrl = (string)datos.Lector["ImagenUrl"];
                    else
                        aux.ImagenUrl = "https://placehold.co/600x400";

                    lista.Add(aux);

                }
                return lista;

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

    }
}

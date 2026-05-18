using AccesoDatos;
using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class ArticuloNegocio
    {

        private ArticuloDatos datosArticulo = new ArticuloDatos();
        private ImagenDatos datosImagen = new ImagenDatos();

        public List<Articulo> ListarPremios()
        {

            try
            {
                List<Articulo> listaArticulos = datosArticulo.Listar();

                foreach (Articulo art in listaArticulos)
                {
                    art.Imagenes = datosImagen.ListarPorIdArticulo(art.Id);
                }

                return listaArticulos;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

    }
}

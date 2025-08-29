using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class ImagenUsuario  
    {
       public string IdImagenUsuario { get; set; }

       // public int IdImagenUsuario { get; set; }
        public byte[] Imagen { get; set; } //varbinary -- arreglo de bytes 

        public string Descripcion { get; set; }
        public string Nombre { get; set; }
        public List<object> ImagenesUsuarios { get; set; }
    }
}

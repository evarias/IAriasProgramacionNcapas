using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Usuario
    {
        //GET OBTENER
        //SET REMPLAZAR 
        // Get
        // Obetenerlos datos

        // Set 
        // Establecer un nuevo a esa propiedad.
        public int IdUsuario { get; set; }
        public string UserName { get; set; }

        public string Nombre { get; set; }

        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Sexo { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string FechaNacimiento { get; set; }
        public string Curp { get; set; }
        public List<Object> Usuarios { get; set; }
        public ML.Rol Rol { get; set; } // Propiedad de navegacion
        public ML.ImagenUsuario ImagenUsuario { get; set; }
        public ML.Direccion  Direccion { get; set; }



    }
}


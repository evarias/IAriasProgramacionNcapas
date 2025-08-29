using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Rol
    {
        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    var query = (from RolDB in context.Rols select RolDB).ToList();

                    result.Objects = new List<object>();
                    if (query != null && query.ToList().Count > 0)
                    {

                        foreach (var obt in query)
                        {
                            ML.Rol rol = new ML.Rol();
                            rol.IdRol = obt.IdRol;
                            rol.Nombre = obt.Nombre;

                            result.Objects.Add(rol);

                        }
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontraron registros";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Colonia
    {
        public static ML.Result GetByIMunicipio(int IdMunicipio)
        {
            ML.Result result = new ML.Result();

            try {   
                
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    var resulQuery = context.ColoniaGetByIdMunicipio(IdMunicipio).ToList();

                    if (resulQuery != null)
                    {
                        result.Objects = new List<object>();

                        foreach (var coloniabd in resulQuery)
                        {

                            ML.Colonia colonia = new ML.Colonia();
                            colonia.Municipio = new ML.Municipio();

                            colonia.IdColonia = coloniabd.IdColonia;
                            colonia.Nombre = coloniabd.Nombre;
                            colonia.Municipio.IdMunicipio = (int)coloniabd.IdMunicipio;

                            result.Objects.Add(colonia);

                        }
                    }
                    result.Correct = true;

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

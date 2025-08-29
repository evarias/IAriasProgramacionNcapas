using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Municipio
    {
        public static ML.Result GetByIdEstado(int IdEstado)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    var resulQuery = context.MunicipioGetByIdEstado(IdEstado).ToList();

                    if (resulQuery != null)
                    {
                        result.Objects = new List<object>();

                        foreach (var municipioDB in resulQuery)
                        {
                            ML.Municipio municipio = new ML.Municipio();
                            municipio.Estado = new ML.Estado();

                            municipio.IdMunicipio = municipioDB.IdMunicipio;
                            municipio.Nombre = municipioDB.Nombre;
                            municipio.Estado.IdEstado = (int)municipioDB.IdEstado;

                            result.Objects.Add(municipio);

                        }

                        result.Correct = true;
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

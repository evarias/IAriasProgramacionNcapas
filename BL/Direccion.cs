using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Direccion
    {
        public static ML.Result Add(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {

                    DL_EF.Direccion direccion = new DL_EF.Direccion();
                    direccion.Calle = usuario.Direccion.Calle;
                    direccion.NumeroExterior = usuario.Direccion.NumeroExterior;
                    direccion.NumeroInterior = usuario.Direccion.NumeroInterior;
                    direccion.IdColonia = usuario.Direccion.Colonia.IdColonia;
                    direccion.IdUsuario = usuario.IdUsuario;

                    context.Direccions.Add(direccion);

                    int rowsAffected = context.SaveChanges();

                    if (rowsAffected > 0)
                    {
                        result.Correct = true;
                       
                    }
                    else
                    {
                        result.Correct = false;
                      
                    }

                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result GetByIdUsuarioEFLINQ(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {

                    var query = (from direcccionDB in context.Direccions
                                 
                                 join coloniaDB in context.Colonias on direcccionDB.IdColonia equals coloniaDB.IdColonia
                                 join municipioDB in context.Municipios on coloniaDB.IdMunicipio equals municipioDB.IdMunicipio
                                 join estadoDB in context.Estadoes on municipioDB.IdEstado equals estadoDB.IdEstado
                                 where direcccionDB.IdUsuario == IdUsuario

                                 select new
                                 {
                                 
                                     direcccionDB,
                                     coloniaDB,
                                     municipioDB,
                                     estadoDB
                                 }).SingleOrDefault();



                    if (query != null)
                    {
                        ML.Direccion direccion = new ML.Direccion();

                        direccion.Colonia = new ML.Colonia();
                        direccion.Colonia.Municipio = new ML.Municipio();
                        direccion.Colonia.Municipio.Estado = new ML.Estado();

                        direccion.IdDireccion = query.direcccionDB.IdDireccion;
                        direccion.Calle = query.direcccionDB.Calle;
                        direccion.NumeroInterior = query.direcccionDB.NumeroInterior;
                        direccion.NumeroExterior = query.direcccionDB.NumeroExterior;


                        direccion.Colonia.IdColonia = query.direcccionDB.Colonia.IdColonia;

                        direccion.Colonia.Municipio.IdMunicipio = query.direcccionDB.Colonia.Municipio.IdMunicipio;
                        direccion.Colonia.Municipio.Nombre = query.direcccionDB.Colonia.Municipio.Nombre;
                        direccion.Colonia.Municipio.Estado.IdEstado = query.direcccionDB.Colonia.Municipio.Estado.IdEstado;


                        result.Correct = true;
                        result.Object = direccion;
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

        public static ML.Result DeleteByIdUsuario(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {

                    var direccionvar = (from direcccionDB in context.Direccions where direcccionDB.IdUsuario == IdUsuario select direcccionDB).SingleOrDefault();

                    if (direccionvar != null)
                    {
                        context.Direccions.Remove(direccionvar);

                        context.SaveChanges();
                    }          

                }
                result.Correct = true;

            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public static ML.Result Delete(int IdDireccion)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    var resultQuery = (from DireccionDB in context.Direccions
                                       where DireccionDB.IdDireccion == IdDireccion
                                       select DireccionDB).SingleOrDefault();

                    context.Direccions.Remove(resultQuery);
                    context.SaveChanges();

                }
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;

            }

            return result;
        }


        public static ML.Result Update(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {

                    var query = (from DireccionDB in context.Direccions where DireccionDB.IdUsuario == usuario.IdUsuario select DireccionDB).SingleOrDefault();


                    if (query != null)
                    {

                        query.Calle = usuario.Direccion.Calle;
                        query.NumeroExterior = usuario.Direccion.NumeroExterior;
                        query.NumeroInterior = usuario.Direccion.NumeroInterior;
                        query.IdColonia = usuario.Direccion.Colonia.IdColonia;


                        int rowsAffected = context.SaveChanges();
                       
                        if (rowsAffected > 0)
                        {
                            result.Correct = true;

                        }
                     
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontró la dirección del usuario para actualizar.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

    }
}

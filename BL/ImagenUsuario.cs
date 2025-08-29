using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class ImagenUsuario
    {
        public static ML.Result AddLINQ(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {


                    // IdUsuario
                    DL_EF.ImagenUsuario nuevaImagen = new DL_EF.ImagenUsuario();
                    nuevaImagen.IdUsuario = usuario.IdUsuario;
                    nuevaImagen.Imagen = usuario.ImagenUsuario.Imagen;
                    nuevaImagen.Nombre = usuario.ImagenUsuario.Nombre;
                    nuevaImagen.Descripcion = usuario.ImagenUsuario.Descripcion;    


                    context.ImagenUsuarios.Add(nuevaImagen);
                  

                    int filasaffectadas = context.SaveChanges();
                    if (filasaffectadas > 0 )
                    {

                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                    }
                }

            }
            catch(Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public static ML.Result GetByIdUsuario(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    var resultQuery = (from ImagenUsuarioDB in context.ImagenUsuarios
                                       where ImagenUsuarioDB.IdUsuario == IdUsuario
                                       select ImagenUsuarioDB).ToList();

                    if (resultQuery.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (DL_EF.ImagenUsuario obj in resultQuery)
                        {

                            ML.ImagenUsuario imagenUsuario = new ML.ImagenUsuario();
                            imagenUsuario.IdImagenUsuario = obj.IdImagenUsuario.ToString();
                            imagenUsuario.Nombre = obj.Nombre;
                            imagenUsuario.Descripcion = obj.Descripcion;
                            imagenUsuario.Imagen = obj.Imagen;

                            result.Objects.Add(imagenUsuario);
                        }

                        result.Correct = true;
                    }
                }

            }
            catch(Exception ex)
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

                    //con el id de mi usuario obtengo las imagenes que esten registradas ya que 1 usuario : N imagenes 
                    var imagenes = (from ImagenUsuarioDB in context.ImagenUsuarios where ImagenUsuarioDB.IdUsuario == IdUsuario select ImagenUsuarioDB).ToList();
                        //context.ImagenUsuarios.Where(img => img.IdUsuario == IdUsuario).ToList();

                    if (imagenes != null)
                    {
                        foreach (var img in imagenes)
                        {
                            context.ImagenUsuarios.Remove(img);
                        }

                         
                        context.SaveChanges();
                    }

                    result.Correct = true;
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

        public static ML.Result Delete(string IdImagenUsuario)
        {
            ML.Result result = new ML.Result();

            int IdImagenUsuarioInt = int.Parse(IdImagenUsuario);

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    var resultQuery = (from ImagenUsuarioDB in context.ImagenUsuarios
                                       where ImagenUsuarioDB.IdImagenUsuario == IdImagenUsuarioInt
                                       select ImagenUsuarioDB).SingleOrDefault();
                   
                    context.ImagenUsuarios.Remove(resultQuery);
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




    }
}

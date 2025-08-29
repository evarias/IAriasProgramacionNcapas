using BL;
using Microsoft.AspNet.Identity;
using ML;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace PL_MVC.Controllers
{
    public class UsuarioController : Controller
    {
        // GET: Usuario

        [HttpGet]

        public ActionResult GetAll(string mensaje = null)  //Action Method 
        {
            ML.Usuario usuario = new ML.Usuario();

            ViewBag.Mensaje = mensaje;

            //BL
            ML.Result result = BL.Usuario.GetAllLINQ();
            //ML.Result result = BL.Usuario.UsuarioGetAllEF();

            if (result.Correct)
            {
                usuario.Usuarios = result.Objects;
            }
            else
            {
                ViewBag.mensaje = result.ErrorMessage;
            }
            return View(usuario);
        }

        [HttpGet]
        public ActionResult DeleteImagen(string IdImagenUsuario, int? IdUsuario)
        {

            ML.ImagenUsuario imagenUsuario = new ML.ImagenUsuario(); //voy a instanciar para mi imagen 

            if (Session["ListaImagenes"] != null)
            {
                imagenUsuario.ImagenesUsuarios = (Session["ListaImagenes"]) as List<object>; //unboxing

                foreach (ML.ImagenUsuario obj in imagenUsuario.ImagenesUsuarios.Cast<ML.ImagenUsuario>())
                {
                    if (obj.IdImagenUsuario == IdImagenUsuario)
                    {
                        imagenUsuario.ImagenesUsuarios.Remove(obj);
                        break;
                    }

                }
                Session["ListaImagenes"] = imagenUsuario.ImagenesUsuarios; //boxing para guardar mi lista de imagenes
            }
            else
            {
                ViewBag.Error = "No existen elementos en la sesion ";
            }

            int x;

            bool PudoConvertir = int.TryParse(IdImagenUsuario, out x);

            if (PudoConvertir == true)
            {

                ML.Result result = BL.ImagenUsuario.Delete(IdImagenUsuario);
            }
            return RedirectToAction("Form", new { IdUsuario, BorrarSesion = false });
        }

        [HttpGet]  // Mostrar la vista
        public ActionResult Form(int? IdUsuario, bool? BorrarSesion) //Add, update
        {

            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();
            usuario.ImagenUsuario = new ML.ImagenUsuario();
            usuario.Direccion = new ML.Direccion();
            usuario.Direccion.Colonia = new ML.Colonia();
            usuario.Direccion.Colonia.Municipio = new ML.Municipio();
            usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();


            if (Session["ModelUsuario"] != null)
            {
                usuario = (ML.Usuario)Session["ModelUsuario"];

                Session["ModelUsuario"] = null;
            }
            if(BorrarSesion == true)
            {
                if (Session["ListaImagenes"] != null)
                {
                    Session["ListaImagenes"] = null;
                }
                usuario.ImagenUsuario = new ML.ImagenUsuario();
            }
           
            ML.Result resultEstados = BL.Estado.GetAll();
            if (resultEstados.Correct)
            {
                usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstados.Objects;
            }
            if (usuario.Direccion.Colonia.Municipio.Estado.IdEstado > 0)
            {
                ML.Result resultMunicipios = BL.Municipio.GetByIdEstado(usuario.Direccion.Colonia.Municipio.Estado.IdEstado);
                if (resultMunicipios.Correct)
                    usuario.Direccion.Colonia.Municipio.Municipios = resultMunicipios.Objects;
            }
            if (usuario.Direccion.Colonia.Municipio.IdMunicipio > 0)
            {
                ML.Result resultColonias = BL.Colonia.GetByIMunicipio(usuario.Direccion.Colonia.Municipio.IdMunicipio);
                if (resultColonias.Correct)
                    usuario.Direccion.Colonia.Colonias = resultColonias.Objects;
            }


            if (IdUsuario > 0) //update
            {
                    
                
                ML.Result result = BL.Usuario.UsuarioGetByIdEFLINQ(IdUsuario.Value); //aqui borra el update 
                if (result.Correct)
                {

                    usuario = (ML.Usuario)result.Object; //Unboxing

                    usuario.Direccion = new ML.Direccion();
                    usuario.Direccion.Colonia = new ML.Colonia();
                    usuario.Direccion.Colonia.Municipio = new ML.Municipio();
                    usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();

                    usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstados.Objects;

                    ML.Result RESULTDIRECCION = BL.Direccion.GetByIdUsuarioEFLINQ(IdUsuario.Value);


                    if (RESULTDIRECCION.Correct)
                    {
                        usuario.Direccion = (ML.Direccion)RESULTDIRECCION.Object;

                        ML.Result resultEstados2 = BL.Estado.GetAll();
                        if (resultEstados.Correct)
                        {
                            usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstados.Objects;
                        }

                        ML.Result reultMunicipio = BL.Municipio.GetByIdEstado(usuario.Direccion.Colonia.Municipio.Estado.IdEstado);
                        if (reultMunicipio.Correct)
                        {
                            usuario.Direccion.Colonia.Municipio.Municipios = reultMunicipio.Objects;
                        }

                        ML.Result resultColonia = BL.Colonia.GetByIMunicipio(usuario.Direccion.Colonia.Municipio.IdMunicipio);
                        if (resultColonia.Correct)
                        {
                            usuario.Direccion.Colonia.Colonias = resultColonia.Objects;
                        }

                    }

                }
                else
                {

                }

                ML.Result resultImagenes = BL.ImagenUsuario.GetByIdUsuario(IdUsuario.Value);
                usuario.ImagenUsuario = new ML.ImagenUsuario();

                if (Session["ListaImagenes"] != null)
                {
                    List<object> list1 = (Session["ListaImagenes"]) as List<object>;
                    usuario.ImagenUsuario.ImagenesUsuarios = resultImagenes.Objects;
                    List<object> list2 = resultImagenes.Objects;

                    if (list1 == null)
                    {
                        list1 = new List<object>();
                    }

                    if (list2 == null)
                    {
                        list2 = new List<object>();
                    }

                    var lista3 = list1.Concat(list2).Distinct().ToList();

                    List<ML.ImagenUsuario> list4 = new List<ML.ImagenUsuario>();

                    foreach (ML.ImagenUsuario obj in lista3)
                    {
                        var obj4 = list4.Find(x => x.IdImagenUsuario == obj.IdImagenUsuario);
                        if (obj4 == null)
                        {
                            list4.Add(obj);
                        }
                    }

                    Session["ListaImagenes"] = list4.Cast<object>().Distinct().ToList();
                    usuario.ImagenUsuario.ImagenesUsuarios = list4.Cast<object>().Distinct().ToList();
                    result = BL.Rol.GetAll();
                    usuario.Rol.Roles = result.Objects;
                    return View(usuario);
                }
                else
                {
                    usuario.ImagenUsuario.ImagenesUsuarios = resultImagenes.Objects;
                }


            }


            ML.Result resultDDL = BL.Rol.GetAll(); //llamo a mi metodo
            if (resultDDL.Correct)
            {

                usuario.Rol.Roles = resultDDL.Objects;
                //llamo mi bolsita de roles = le paso mi bolsita lista de roles 
            }



            if (Session["ListaImagenes"] != null)
            {
                List<Object> prueba = (Session["ListaImagenes"]) as List<Object>;
                usuario.ImagenUsuario.ImagenesUsuarios = prueba;
            }


            return View(usuario);
        }

        [HttpPost]  // Recibir datos, guardar datos
        public ActionResult Form(ML.Usuario usuario, string Action) //cargar umagenes, crear s usuario 
        {
            ML.Result result = new ML.Result();
            string mensaje;
            if (Action == "GuardarUsuario")
            {

                if (usuario.IdUsuario == 0) // Agrega nuevo usuario
                {
                    result = BL.Usuario.AddRest(usuario);
                    
                    mensaje = result.Correct ? "El usuario se agregó correctamente" : "El usuario no se pudo agregar";

                    if (result.Correct)
                    {
                        int IdUsuario = (int)result.Object;
                        usuario.IdUsuario = IdUsuario;


                        if (usuario.Direccion != null && usuario.Direccion.Calle != null)
                        {
                            ML.Result resultdireccion = BL.Direccion.Add(usuario);

                        }


                        if (Session["ListaImagenes"] != null)
                        {
                            usuario.ImagenUsuario = new ML.ImagenUsuario();
                            usuario.ImagenUsuario.ImagenesUsuarios = Session["ListaImagenes"] as List<object>;

                            if (usuario.ImagenUsuario.ImagenesUsuarios != null && usuario.ImagenUsuario.ImagenesUsuarios.Count > 0)
                            {
                                foreach (ML.ImagenUsuario imagenUsuarioObj in usuario.ImagenUsuario.ImagenesUsuarios)
                                {
                                    usuario.ImagenUsuario = imagenUsuarioObj;
                                    usuario.IdUsuario = IdUsuario;

                                    ML.Result resultInsertarImagen = BL.ImagenUsuario.AddLINQ(usuario);
                                }
                            }
                        }
                    }
                }
                else // Update
                {
                    result = BL.Usuario.UsuarioUpdateEFLINQ(usuario);
                    mensaje = result.Correct ? "El usuario se actualizó correctamente" : "El usuario no se pudo actualizar";

                    int IdUsuario = usuario.IdUsuario;

                    if (IdUsuario > 0)
                    {
                            if (usuario.Direccion != null && usuario.Direccion.Calle != null)
                            {

                                if (usuario.Direccion.IdDireccion != 0)
                                {
                                    result = BL.Direccion.Update(usuario);
                                }
                                else
                                {

                                    ML.Result resultdireccion = BL.Direccion.Add(usuario);

                                }
                                Session["ModelUsuario"] = null;
                            }

                        usuario.ImagenUsuario = new ML.ImagenUsuario();
                        usuario.ImagenUsuario.ImagenesUsuarios = Session["ListaImagenes"] as List<object>;

                        if (usuario.ImagenUsuario.ImagenesUsuarios.Count > 0)
                        {
                            foreach (ML.ImagenUsuario imagenobj in usuario.ImagenUsuario.ImagenesUsuarios)
                            {
                                int idInt;
                                bool pudoConvertir = int.TryParse(imagenobj.IdImagenUsuario, out idInt);

                                if (!pudoConvertir)
                                {
                                    ML.Usuario usuariobj = new ML.Usuario();
                                    usuariobj.ImagenUsuario = imagenobj;
                                    usuariobj.IdUsuario = usuario.IdUsuario;

                                    BL.ImagenUsuario.AddLINQ(usuariobj);
                                }
                            }
                        }
                    }

                }



            }

            else
            {
                usuario.ImagenUsuario.ImagenesUsuarios = new List<object>();//instanciar una lista *******************************************

                HttpPostedFileBase imagen = Request.Files["imgUsuarioInput"]; // Obtiene la imagen subida desde el input del formulario
                                                                              //string -> int
                                                                              //byte[] -> stream
                                                                              //how to convert byte[] to stream

                #region ConvertStreamToByte
                if (imagen.ContentLength > 0) //convertir imagen en arreglo de bytes 
                {
                    MemoryStream target = new MemoryStream();
                    imagen.InputStream.CopyTo(target);
                    byte[] data = target.ToArray();
                    usuario.ImagenUsuario.IdImagenUsuario = Guid.NewGuid().ToString();
                    usuario.ImagenUsuario.Imagen = data;
                    usuario.ImagenUsuario.Nombre = imagen.FileName;
                }
                #endregion



                if (Session["ListaImagenes"] == null)
                {
                    usuario.ImagenUsuario.ImagenesUsuarios.Add(usuario.ImagenUsuario);

                }
                else
                {
                    usuario.ImagenUsuario.ImagenesUsuarios = (Session["ListaImagenes"]) as List<object>;
                    usuario.ImagenUsuario.ImagenesUsuarios.Add(usuario.ImagenUsuario);
                }


                Session["ListaImagenes"] = usuario.ImagenUsuario.ImagenesUsuarios;
                Session["ModelUsuario"] = usuario;
                return RedirectToAction("Form", new { usuario.IdUsuario, BorrarSesion = false });
            }



            return RedirectToAction("GetAll", new { mensaje });
        }

        [HttpGet]
        public ActionResult Delete(int IdUsuario)
        {

            ML.Result imagenresult = new ML.Result();

            ML.Result direccionresult = BL.Direccion.DeleteByIdUsuario(IdUsuario);
            if (direccionresult.Correct)
            {
                //primero elimino a mis imagenes 
                ML.Result resultImagenDelete = BL.ImagenUsuario.DeleteByIdUsuario(IdUsuario);

                if (resultImagenDelete.Correct)
                {
                    //después elimina a mi usuario 
                    ML.Result result = BL.Usuario.UsuarioDeleteEFLINQ(IdUsuario);
                }
            }

            string mensaje = direccionresult.Correct ? "El usuario se borró correctamente" : "No se pudo borrar el usuario";

            return RedirectToAction("GetAll", new { mensaje = mensaje });
        }

        //para mi ddl con jquery
        [HttpGet]
        public JsonResult MunicipioGetByIdEstado(int IdEstado)
        {
            ML.Result resultMunicipio = BL.Municipio.GetByIdEstado(IdEstado);

            return Json(resultMunicipio, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ColoniaGetByIdMunicipio(int IdMunicipio)
        {
            ML.Result resultColonia = BL.Colonia.GetByIMunicipio(IdMunicipio);

            return Json(resultColonia, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult DeleteDireccion(int IdDireccion, int IdUsuario)
        {
            ML.Result result = BL.Direccion.Delete(IdDireccion);
            string mensaje = result.Correct ? "Dirección eliminada correctamente" : "Error al eliminar dirección.";

            return RedirectToAction("Form", new { IdUsuario = IdUsuario, BorrarSesion = false });
        }
    }
}
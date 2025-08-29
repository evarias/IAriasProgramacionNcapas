using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;
//using System.Web.Mvc;

namespace SL_WebApi.Controllers
{
    [RoutePrefix("api")]
    public class UsuarioController : ApiController
    {
        //GET: Usuario
       [HttpPost]
       [Route("Usuario/Add")]
        public IHttpActionResult Add([FromBody] ML.Usuario usuario)
        {
            ML.Result result = BL.Usuario.UsuarioAddLINQ(usuario);
            if (result.Correct)
            {
                return Content(HttpStatusCode.OK, (result.Correct, result.Object));

            }
            else
            {
                return Content(HttpStatusCode.InternalServerError, result.ErrorMessage);
            }
        }

        [HttpPatch] //actualiza solo el campo modificado 
        /*[HttpPut] */ //ACTUALIZA TODOS LOS CAMPOS 
        [Route("Usuario/Update")]
        public IHttpActionResult Update([FromBody] ML.Usuario usuario)
        {
            ML.Result result = BL.Usuario.UsuarioUpdateEFLINQ(usuario);
            if (result.Correct)
            {
                return Content(HttpStatusCode.OK, result.Correct);

            }
            else
            {
                return Content(HttpStatusCode.InternalServerError, result.ErrorMessage);
            }
        }

        [HttpDelete]  
        [Route("Usuario/Delete/{IdUsuario}")]
        public IHttpActionResult Delete(int IdUsuario)
        {
            ML.Result result = BL.Usuario.UsuarioDeleteEFLINQ(IdUsuario);
            if (result.Correct)
            {
                return Content(HttpStatusCode.OK, result.Correct);

            }
            else
            {
                return Content(HttpStatusCode.InternalServerError, result.ErrorMessage);
            }
        }


        [HttpGet]
        [Route("Usuario/GetAll")]
        public IHttpActionResult GetAll()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

            ML.Result result = BL.Usuario.GetAllLINQ();
            if (result.Correct)
            {
                return Content(HttpStatusCode.OK, result.Objects);

            }
            else
            {
                return Content(HttpStatusCode.InternalServerError, result.ErrorMessage);
            }
        }

        [HttpGet]
        [Route("Usuario/GetById/{IdUsuario}")]
        public IHttpActionResult GetById(int IdUsuario)
        {
          
            ML.Result result = BL.Usuario.UsuarioGetByIdEFLINQ(IdUsuario);
            if (result.Correct)
            {
                return Content(HttpStatusCode.OK, result.Object);

            }
            else
            {
                return Content(HttpStatusCode.InternalServerError, result.ErrorMessage);
            }
        }

    }
}
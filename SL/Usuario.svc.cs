using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SL
{
	// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Usuario" en el código, en svc y en el archivo de configuración a la vez.
	// NOTA: para iniciar el Cliente de prueba WCF para probar este servicio, seleccione Usuario.svc o Usuario.svc.cs en el Explorador de soluciones e inicie la depuración.
	public class Usuario : IUsuario
	{
        public SL.Result Add(ML.Usuario usuario)
        {
            ML.Result resultML = BL.Usuario.UsuarioAddLINQ(usuario);

            SL.Result resultSL = new SL.Result();

            resultSL.Correct = resultML.Correct;
            resultSL.ErrorMessage = resultML.ErrorMessage;
            //resultSL.Object = resultML.Object;
            //resultSL.Objects = resultML.Objects;
            resultSL.Ex = resultML.Ex;

            return resultSL;
        }

        public SL.Result Update(ML.Usuario usuario)
        {
            ML.Result resultML = BL.Usuario.UsuarioUpdateEFLINQ(usuario);

            SL.Result resultSL = new SL.Result();

            resultSL.Correct = resultML.Correct;
            resultSL.ErrorMessage = resultML.ErrorMessage;
            //resultSL.Object = resultML.Object;
            //resultSL.Objects = resultML.Objects;
            resultSL.Ex = resultML.Ex;



            return resultSL;
        }

        public SL.Result Delete(int idUsuario)
        {
            ML.Result result = BL.Usuario.UsuarioDeleteEFLINQ(idUsuario);
            return new SL.Result
            {
                Correct = result.Correct,
                ErrorMessage = result.ErrorMessage,
                Ex = result.Ex,
                //Object = result.Object,
                //Objects = result.Objects,
            };
        }


        public SL.Result GetById(int IdUsuario)
        {
            ML.Result result = BL.Usuario.UsuarioGetByIdEFLINQ(IdUsuario);
            return new SL.Result
            {
                Correct = result.Correct,
                ErrorMessage = result.ErrorMessage,
                Ex = result.Ex,
                Object = result.Object,
                Objects = result.Objects
            };
        }

        public SL.Result GetAll()
        {
            ML.Result result = BL.Usuario.GetAllLINQ();
            return new SL.Result
            {
                Correct = result.Correct,
                ErrorMessage = result.ErrorMessage,
                Ex = result.Ex,
                Object = result.Object,
                Objects = result.Objects,
            };
        }





    }
}

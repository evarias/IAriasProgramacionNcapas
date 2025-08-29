using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SL
{
	// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IUsuario" en el código y en el archivo de configuración a la vez.
	[ServiceContract]
    public interface IUsuario
    {
        [OperationContract]
        [ServiceKnownTypeAttribute(typeof(ML.Usuario))]
        SL.Result Add(ML.Usuario usuario);

        [OperationContract]
        [ServiceKnownTypeAttribute(typeof(ML.Usuario))]
        SL.Result Update(ML.Usuario usuario);

        [OperationContract]
        [ServiceKnownTypeAttribute(typeof(ML.Usuario))]
        SL.Result Delete(int IdUsuario);


        [OperationContract]
        [ServiceKnownTypeAttribute(typeof(ML.Usuario))]
        SL.Result GetById(int IdUsuario);


        [OperationContract]
        [ServiceKnownTypeAttribute(typeof(ML.Usuario))]
        SL.Result GetAll();



    }

    [DataContract]
    public class Result
    {
        [DataMember]
        public bool Correct { get; set; }

        [DataMember]
        public string ErrorMessage { get; set; }

        [DataMember]
        public object Object { get; set; }

        [DataMember]
        public List<object> Objects { get; set; }

        [DataMember]
        public Exception Ex { get; set; }

    }
}

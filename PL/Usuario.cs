using ML;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PL
{
    public class Usuario
    {
        //METODOS CON SQLCLIENT 
        public static void Add()
        {
            //creas una instancia 
            ML.Usuario usuario = new ML.Usuario();

            Console.WriteLine("Ingresa tu nombre");
            usuario.Nombre = Console.ReadLine();

            /* Console.WriteLine("Ingresa tu apellido paterno");
             usuario.ApellidoP = Console.ReadLine();

             Console.WriteLine("Ingresa tu apellido materno");
             usuario.ApellidoM = Console.ReadLine();

             Console.WriteLine("Ingresa tu numero telefónico");
             usuario.Telefono = Console.ReadLine();

             Console.WriteLine("Ingresa tu delegación");
             usuario.Delegacion = Console.ReadLine();*/

            ML.Result result = BL.Usuario.Add(usuario);

            if (result.Correct)
            {
                Console.WriteLine("El usuario se registro de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al generar el usuario {result.ErrorMessage}");
            }
        }

        public static void Update()
        {
            //creas una instancia 
            ML.Usuario usuario = new ML.Usuario();

            /*     Console.WriteLine("Dime el ID del usuario que deseas modificar");
                 usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

                 Console.WriteLine("Ingresa tu nombre");
                 usuario.Nombre = Console.ReadLine();

                 Console.WriteLine("Ingresa tu apellido paterno");
                 usuario.ApellidoP = Console.ReadLine();

                 Console.WriteLine("Ingresa tu apellido materno");
                 usuario.ApellidoM = Console.ReadLine();

                 Console.WriteLine("Ingresa tu numero telefónico");
                 usuario.Telefono = Console.ReadLine();

                 Console.WriteLine("Ingresa tu delegación");
                 usuario.Delegacion = Console.ReadLine();*/

            ML.Result result = BL.Usuario.Update(usuario);

            if (result.Correct)
            {
                Console.WriteLine("El usuario se modifico de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al modificar los datos del usuario {result.ErrorMessage}");
            }
        }

        public static void Delete()
        {
            //creas una instancia 
            ML.Usuario usuario = new ML.Usuario();

            Console.WriteLine("Dime el ID del usuario que deseas eliminar");
            //      usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());



            ML.Result result = BL.Usuario.Delete(usuario);

            if (result.Correct)
            {
                Console.WriteLine("El usuario se elimino de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al eliminar los datos del usuario {result.ErrorMessage}");
            }
        }

        public static void AddAP()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol(); // INTANCIA AL MODELO DE ROL solo una vez. // Add Update

            Console.WriteLine("Ingresa el nombre username del usuario");
            usuario.UserName = Console.ReadLine();

            Console.WriteLine("Ingresa tu nombre");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa tu apellido parterno");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu apellido marterno");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu correo");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Ingresa tu contraseña");
            usuario.Password = Console.ReadLine();

            Console.WriteLine("Ingresa tu sexo H = Masculino, F = Femenino ");
            usuario.Sexo = Console.ReadLine();

            Console.WriteLine("Ingresa tu numero de telefono");
            usuario.Telefono = Console.ReadLine();

            Console.WriteLine("Ingresa tu numero de celular");
            usuario.Celular = Console.ReadLine();

            Console.WriteLine("Ingresa tu fecha de nacimiento");
            usuario.FechaNacimiento = Console.ReadLine();

            Console.WriteLine("Ingresa tu curp");
            usuario.Curp = Console.ReadLine();


            Console.WriteLine("Ingresa tu numero de rol de usuario");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Result result = BL.Usuario.AddSP(usuario);

            if (result.Correct)
            {
                Console.WriteLine("El usuario se registro de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al ingresar los datos del usuario {result.ErrorMessage}");
            }


        }

        //metodos con store procedures Y SQL CLIENT
        public static void UserGetById()
        {

            Console.WriteLine("Que usuario quieres buscar");
            int IdUsuario = Convert.ToInt16(Console.ReadLine());
            ML.Result result = BL.Usuario.UsuarioGetById(IdUsuario);


            if (result.Correct)
            {

                Console.WriteLine(((ML.Usuario)result.Object).UserName);
                Console.WriteLine(((ML.Usuario)result.Object).Nombre);
                Console.WriteLine(((ML.Usuario)result.Object).ApellidoPaterno);
                Console.WriteLine(((ML.Usuario)result.Object).ApellidoMaterno);
                Console.WriteLine(((ML.Usuario)result.Object).Email);
                Console.WriteLine(((ML.Usuario)result.Object).Password);
                Console.WriteLine(((ML.Usuario)result.Object).Sexo);
                Console.WriteLine(((ML.Usuario)result.Object).Telefono);
                Console.WriteLine(((ML.Usuario)result.Object).Celular);
                Console.WriteLine(((ML.Usuario)result.Object).FechaNacimiento);
                Console.WriteLine(((ML.Usuario)result.Object).Curp);
                Console.WriteLine(((ML.Usuario)result.Object).Rol.IdRol);
            }
        }

        public static void UsuarioUpdate()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol(); // INTANCIA AL MODELO DE ROL solo una vez. // Add Update

            Console.WriteLine("Ingresa el id del usuario que deseas actualizar");
            usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingresa el nombre username del usuario");
            usuario.UserName = Console.ReadLine();

            Console.WriteLine("Ingresa tu nombre");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa tu apellido parterno");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu apellido marterno");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu correo");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Ingresa tu contraseña");
            usuario.Password = Console.ReadLine();

            Console.WriteLine("Ingresa tu sexo H = Masculino, F = Femenino ");
            usuario.Sexo = Console.ReadLine();

            Console.WriteLine("Ingresa tu numero de telefono");
            usuario.Telefono = Console.ReadLine();

            Console.WriteLine("Ingresa tu numero de celular");
            usuario.Celular = Console.ReadLine();

            Console.WriteLine("Ingresa tu fecha de nacimiento");
            usuario.FechaNacimiento = Console.ReadLine();

            Console.WriteLine("Ingresa tu curp");
            usuario.Curp = Console.ReadLine();

            Console.WriteLine("Ingresa tu numero de rol de usuario");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Result result = BL.Usuario.UsuarioUpdate(usuario);

            if (result.Correct)
            {
                Console.WriteLine("El usuario se actualizo de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al actualizar los datos del usuario {result.ErrorMessage}");
            }
        }

        public static void UsuarioDelete()
        {

            Console.WriteLine("Ingresa el id del usuario que deseas eliminar");
            int IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Result result = BL.Usuario.UsuarioDelete(IdUsuario);

            if (result.Correct)
            {
                Console.WriteLine("El usuario se elimino de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al elimnar los datos del usuario {result.ErrorMessage}");
            }

        }

        public static void UsuarioGetAll()
        {
            ML.Result result = BL.Usuario.UsuarioGetAll();
            if (result.Correct)
            {
                foreach (ML.Usuario usuario in result.Objects)
                {
                    Console.WriteLine("\n");
                    Console.WriteLine("\n Id:" + usuario.IdUsuario);
                    Console.WriteLine("\n Nombre de Usuario:" + usuario.UserName);
                    Console.WriteLine("\n Nombre:" + usuario.Nombre);
                    Console.WriteLine("\n Apellido Paterno" + usuario.ApellidoPaterno);
                    Console.WriteLine("\n Apellido Materno" + usuario.ApellidoPaterno);
                    Console.WriteLine("\n Email:" + usuario.Email);
                    Console.WriteLine("\n Password:" + usuario.Password);
                    Console.WriteLine("\n Sexo:" + usuario.Sexo);
                    Console.WriteLine("\n Telefono:" + usuario.Telefono);
                    Console.WriteLine("\n Celular:" + usuario.Celular);
                    Console.WriteLine("\n Fecha de Nacimiento:" + usuario.FechaNacimiento);
                    Console.WriteLine("\n Curp::" + usuario.Curp);
                    Console.WriteLine("\n Rol:" + usuario.Rol.IdRol);


                }
            }
        }

        //metodos con EF Y STORED PROCEDURE
        public static void UsuarioGetAllEF()
        {
            ML.Result result = BL.Usuario.UsuarioGetAllEF();
            if (result.Correct)
            {
                foreach (ML.Usuario usuario in result.Objects)
                {
                    Console.WriteLine("\n");
                    Console.WriteLine("\n Id:" + usuario.IdUsuario);
                    Console.WriteLine("\n Nombre de Usuario:" + usuario.UserName);
                    Console.WriteLine("\n Nombre:" + usuario.Nombre);
                    Console.WriteLine("\n Apellido Paterno" + usuario.ApellidoPaterno);
                    Console.WriteLine("\n Apellido Materno" + usuario.ApellidoPaterno);
                    Console.WriteLine("\n Email:" + usuario.Email);
                    Console.WriteLine("\n Password:" + usuario.Password);
                    Console.WriteLine("\n Sexo:" + usuario.Sexo);
                    Console.WriteLine("\n Telefono:" + usuario.Telefono);
                    Console.WriteLine("\n Celular:" + usuario.Celular);
                    Console.WriteLine("\n Fecha de Nacimiento:" + usuario.FechaNacimiento);
                    Console.WriteLine("\n Curp::" + usuario.Curp);
                    Console.WriteLine("\n Rol:" + usuario.Rol.IdRol);


                }
            }

        }

        public static void UsuarioAddEF()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol(); // INTANCIA AL MODELO DE ROL solo una vez. // Add Update

            Console.WriteLine("Ingresa el nombre username del usuario");
            usuario.UserName = Console.ReadLine();

            Console.WriteLine("Ingresa tu nombre");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa tu apellido parterno");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu apellido marterno");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu correo");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Ingresa tu contraseña");
            usuario.Password = Console.ReadLine();

            Console.WriteLine("Ingresa tu sexo H = Masculino, F = Femenino ");
            usuario.Sexo = Console.ReadLine();

            Console.WriteLine("Ingresa tu numero de telefono");
            usuario.Telefono = Console.ReadLine();

            Console.WriteLine("Ingresa tu numero de celular");
            usuario.Celular = Console.ReadLine();

            Console.WriteLine("Ingresa tu fecha de nacimiento");
            usuario.FechaNacimiento = Console.ReadLine();

            Console.WriteLine("Ingresa tu curp");
            usuario.Curp = Console.ReadLine();

            Console.WriteLine("Ingresa tu numero de rol de usuario");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Result result = BL.Usuario.UsuarioAddEF(usuario);

            if (result.Correct)
            {
                Console.WriteLine("El usuario se registro de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al ingresar los datos del usuario {result.ErrorMessage}");
            }

        }

        public static void UsuarioGetByIdEF()
        {
            Console.WriteLine("Que usuario quieres buscar");
            int IdUsuario = Convert.ToInt16(Console.ReadLine());
            ML.Result result = BL.Usuario.UsuarioGetByIdEF(IdUsuario);


            if (result.Correct)
            {
                Console.WriteLine(((ML.Usuario)result.Object).UserName);
                Console.WriteLine(((ML.Usuario)result.Object).Nombre);
                Console.WriteLine(((ML.Usuario)result.Object).ApellidoPaterno);
                Console.WriteLine(((ML.Usuario)result.Object).ApellidoMaterno);
                Console.WriteLine(((ML.Usuario)result.Object).Email);
                Console.WriteLine(((ML.Usuario)result.Object).Password);
                Console.WriteLine(((ML.Usuario)result.Object).Sexo);
                Console.WriteLine(((ML.Usuario)result.Object).Telefono);
                Console.WriteLine(((ML.Usuario)result.Object).Celular);
                Console.WriteLine(((ML.Usuario)result.Object).FechaNacimiento);
                Console.WriteLine(((ML.Usuario)result.Object).Curp);
                Console.WriteLine(((ML.Usuario)result.Object).Rol.IdRol);
            }



        }

        public static void UsuarioUpdateEF()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

            Console.WriteLine("Ingresa el Id del Usuairo que deseas actualizar");
            usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingresa el UserName del usuario");
            usuario.UserName = Console.ReadLine();

            Console.WriteLine("Ingresa el Nombre del usuario");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa el Apellido Paterno del usuario");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Ingresa el Apellido Materno del usuario");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.WriteLine("Ingresa el Email del usuario");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Ingresa el password del usuario");
            usuario.Password = Console.ReadLine();

            Console.WriteLine("Ingresa el Sexo del usuario H = Hombre, M = Mujer");
            usuario.Sexo = Console.ReadLine();

            Console.WriteLine("Ingresa el Telefono del usuario");
            usuario.Telefono = Console.ReadLine();

            Console.WriteLine("Ingresa el Celular del usuario");
            usuario.Celular = Console.ReadLine();

            Console.WriteLine("Ingresa la Fecha de nacimiento del usuario");
            usuario.FechaNacimiento = Console.ReadLine();

            Console.WriteLine("Ingresa la curp del usuario");
            usuario.Curp = Console.ReadLine();

            Console.WriteLine("Ingresa el numero de rol del usuario");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Result result = BL.Usuario.UsuarioUpdateEF(usuario);

            if (result.Correct)
            {
                Console.WriteLine("El usuario se registro de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al ingresar los datos del usuario {result.ErrorMessage}");
            }



        }

        public static void UsuarioDeleteEF()
        {
            ML.Usuario usuario = new ML.Usuario();
            Console.WriteLine("Ingresa el Id del usuario que deseas borrar");
            usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Result result = BL.Usuario.UsuarioDeleteEF(usuario);

            if (result.Correct)
            {
                Console.WriteLine("El usuario se elimino de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al ingresar los datos del usuario {result.ErrorMessage}");
            }
        }

        //metodos con EF Y LINQ
        public static void UsuarioGetAllLINQ()
        {
            //ML.Result result = BL.Usuario.GetAllLINQ();
            ServiceUsuario.UsuarioClient usuarioSL = new ServiceUsuario.UsuarioClient();
            var result = usuarioSL.GetAll();

            if (result.Correct)
            {
                foreach (ML.Usuario usuario in result.Objects)
                {
                    Console.WriteLine("\n");
                    Console.WriteLine("\n Id:" + usuario.IdUsuario);
                    Console.WriteLine("\n Nombre de Usuario:" + usuario.UserName);
                    Console.WriteLine("\n Nombre:" + usuario.Nombre);
                    Console.WriteLine("\n Apellido Paterno" + usuario.ApellidoPaterno);
                    Console.WriteLine("\n Apellido Materno" + usuario.ApellidoPaterno);
                    Console.WriteLine("\n Email:" + usuario.Email);
                    Console.WriteLine("\n Password:" + usuario.Password);
                    Console.WriteLine("\n Sexo:" + usuario.Sexo);
                    Console.WriteLine("\n Telefono:" + usuario.Telefono);
                    Console.WriteLine("\n Celular:" + usuario.Celular);
                    Console.WriteLine("\n Fecha de Nacimiento:" + usuario.FechaNacimiento);
                    Console.WriteLine("\n Curp::" + usuario.Curp);
                    Console.WriteLine("\n Rol:" + usuario.Rol.IdRol);

                }

            }
        }

        public static void UsuarioAddLINQ()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

            Console.WriteLine("Ingresa tu username");
            usuario.UserName = Console.ReadLine();

            Console.WriteLine("Ingresa tu nombre(s)");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa tu Apellido Paterno");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu Apellido Materno");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu Email");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Ingresa tu contraseña");
            usuario.Password = Console.ReadLine();

            Console.WriteLine("Ingresa tu Genero H = Hombre, M = Mujer ");
            usuario.Sexo = Console.ReadLine();

            Console.WriteLine("Ingresa tu número de Telefono");
            usuario.Telefono = Console.ReadLine();

            Console.WriteLine("Ingresa tu númeor de Celular");
            usuario.Celular = Console.ReadLine();

            Console.WriteLine("Ingresa tu Fecha de Nacimiento");
            usuario.FechaNacimiento = Console.ReadLine();

            Console.WriteLine("Ingresa tu Curp");
            usuario.Curp = Console.ReadLine();
            Console.WriteLine("Ingresa tu numero de rol de usuario");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            //ML.Result result = BL.Usuario.UsuarioAddLINQ(usuario);

            ServiceUsuario.UsuarioClient usuarioSL = new ServiceUsuario.UsuarioClient();
            var result = usuarioSL.Add(usuario);
            if (result.Correct)
            {
                Console.WriteLine("El usuario se agrego de manera correcta");
            }
            else
            {
                Console.WriteLine($"No se pudo agregar al usuario {result.ErrorMessage}");
            }
        }

        public static void UsuarioGetByIdEFLINQ()
        {
            Console.WriteLine("Que usuario quieres buscar");
            int IdUsuario = Convert.ToInt16(Console.ReadLine());
            //ML.Result result = BL.Usuario.UsuarioGetByIdEFLINQ(IdUsuario);
            ServiceUsuario.UsuarioClient usuarioSL = new ServiceUsuario.UsuarioClient();
            var result = usuarioSL.GetById(IdUsuario);
            if (result.Correct)
            {
                Console.WriteLine(((ML.Usuario)result.Object).UserName);
                Console.WriteLine(((ML.Usuario)result.Object).Nombre);
                Console.WriteLine(((ML.Usuario)result.Object).ApellidoPaterno);
                Console.WriteLine(((ML.Usuario)result.Object).ApellidoMaterno);
                Console.WriteLine(((ML.Usuario)result.Object).Email);
                Console.WriteLine(((ML.Usuario)result.Object).Password);
                Console.WriteLine(((ML.Usuario)result.Object).Sexo);
                Console.WriteLine(((ML.Usuario)result.Object).Telefono);
                Console.WriteLine(((ML.Usuario)result.Object).Celular);
                Console.WriteLine(((ML.Usuario)result.Object).FechaNacimiento);
                Console.WriteLine(((ML.Usuario)result.Object).Curp);
                Console.WriteLine(((ML.Usuario)result.Object).Rol.IdRol);

            }

        }

        public static void UsuarioUpdateEFLINQ()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

            Console.WriteLine("Ingresa el Id del usuario que quieres modificar");
            usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingresa el username del usuario");
            usuario.UserName = Console.ReadLine();

            Console.WriteLine("Ingresa el nombre(s) del usuario");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa el apellido paterno");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Ingresa el apellido materno");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.WriteLine("Ingresa el Correo");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Ingresa una contraseña");
            usuario.Password = Console.ReadLine();

            Console.WriteLine("Ingresa tu sexo H = Hombre, M = Mujer");
            usuario.Sexo = Console.ReadLine();

            Console.WriteLine("Ingresa un número de telefono");
            usuario.Telefono = Console.ReadLine();

            Console.WriteLine("Ingresa un número de celular");
            usuario.Celular = Console.ReadLine();

            Console.WriteLine("Ingresa la fecha de nacimiento del usuario");
            usuario.FechaNacimiento = Console.ReadLine();

            Console.WriteLine("Ingresa la curp del usuario");
            usuario.Curp = Console.ReadLine();

            Console.WriteLine("Ingresa el número de rol del usuario");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            //DE LA MANERA CON MI CAPA DE NEGOCIOS
            //ML.Result result = BL.Usuario.UsuarioUpdateEFLINQ(usuario);

            //CONSUMIR MI API DE MI SERVICIO 
            ServiceUsuario.UsuarioClient usuarioSL = new ServiceUsuario.UsuarioClient();
            var result = usuarioSL.Update(usuario);
            if (result.Correct)
            {
                Console.WriteLine("el usuario se actualizo de manera éxitosa");
            }
            else
            {
                Console.WriteLine($"Hubo un error al ingresar los datos del usuario {result.ErrorMessage}");
            }


        }

        public static void UsuarioDeleteEFLINQ()
        {
            Console.WriteLine("Ingresa el Id del usuario que deseas eliminar");
            int IdUsuario = Convert.ToInt32(Console.ReadLine());

            //ML.Result result = BL.Usuario.UsuarioDeleteEFLINQ(IdUsuario);
            ServiceUsuario.UsuarioClient usuarioSL = new ServiceUsuario.UsuarioClient();
            var result = usuarioSL.Delete(IdUsuario);

            if (result.Correct)
            {
                Console.WriteLine("el usuario se elimino de manera correcta");
            }
            else
            {
                Console.WriteLine($"Hubo un error al eliminar el usuario{result.ErrorMessage}");
            }


        }
        


    }
}

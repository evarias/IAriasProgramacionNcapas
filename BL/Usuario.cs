using DL_EF;
using ML;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;


namespace BL
{
    public class Usuario
    {
       
        //METODOS CON SQLCLIENT 
        public static ML.Result Add(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();
            //Using Libera recursos 
            //Importa namespacess 

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.Get()))
                {

                    string query = "INSERT INTO  Usuario (Nombre, ApellidoP, ApellidoM, Telefono, Delegacion) VALUES (@Nombre, @ApellidoM, @ApellidoP, @Telefono, @Delegacion)";

                    SqlCommand cmd = new SqlCommand(query, context);
                    //SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;

                    /*      cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                          cmd.Parameters.AddWithValue("@ApellidoP", usuario.ApellidoP);
                          cmd.Parameters.AddWithValue("@ApellidoM", usuario.ApellidoM);
                          cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                          cmd.Parameters.AddWithValue("@Delegacion", usuario.Delegacion);*/

                    context.Open();

                    int RowsAffected = cmd.ExecuteNonQuery();

                    if (RowsAffected > 0)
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
            }

            return result;
        }

        public static ML.Result Update(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();
            //Using Libera recursos 
            //Importa namespacess 

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.Get()))
                {

                    string query = "UPDATE Usuario SET Nombre=@Nombre, ApellidoP=@ApellidoP, ApellidoM=@ApellidoM, Telefono=@Telefono, Delegacion=@Delegacion  WHERE IdUsuario=@IdUsuario";

                    SqlCommand cmd = new SqlCommand(query, context);
                    //SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;

                    /*  cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
                      cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                      cmd.Parameters.AddWithValue("@ApellidoP", usuario.ApellidoP);
                      cmd.Parameters.AddWithValue("@ApellidoM", usuario.ApellidoM);
                      cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                      cmd.Parameters.AddWithValue("@Delegacion", usuario.Delegacion);*/

                    context.Open();

                    int RowsAffected = cmd.ExecuteNonQuery();

                    if (RowsAffected > 0)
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
            }

            return result;
        }

        public static ML.Result Delete(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();
            //Using Libera recursos 
            //Importa namespacess 

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.Get()))
                {

                    string query = "DELETE FROM Usuario WHERE IdUsuario=@IdUsuario";

                    SqlCommand cmd = new SqlCommand(query, context);
                    //SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;



                    context.Open();

                    int RowsAffected = cmd.ExecuteNonQuery();

                    if (RowsAffected > 0)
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
            }

            return result;
        }

        //metodos con store procedures Y SQL CLIENT 
        public static ML.Result AddSP(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.Get()))
                {
                    string query = "UsuarioAdd";

                    SqlCommand cmd = new SqlCommand(query, context);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserName", usuario.UserName);
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@ApellidoPaterno", usuario.ApellidoPaterno);
                    cmd.Parameters.AddWithValue("@ApellidoMaterno", usuario.ApellidoMaterno);
                    cmd.Parameters.AddWithValue("@Email", usuario.Email);
                    cmd.Parameters.AddWithValue("@Password", usuario.Password);
                    cmd.Parameters.AddWithValue("@Sexo", usuario.Sexo);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmd.Parameters.AddWithValue("@Celular", usuario.Celular);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@Curp", usuario.Curp);
                    cmd.Parameters.AddWithValue("@IdRol", usuario.Rol.IdRol);

                    context.Open();

                    int RowsAffected = cmd.ExecuteNonQuery();

                    if (RowsAffected > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                    }

                }


            }
            catch (Exception Ex)
            {
                result.Correct = false;
                result.ErrorMessage = Ex.Message;
            }

            return result;
        }

        public static ML.Result UsuarioGetById(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.Get()))
                {
                    string query = "UsuarioGetBYId";

                    SqlCommand cmd = new SqlCommand(query, context);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("IdUsuario", IdUsuario);

                    DataTable tableUsuario = new DataTable();

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                    context.Open();
                    adapter.Fill(tableUsuario);

                    if (tableUsuario.Rows.Count > 0)
                    {

                        ML.Usuario usuario = new ML.Usuario();
                        usuario.Rol = new ML.Rol();
                        DataRow row = tableUsuario.Rows[0]; //obten el primer registro de la tabla

                        usuario.IdUsuario = Convert.ToInt32(row[0]);
                        usuario.UserName = Convert.ToString(row[1]);
                        usuario.Nombre = row[2].ToString();
                        usuario.ApellidoPaterno = row[3].ToString();
                        usuario.ApellidoMaterno = row[4].ToString();
                        usuario.Email = row[5].ToString();
                        usuario.Password = row[6].ToString();
                        usuario.Sexo = row[7].ToString();
                        usuario.Telefono = row[8].ToString();
                        usuario.Celular = row[9].ToString();
                        usuario.FechaNacimiento = row[10].ToString();
                        usuario.Curp = row[11].ToString();

                        result.Correct = true;
                        result.Object = usuario;

                    }
                    else
                    {

                        result.Correct = false;
                    }
                }


            }
            catch (Exception Ex)
            {
                result.Correct = false;
                result.ErrorMessage = Ex.Message;
            }
            return result;
        }

        public static ML.Result UsuarioUpdate(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.Get()))
                {
                    string query = "UsuarioUpdate";
                    SqlCommand cmd = new SqlCommand(query, context);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
                    cmd.Parameters.AddWithValue("@UserName", usuario.UserName);
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@ApellidoPaterno", usuario.ApellidoPaterno);
                    cmd.Parameters.AddWithValue("@ApellidoMaterno", usuario.ApellidoMaterno);
                    cmd.Parameters.AddWithValue("@Email", usuario.Email);
                    cmd.Parameters.AddWithValue("@Password", usuario.Password);
                    cmd.Parameters.AddWithValue("@Sexo", usuario.Sexo);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmd.Parameters.AddWithValue("@Celular", usuario.Celular);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@Curp", usuario.Curp);
                    cmd.Parameters.AddWithValue("@IdRol", usuario.Rol.IdRol);

                    context.Open();

                    int RowsAffected = cmd.ExecuteNonQuery();

                    if (RowsAffected > 0)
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
                result.Ex = ex;
                result.ErrorMessage = ex.Message;

            }


            return result;
        }

        public static ML.Result UsuarioDelete(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.Get()))
                {
                    string query = "UsuarioDelete ";

                    SqlCommand cmd = new SqlCommand(query, context);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    context.Open();

                    int RowsAffected = cmd.ExecuteNonQuery();

                    if (RowsAffected > 0)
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
                result.Ex = ex;
                result.ErrorMessage = ex.Message;

            }
            return result;
        }

        public static ML.Result UsuarioGetAll()
        {
            ML.Result result = new ML.Result();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.Get()))
                {
                    string query = "UsuarioGetAll";

                    SqlCommand cmd = new SqlCommand(query, context);

                    cmd.CommandType = CommandType.StoredProcedure;



                    DataTable tableUsuario = new DataTable();

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                    context.Open();
                    adapter.Fill(tableUsuario);

                    if (tableUsuario.Rows.Count > 0)
                    {
                        result.Objects = new List<object>();
                        foreach (DataRow row in tableUsuario.Rows)
                        {
                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();

                            usuario.IdUsuario = Convert.ToInt32(row[0]);
                            usuario.UserName = row[1].ToString();
                            usuario.Nombre = row[2].ToString();
                            usuario.ApellidoPaterno = row[3].ToString();
                            usuario.ApellidoMaterno = row[4].ToString();
                            usuario.Email = row[5].ToString();
                            usuario.Password = row[6].ToString();
                            usuario.Sexo = row[7].ToString();
                            usuario.Telefono = row[8].ToString();
                            usuario.Celular = row[9].ToString();
                            usuario.FechaNacimiento = row[10].ToString();
                            usuario.Curp = row[11].ToString();
                            usuario.Rol.IdRol = Convert.ToInt32(row[12]);

                            result.Objects.Add(usuario);
                        }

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
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        //metodos con EF Y STORED PROCEDURE
        public static ML.Result UsuarioGetAllEF()
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    var query = context.UsuarioGetAll().ToList();

                    if (query.Count > 0)
                    {
                        result.Objects = new List<object>();
                        foreach (var obj in query)
                        {
                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();
                        //    usuario.ImagenUsuario = new ML.ImagenUsuario();

                            usuario.IdUsuario = obj.IdUsuario;
                            usuario.UserName = obj.UserName;
                            usuario.Nombre = obj.UsuarioNombre;
                            usuario.ApellidoPaterno = obj.ApellidoPaterno;
                            usuario.ApellidoMaterno = obj.ApellidoMaterno;
                            usuario.Email = obj.Email;
                            usuario.Password = obj.Password;
                            usuario.Sexo = obj.Sexo;
                            usuario.Telefono = obj.Telefono;
                            usuario.Celular = obj.Celular;
                            usuario.FechaNacimiento = Convert.ToString(obj.FechaNacimiento);
                            usuario.Curp = obj.Curp;
                            usuario.Rol.IdRol = Convert.ToInt32(obj.IdRol);
                            usuario.Rol.Nombre = obj.RolNombre;
                           // usuario.ImagenUsuario.Imagen = obj.;

                            result.Objects.Add(usuario);
                        }
                        result.Correct = true;
                    }
                }

            } catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public static ML.Result UsuarioAddEF(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {

                    var filasAfectadsas = context.UsuarioAdd(usuario.UserName, usuario.Nombre, usuario.ApellidoPaterno, usuario.ApellidoMaterno, usuario.Email, usuario.Password, usuario.Sexo, usuario.Telefono, usuario.Celular, Convert.ToDateTime(usuario.FechaNacimiento), usuario.Curp, Convert.ToInt32(usuario.Rol.IdRol));


                    if (filasAfectadsas > 0)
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
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;

        }

        public static ML.Result UsuarioGetByIdEF(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    var query = context.UsuarioGetBYId(IdUsuario).FirstOrDefault();

                    if (query != null)
                    {
                        ML.Usuario usuario = new ML.Usuario();
                        usuario.Rol = new ML.Rol();

                        usuario.IdUsuario = query.IdUsuario;
                        usuario.UserName = query.UserName;
                        usuario.Nombre = query.Nombre;
                        usuario.ApellidoPaterno = query.ApellidoPaterno;
                        usuario.ApellidoMaterno = query.ApellidoMaterno;
                        usuario.Email = query.Email;
                        usuario.Password = query.Email;
                        usuario.Sexo = query.Sexo;
                        usuario.Telefono = query.Telefono;
                        usuario.Celular = query.Celular;
                        usuario.FechaNacimiento = Convert.ToString(query.FechaNacimiento);
                        usuario.Curp = query.CURP;
                        usuario.Rol.IdRol = Convert.ToInt32(query.IdRol);

                        result.Correct = true;
                        result.Object = usuario;

                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrió un error al obtener los registros en la tabla Usuario ";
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

        public static ML.Result UsuarioUpdateEF(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    var query = context.UsuarioUpdate(usuario.IdUsuario, usuario.UserName, usuario.Nombre, usuario.ApellidoPaterno, usuario.ApellidoMaterno, usuario.Email, usuario.Password, usuario.Sexo, usuario.Telefono, usuario.Celular, Convert.ToDateTime(usuario.FechaNacimiento), usuario.Curp, Convert.ToInt32(usuario.Rol.IdRol));

                    if (query >= 1)
                    {

                        result.Correct = true;

                    }

                    else

                    {

                        result.Correct = false;

                        result.ErrorMessage = "No se actualizó el usuario";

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

        public static ML.Result UsuarioDeleteEF(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities contex = new DL_EF.IAriasProgramacionNcapasEntities())
                {

                    var query = contex.UsuarioDelete(usuario.IdUsuario);
                    if (query >= 1)

                    {

                        result.Correct = true;

                    }

                    else

                    {

                        result.Correct = false;

                        result.ErrorMessage = "No se eliminó el registro";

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

        //metodos con EF Y LINQ
        public static ML.Result GetAllLINQ()
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    // var query = (from Usuario in context.Usuarios select Usuario).ToList(); //de mi tabla usuario que esta en context muestro el contenido de mi tabla 

                    var query = (from Usuario in context.Usuarios 
                                 join Rol in context.Rols on Usuario.IdRol equals Rol.IdRol
                                 //join ImagenUsuario in context.ImagenUsuarios on Usuario.IdUsuario equals ImagenUsuario.IdUsuario
                                 select Usuario).ToList();

                    result.Objects = new List<object>();

                    if (query != null && query.ToList().Count > 0)
                    {
                        foreach (var obt in query)
                        {
                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();
                         

                            usuario.IdUsuario = obt.IdUsuario;
                            usuario.UserName = obt.UserName;
                            usuario.Nombre = obt.Nombre;
                            usuario.ApellidoPaterno = obt.ApellidoPaterno;
                            usuario.ApellidoMaterno = obt.ApellidoMaterno;
                            usuario.Email = obt.Email;
                            usuario.Password = obt.Password;
                            usuario.Sexo = obt.Sexo;
                            usuario.Telefono = obt.Telefono;
                            usuario.Celular = obt.Celular;
                            usuario.FechaNacimiento = obt.FechaNacimiento.Value.ToString("yyyy-MM-dd");
                            usuario.Curp = obt.CURP;
                           

                            usuario.Rol.IdRol = obt.Rol.IdRol;
                            usuario.Rol.Nombre = obt.Rol.Nombre;

                         


                            result.Objects.Add(usuario);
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

        public static ML.Result UsuarioAddLINQ(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {
                    DL_EF.Usuario Usuarioadd = new DL_EF.Usuario();
                    //voy a instanciar mi tabla usuario dentro de mi base
                    Usuarioadd.UserName = usuario.UserName;
                    Usuarioadd.Nombre = usuario.Nombre;
                    Usuarioadd.ApellidoPaterno = usuario.ApellidoPaterno;
                    Usuarioadd.ApellidoMaterno = usuario.ApellidoMaterno;
                    Usuarioadd.Email = usuario.Email;
                    Usuarioadd.Password = usuario.Password;
                    Usuarioadd.Sexo = usuario.Sexo;
                    Usuarioadd.Telefono = usuario.Telefono;
                    Usuarioadd.Celular = usuario.Celular;
                    Usuarioadd.FechaNacimiento = Convert.ToDateTime(usuario.FechaNacimiento);
                    Usuarioadd.CURP = usuario.Curp;
                    
                    Usuarioadd.IdRol = usuario.Rol.IdRol;
                

                    context.Usuarios.Add(Usuarioadd);

                    int filasaffectadas = context.SaveChanges();

                    // Recuperar el ID       10

                    if (filasaffectadas > 0)
                    {
                        //cja vacia      int, string, 
                        
                        result.Correct = true;
                        result.Object = Usuarioadd.IdUsuario; //boxing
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
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
            //TE AMO 
        }

        public static ML.Result UsuarioGetByIdEFLINQ(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {

                    var query = (from usuario in context.Usuarios
                                 join rolDB in context.Rols on usuario.IdRol equals rolDB.IdRol                             
                                 where usuario.IdUsuario == IdUsuario                                 
                                 select new
                                 {
                                     usuario,
                                     rolDB                                  
                                 }).SingleOrDefault();



                    if (query != null)
                    {
                        ML.Usuario usuario = new ML.Usuario();

                        usuario.IdUsuario = query.usuario.IdUsuario;
                        usuario.UserName = query.usuario.UserName;
                        usuario.Nombre = query.usuario.Nombre;
                        usuario.ApellidoPaterno = query.usuario.ApellidoPaterno;
                        usuario.ApellidoMaterno = query.usuario.ApellidoMaterno;
                        usuario.Email = query.usuario.Email;
                        usuario.Password = query.usuario.Password;
                        usuario.Sexo = query.usuario.Sexo;
                        usuario.Telefono = query.usuario.Telefono;
                        usuario.Celular = query.usuario.Celular;
                        usuario.FechaNacimiento = Convert.ToString(query.usuario.FechaNacimiento);
                        usuario.Curp = query.usuario.CURP;

                        usuario.Rol = new ML.Rol();
                        usuario.Rol.IdRol = query.usuario.Rol.IdRol;

                        result.Object = usuario;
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

        public static ML.Result UsuarioUpdateEFLINQ(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.IAriasProgramacionNcapasEntities context = new IAriasProgramacionNcapasEntities())
                {
                    var query = (from UsuarioDB in context.Usuarios where UsuarioDB.IdUsuario == usuario.IdUsuario select UsuarioDB).SingleOrDefault();

                    if (query != null)
                    {
                       // query.IdUsuario = usuario.IdUsuario;
                        query.UserName = usuario.UserName;
                        query.Nombre = usuario.Nombre;
                        query.ApellidoPaterno = usuario.ApellidoPaterno;
                        query.ApellidoMaterno = usuario.ApellidoMaterno;
                        query.Email = usuario.Email;
                        query.Password = usuario.Password;
                        query.Sexo = usuario.Sexo;
                        query.Telefono = usuario.Telefono;
                        query.Celular = usuario.Celular;
                        query.FechaNacimiento = Convert.ToDateTime(usuario.FechaNacimiento);
                        query.CURP = usuario.Curp;
                        query.IdRol = usuario.Rol.IdRol;

                        int filasaffectadas = context.SaveChanges();

                        if (filasaffectadas > 0)
                        {
                            result.Correct = true;

                        }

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
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;

        }

        public static ML.Result UsuarioDeleteEFLINQ(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using(DL_EF.IAriasProgramacionNcapasEntities context = new DL_EF.IAriasProgramacionNcapasEntities())
                {

                    var query = (from usuariodb in context.Usuarios where usuariodb.IdUsuario == IdUsuario select usuariodb).SingleOrDefault();

                    context.Usuarios.Remove(query);
                    context.SaveChanges();

                }


                result.Correct = true;
            }
            catch(Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
    }

        public static ML.Result AddRest(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (var cliente = new HttpClient())
                {
                    
                    cliente.BaseAddress = new Uri("http://localhost:65328/api/Usuario/");
                    var postTask = cliente.PostAsJsonAsync<ML.Usuario>("Add", usuario);
                    postTask.Wait();

                    var resultServicio = postTask.Result;

                    if (resultServicio.IsSuccessStatusCode)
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
            }

            return result;
        }


    }



}

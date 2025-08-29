using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
//confiuro system.configuration 
namespace DL
{
    public class Connection
    {
        public static string Get()
        {
            //manera de conectar la base 
            return ConfigurationManager.ConnectionStrings["IAriasProgramacionNcapas"].ToString();
        }
    }
}

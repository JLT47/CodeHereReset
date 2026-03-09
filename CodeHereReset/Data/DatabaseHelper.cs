using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Configuration;

namespace CodeHereReset.Data
{
    public static class DatabaseHelper
    {
        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager
                       .ConnectionStrings["DefaultConnection"]
                       .ConnectionString;
            }
        }
    }
}

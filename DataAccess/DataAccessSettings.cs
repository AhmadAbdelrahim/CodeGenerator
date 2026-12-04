using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class clsDataAccessSettings
    {
        public static string ConnectionString { get; private set; }

        public static void SetConnectionString(string Database)
        {
            ConnectionString = $"Server=.;Database={Database};Integrated Security=True;";
        }
    }
}

using DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsShow
    {
        public static void SetConnectionString(string Database)
        {
            clsDataAccessSettings.SetConnectionString(Database);
        }

        public static DataTable GetDatabasessDetails()
        {
            return clsShowData.GetDatabasessDetails();
        }
        public static DataTable GetTablesDetails()
        {
            return clsShowData.GetTablesDetails();
        }
        public static DataTable GetTablesDetailsByName(string Name)
        {
            return clsShowData.GetTablesDetailsByName(Name);
        }
        public static DataTable GetColumnsDetails(string TableName)
        {
            return clsShowData.GetColumnsDetails(TableName);
        }
        public static bool IsDataBaseExist(string Name)
        {
            return clsShowData.IsDataBaseExist(Name);
        }
    }
}

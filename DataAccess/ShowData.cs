using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class clsShowData
    {
        //
        public static DataTable GetDatabasessDetails()
        {

            SqlConnection Connection = new SqlConnection($"Server=.;Database=master;User Id=sa;Password=sa123456;");

            string query = @"SELECT name as Name , crdate FROM sys.sysdatabases where dbid > 4;";


            SqlCommand Command = new SqlCommand(query, Connection);

            DataTable dataTable = new DataTable();
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows)
                {
                    dataTable.Load(Reader);
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }


            return dataTable;
        }
        public static DataTable GetTablesDetails()
        {

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select TABLE_NAME, TABLE_TYPE  From INFORMATION_SCHEMA.TABLES;";

            SqlCommand Command = new SqlCommand(query, Connection);

            DataTable dataTable = new DataTable();
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows)
                {
                    dataTable.Load(Reader);
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }


            return dataTable;
        }
        public static DataTable GetTablesDetailsByName(string TableName)
        {

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select TABLE_NAME, TABLE_TYPE  From INFORMATION_SCHEMA.TABLES where TABLE_NAME like @TABLE_NAME + '%';";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@TABLE_NAME", TableName);

            DataTable dataTable = new DataTable();
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows)
                {
                    dataTable.Load(Reader);
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }


            return dataTable;
        }
        public static DataTable GetColumnsDetails(string TableName) 
        {

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select COLUMN_NAME,DATA_TYPE, IS_NULLABLE   
                                From INFORMATION_SCHEMA.Columns where TABLE_NAME = @TABLE_NAME;";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@TABLE_NAME", TableName);

            DataTable dataTable = new DataTable();
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows)
                {
                    dataTable.Load(Reader);
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }


            return dataTable;
        }
        static public bool IsDataBaseExist(string Name)
        {
            SqlConnection Connection = new SqlConnection("Server=.;Database=master;User Id=sa;Password=sa123456;");

            string query = @"Select IsFound = 1 from sys.sysdatabases where name = @Name;";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@Name", Name);

            bool IsFound = false;
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null)
                {
                    IsFound = true;
                }

            }
            catch (Exception ex)
            {
                //
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }
    }
    
}



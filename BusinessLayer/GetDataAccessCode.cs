using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace BusinessLayer
{
    public partial class clsGetCode
    {
       
        private static string ConnectionLine = "SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);";
        private static string CommandLine = "SqlCommand Command = new SqlCommand(query, Connection);";

        private static string ConvertToSingle(string Name)
        {
            if (Name.EndsWith("ses"))
                return Name.Substring(0, Name.Length - 2);
            else if (Name.EndsWith("sses"))
                return Name.Substring(0, Name.Length - 2);
            else if (Name.EndsWith("ches"))
                return Name.Substring(0, Name.Length - 2);
            else if (Name.EndsWith("shes"))
                return Name.Substring(0, Name.Length - 2);
            else if (Name.EndsWith("xes"))
                return Name.Substring(0, Name.Length - 2);
            else if (Name.EndsWith("zes"))
                return Name.Substring(0, Name.Length - 2);
            else if (Name.EndsWith("oes"))
                return Name.Substring(0, Name.Length - 2);
            else if (Name.EndsWith("ies"))
                return Name.Substring(0, Name.Length - 3) + "y";

            else if (Name.EndsWith("os"))
                return Name.Substring(0, Name.Length - 1);
            else if (Name.EndsWith("as"))
                return Name.Substring(0, Name.Length - 1);
            else if (Name.EndsWith("us"))
                return Name.Substring(0, Name.Length - 1);
            else if (Name.EndsWith("is"))
                return Name.Substring(0, Name.Length - 1);
            else if (Name.EndsWith("es"))
                return Name.Substring(0, Name.Length - 1);


            else if (Name.EndsWith("s"))
                return Name.Substring(0, Name.Length - 1);
            else
                return "NotDefined";
        }
        private static string ParameterValueIf(string ColumnName, string ColumnType)
        {
            string st = "";
            if (ColumnType == "string")
            {
                st += $"if(string.IsNullOrWhiteSpace({ColumnName}))\n";
            }
            else if (ColumnType == "DateTime")
            {
                st += $"if({ColumnName} == default)\n";
            }
            else 
            {
                if (ColumnName.Contains("ID"))
                    st += $"if({ColumnName} == -1)\n";
                else
                    st += $"if({ColumnName} == 0)\n";
            }

            st += $"{"{"}\nCommand.Parameters.AddWithValue(\"@{ColumnName}\", DBNull.Value);{"}"}\n";
            st += $"else{"{"}\nCommand.Parameters.AddWithValue(\"@{ColumnName}\", {ColumnName});{"}"}\n";

            return st;
        }
        private static string ParametersAddWithValue(DataTable dtColumns, bool IsAddNew)
        {
            string st = "";
            bool IsFirtsIteration = true;
            foreach (DataRow Row in dtColumns.Rows)
            {
                if (IsFirtsIteration && IsAddNew)
                {
                    IsFirtsIteration = false;
                    continue;
                }
                    
                if (Row["IS_NULLABLE"].ToString() == "NO")
                {
                    st += $"Command.Parameters.AddWithValue(\"@{Row["COLUMN_NAME"]}\", {Row["COLUMN_NAME"]});\n";
                }
                else
                {
                    st += ParameterValueIf(Row["COLUMN_NAME"].ToString(), GetDataType(Row["DATA_TYPE"].ToString()) );
                }

            }
            return st;

        }
        private static string GetDataType(string ColumnDataType)
        {
            switch (ColumnDataType)
            {
                case "bigint":
                    return "long";
                case "bit":
                    return "bool";
                case "date":
                case "datetime":
                case "datetimeoffset":
                case "smalldatetime":
                case "time":
                    return "DateTime";
                case "decimal":
                case "numeric":
                case "float":
                case "real":
                case "money":
                case "smallmoney":
                    return "float";
                case "int":
                    return "int";
                case "smallint":
                    return "short";
                case "tinyint":
                    return "byte";
                default:
                    return "string";
            }
        }
        private static string FindParameters(DataTable dtColumns)
        {
            string st = "";
            foreach (DataRow Row in dtColumns.Rows)
            {
                st += "ref " + GetDataType(Row["DATA_TYPE"].ToString()) +" "+ Row["COLUMN_NAME"] + ", ";
            }
            if (st != "")
                return st.Substring(4, st.Length - 6);
            else
                return "";
        }
        private static string FindSetVariables(DataTable dtColumns)
        {
            string st = "";
            foreach (DataRow Row in dtColumns.Rows)
            {
                if (Row["IS_NULLABLE"].ToString() == "NO")
                {
                    st += $"{Row["COLUMN_NAME"]} = ({GetDataType(Row["DATA_TYPE"].ToString())})Reader[\"{Row["COLUMN_NAME"]}\"];\n";
                }
                else
                {
                    st += $"if (Reader[\"{Row["COLUMN_NAME"]}\"] != DBNull.Value)\n";
                    st += $"{Row["COLUMN_NAME"]} = ({GetDataType(Row["DATA_TYPE"].ToString())})Reader[\"{Row["COLUMN_NAME"]}\"];\n";
                }

            }
            int StartIdex = st.IndexOf('\n') + 1; ;
            return st.Substring(StartIdex, st.Length - StartIdex);
        }
        private static string InsertParameters(DataTable dtColumns)
        {
            string st = "";
            foreach (DataRow Row in dtColumns.Rows)
            {
                st += Row["COLUMN_NAME"] + ",";
            }
            int StartIndex = st.IndexOf(',') + 1;
            return st.Substring(StartIndex, (st.Length - StartIndex) - 1);
        }
        private static string UpdateParameters(DataTable dtColumns)
        {
            string st = "";
            foreach (DataRow Row in dtColumns.Rows)
            {
                st += Row["COLUMN_NAME"] + " = @" + Row["COLUMN_NAME"] + ",\n";
            }
            int StartIndex = st.IndexOf('\n') + 1;
            return st.Substring(StartIndex, (st.Length - StartIndex) - 2);
        }
        private static string GetParameters(DataTable dtColumns, bool IsAddNew)
        {
            string st = "";
            foreach (DataRow Row in dtColumns.Rows)
            {
                st += GetDataType(Row["DATA_TYPE"].ToString()) + " " + Row["COLUMN_NAME"] + ", ";
            }

            if (IsAddNew && st != "")
            {
                int StartIndex = st.IndexOf(',') + 2;
                return st.Substring(StartIndex , (st.Length - StartIndex) -2);
            }
            else
                return st.Substring(0, st.Length - 2);
        }
       

        public static string FindCode(string TableName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);
            string ColumnIDName = dtColumns.Rows[0]["COLUMN_NAME"].ToString();

            string Code = $"public static bool Get{ConvertToSingle(TableName)} ({FindParameters(dtColumns)})\n{"{"}\n" +
                $"{ConnectionLine}\n\n" +

                $"string query = @\"Select * from {TableName} where {ColumnIDName} = @{ColumnIDName};\";\n\n" +

                $"{CommandLine}\n\n" +

                $"Command.Parameters.AddWithValue(\"@{ColumnIDName}\", {ColumnIDName});\n\n" +

                $"bool IsFound = false;\r\n            try\r\n            {{\r\n                Connection.Open();\r\n                SqlDataReader Reader = Command.ExecuteReader();\r\n\r\n                while (Reader.Read())\r\n                {{" +

                $"IsFound = true;\n{FindSetVariables(dtColumns)}\n{"}"}\n" +
               
                $"Reader.Close();\r\n            }}\r\n            catch (Exception ex)\r\n            {{\r\n\r\n            }}\r\n            finally\r\n            {{\r\n                Connection.Close();\r\n            }}\r\n\r\n            return IsFound;\r\n        }}" +
                
                $"\n\n";

            return Code;
        }
        private static string AddNewCode(string TableName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);
            string Parameters = InsertParameters(dtColumns);
            string ColumnIDName = dtColumns.Rows[0]["COLUMN_NAME"].ToString();

            string Code = $"public static int AddNew{ConvertToSingle(TableName)} ({GetParameters(dtColumns, true)})\n{"{"}\n" +

                 $"{ConnectionLine}\n\n" +

                $"string query = @\"Insert into {TableName} ({Parameters}) \nValues ({"@" + Parameters.Replace(",", ",@")}); \nSELECT SCOPE_IDENTITY();\";\n\n" +

                $"{CommandLine}\n\n{ParametersAddWithValue(dtColumns, true)}\n\nint {ColumnIDName} = -1;\n" +

                $"try\r\n            {{\r\n                Connection.Open();\r\n                object Result = Command.ExecuteScalar();\r\n\r\n                if (Result != null && int.TryParse(Result.ToString(), out int ID))\r\n                {{\r\n                    {ColumnIDName} = ID;\r\n                }}\r\n\r\n            }}\r\n            catch (Exception ex)\r\n            {{\r\n                //\r\n            }}\r\n            finally\r\n            {{\r\n                Connection.Close();\r\n            }}\r\n\r\n            return {ColumnIDName};\r\n        }}" +
              
                $"\n\n";

            return Code;
        }
        private static string UpdateCode(string TableName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);
            string ColumnIDName = dtColumns.Rows[0]["COLUMN_NAME"].ToString();
            string Code = $"public static bool Update{ConvertToSingle(TableName)} ({GetParameters(dtColumns, false)})\n{"{"}\n" +

                $"{ConnectionLine}\n\n" +

                $"string query = @\"Update {TableName} Set \n{UpdateParameters(dtColumns)}\nwhere {ColumnIDName} = @{ColumnIDName}\";\n\n" +

                $"{CommandLine}\n\n{ParametersAddWithValue(dtColumns, false)}\n\n" +

                $"int RowAffected = 0;\r\n            try\r\n            {{\r\n                Connection.Open();\r\n                RowAffected = Command.ExecuteNonQuery();\r\n            }}\r\n            catch (Exception ex)\r\n            {{\r\n\r\n            }}\r\n            finally\r\n            {{\r\n                Connection.Close();\r\n            }}\r\n\r\n            return RowAffected > 0;\r\n        }}" +

                $"\n\n";

            return Code;
        }
        public static string EditCode(string TableName)
        {
            return AddNewCode(TableName) + UpdateCode(TableName);
        }

        public static string DeleteCode(string TableName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);
            string ColumnIDName = dtColumns.Rows[0]["COLUMN_NAME"].ToString();

            string Code = $"public static bool Delete{ConvertToSingle(TableName)}(int {ColumnIDName})\n{"{"}\n" +

                $"{ConnectionLine}\n\n" +

                $"string query = @\"DELETE FROM {TableName}\r\n                                      WHERE {ColumnIDName} = @{ColumnIDName}\";\n\n" +

                $"{CommandLine}\n\nCommand.Parameters.AddWithValue(\"@{ColumnIDName}\", {ColumnIDName});\n\n" +

                $"int RowAffected = 0;\r\n            try\r\n            {{\r\n                Connection.Open();\r\n                RowAffected = Command.ExecuteNonQuery();\r\n            }}\r\n            catch (Exception ex)\r\n            {{\r\n\r\n            }}\r\n            finally\r\n            {{\r\n                Connection.Close();\r\n            }}\r\n\r\n            return RowAffected > 0;\r\n        }}" +
                
                $"\n\n";
            return Code;
        }
        public static string GetTableCode(string TableName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);

            string Code = $"public static DataTable Get{TableName}()\n{"{"}\n" +

                $"{ConnectionLine}\n\n" +

                $"string query = @\"Select * FROM {TableName}\";\n\n" +

                $"{CommandLine}\n\n" +

                $"DataTable dataTable = new DataTable();\ntry\r\n            {{\r\n                Connection.Open();\r\n                SqlDataReader Reader = Command.ExecuteReader();\r\n                if (Reader.HasRows)\r\n                {{\r\n                    dataTable.Load(Reader);\r\n                }}\r\n            }}\r\n            catch (Exception ex)\r\n            {{\r\n\r\n            }}\r\n            finally\r\n            {{\r\n                Connection.Close();\r\n            }}\r\n\r\n\r\n            return dataTable;"+"\n}" +

                $"\n\n";
            return Code;
        }
        public static string GetTableByColumnCode(string TableName, string ColumnName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);
            DataRow[] Rows = dtColumns.Select($"COLUMN_NAME = '{ColumnName}'");

            string Code = $"public static DataTable Get{TableName}By{ColumnName}({GetDataType(Rows[0]["DATA_TYPE"].ToString())} {ColumnName})\n{"{"}\n" +

                $"{ConnectionLine}\n\n" +

                $"string query = @\"Select * FROM {TableName} Where {ColumnName} = @{ColumnName}\";\n\n" +

                $"{CommandLine}\n\nCommand.Parameters.AddWithValue(\"@{ColumnName}\", {ColumnName});\n\n" +

                $"DataTable dataTable = new DataTable();\ntry\r\n            {{\r\n                Connection.Open();\r\n                SqlDataReader Reader = Command.ExecuteReader();\r\n                if (Reader.HasRows)\r\n                {{\r\n                    dataTable.Load(Reader);\r\n                }}\r\n            }}\r\n            catch (Exception ex)\r\n            {{\r\n\r\n            }}\r\n            finally\r\n            {{\r\n                Connection.Close();\r\n            }}\r\n\r\n\r\n            return dataTable;"+ "\n}" +

                $"\n\n";
            return Code;
        }
        public static string IsExistByOneColumnCode(string TableName, string ColumnName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);
            DataRow[] Rows = dtColumns.Select($"COLUMN_NAME = '{ColumnName}'");

            string Code = $"public static bool Is{ConvertToSingle(TableName)}ExistBy{ColumnName}({GetDataType(Rows[0]["DATA_TYPE"].ToString())} {ColumnName})\n{"{"}\n" +
                $"{ConnectionLine}\n\n" +

                $"string query = @\"Select IsFound = 1 from {TableName} where {ColumnName} = @{ColumnName};\";\n\n" +

                $"{CommandLine}\n\n" +

                $"Command.Parameters.AddWithValue(\"@{ColumnName}\", {ColumnName});\n\n" +

                $"bool IsFound = false;\r\n            try\r\n            {{\r\n                Connection.Open();\r\n                object Result = Command.ExecuteScalar();\r\n\r\n                if (Result != null)\r\n                {{\r\n                    IsFound = true;\r\n                }}\r\n\r\n            }}\r\n            catch (Exception ex)\r\n            {{\r\n                //\r\n            }}\r\n            finally\r\n            {{\r\n                Connection.Close();\r\n            }}\r\n\r\n            return IsFound;\r\n        }}" +
                
                $"\n\n";

            return Code;
        }
        public static string IsExistByTwoColumnCode(string TableName, string ColumnName1, string ColumnName2)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);
            DataRow[] Rows1 = dtColumns.Select($"COLUMN_NAME = '{ColumnName1}'");
            DataRow[] Rows2 = dtColumns.Select($"COLUMN_NAME = '{ColumnName2}'");

            string Code = $"public static bool Is{ConvertToSingle(TableName)}ExistBy{ColumnName1}And{ColumnName2}({GetDataType(Rows1[0]["DATA_TYPE"].ToString())} {ColumnName1}, {GetDataType(Rows2[0]["DATA_TYPE"].ToString())} {ColumnName2})\n{"{"}\n" +
                $"{ConnectionLine}\n\n" +

                $"string query = @\"Select IsFound = 1 from {TableName} where {ColumnName1} = @{ColumnName1} and {ColumnName2} = @{ColumnName2};\";\n\n" +

                $"{CommandLine}\n\n" +

                $"Command.Parameters.AddWithValue(\"@{ColumnName1}\", {ColumnName1});\n" +
                $"Command.Parameters.AddWithValue(\"@{ColumnName2}\", {ColumnName2});\n\n" +

                $"bool IsFound = false;\r\n            try\r\n            {{\r\n                Connection.Open();\r\n                object Result = Command.ExecuteScalar();\r\n\r\n                if (Result != null)\r\n                {{\r\n                    IsFound = true;\r\n                }}\r\n\r\n            }}\r\n            catch (Exception ex)\r\n            {{\r\n                //\r\n            }}\r\n            finally\r\n            {{\r\n                Connection.Close();\r\n            }}\r\n\r\n            return IsFound;\r\n        }}" +

                $"\n\n";

            return Code;
        }
        
       
    }
}

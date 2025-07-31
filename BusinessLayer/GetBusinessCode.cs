using DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public partial class clsGetCode
    {
        private static string Mode = @"enum enMode{ AddNew, Update } 
                                       enMode Mode = enMode.AddNew;" + "\n\n";
        private static string InitializeVariable(string ColumnName, string ColumnType)
        {
            switch (ColumnType)
            {
                case "string":
                    return $"{ColumnName} = \"\";";
                case "DateTime":
                    return $"{ColumnName} = default;";
                default:
                    if (ColumnName.Contains("ID"))
                        return $"{ColumnName} = -1;";
                    else
                        return $"{ColumnName} = 0;";
            }
        }
        private static string GetBusinessParameters(DataTable dtColumns)
        {
            string st = "";
            foreach (DataRow Row in dtColumns.Rows)
            {
                st += $"public {GetDataType(Row["DATA_TYPE"].ToString())} {Row["COLUMN_NAME"]} " + "{ get; set; }\n";
            }

            return st + "\n";
        }
        private static string GetdefaultConstructor(DataTable dtColumns, string TableName)
        {
            string st = $"public cls{ConvertToSingle(TableName)}()" + "\n{\n";
            foreach (DataRow Row in dtColumns.Rows)
            {
                st += InitializeVariable(Row["COLUMN_NAME"].ToString(),GetDataType(Row["DATA_TYPE"].ToString()) ) + "\n";
            }

             st += "\nMode = enMode.AddNew;\n}\n\n";

            return st;
        }
        private static string GetParametarizedConstructor(DataTable dtColumns, string TableName)
        {
            string st = $"private cls{ConvertToSingle(TableName)}({GetParameters(dtColumns, false)})" + "\n{\n";
            foreach (DataRow Row in dtColumns.Rows)
            {
                st += $"this.{Row["COLUMN_NAME"]}" + "=" + $"{Row["COLUMN_NAME"]};" + "\n";
            }

            st += "\nMode = enMode.Update;\n}\n\n";
            return st;
        }
        private static string GetBussinessFindParameters(DataTable dtColumns)
        {
            string st = "";
            string DataType;
            foreach (DataRow Row in dtColumns.Rows)
            {
                DataType = GetDataType(Row["DATA_TYPE"].ToString());
                st += $"{DataType} " + InitializeVariable(Row["COLUMN_NAME"].ToString(), DataType) + "\n";

            }

            int StartIndex = st.IndexOf('\n') +1;
            return st.Substring(StartIndex , st.Length - StartIndex) + "\n\n";

        }
        private static string FindArguments(DataTable dtColumns)
        {
            string st = "";
            foreach (DataRow Row in dtColumns.Rows)
            {
                st += "ref " + Row["COLUMN_NAME"] + ", ";
            }
            if (st != "")
                return st.Substring(4, st.Length - 6);
            else
                return "";
        }
        private static string ParametarizedConstructorArguments(DataTable dtColumns, string TableName)
        {
            string Code = FindArguments(dtColumns);

            Code = Code.Replace("ref ", " ");

            Code = Code.Insert(0, $"return new cls{ConvertToSingle(TableName)}(");

            Code += ");";
            return Code;
        }
        private static string ReturnBussinessFindCode(DataTable dtColumns, string TableName)
        {
            string SingleTableName = ConvertToSingle(TableName);
            string Code = $"if (cls{SingleTableName}Data.Get{SingleTableName}({FindArguments(dtColumns)}))\n";
                Code += $"{ParametarizedConstructorArguments(dtColumns, TableName)}" + "\n\nreturn null;\n}";

            return Code;
        }

        private static string BussinessUpdateCode(DataTable dtColumns, string TableName)
        {
            string SingleTableName = ConvertToSingle(TableName);
            string Code  = $"private bool _Update{SingleTableName}()\n" + "{\n";
            Code += $"return cls{SingleTableName}Data.Update{SingleTableName}({FindArguments(dtColumns).Replace("ref "," ")});\n";

            return Code + "}\n\n";
        }
        private static string BussinessAddNewCode(DataTable dtColumns, string TableName)
        {
            string SingleTableName = ConvertToSingle(TableName);

            string ColumnIDName = dtColumns.Rows[0]["COLUMN_NAME"].ToString();
            string Code = $"private bool _AddNew{SingleTableName}()\n" + "{\n";

            string Arguments = FindArguments(dtColumns).Replace("ref ", " ");
            Arguments = Arguments.Remove(0, Arguments.IndexOf(',') + 1);

            Code += $"{ColumnIDName} = cls{SingleTableName}Data.AddNew{SingleTableName}({Arguments});\n\n";
            Code += $"return {ColumnIDName} != -1;\n";

            return Code + "}\n\n";
        }
        private static string BussinessSaveCode(string TableName)
        {
            string SingleTableName = ConvertToSingle(TableName);

            return "public bool Save()\n{\nswitch (Mode)\n{\ncase enMode.AddNew:\n\nif (_AddNew" + SingleTableName + "())\n{\nMode = enMode.Update;\nreturn true;\n}\nelse\n{\nreturn false;\n}\n\ncase enMode.Update:\nreturn _Update"+ SingleTableName + "();\n\n\n}\n\nreturn false;\n}\n\n";
        }
        private static string RemoveDataTypes(string MethodParameter)
        {
            string[] Parameters = MethodParameter.Split(',');

            for (int i = 0; i < Parameters.Length; i++)
            {
                Parameters[i] = Parameters[i].Trim();
                if (Parameters[i].StartsWith("("))
                    Parameters[i] = Parameters[i].Substring(1, Parameters[i].Length - 1);

                if (Parameters[i].EndsWith(")"))
                    Parameters[i] = Parameters[i].Substring(0, Parameters[i].Length - 1);

                Parameters[i] = Parameters[i].Substring(Parameters[i].IndexOf(' ') + 1);

            }

            return string.Join(",", Parameters);
        }

        public static string GenerateBussinessInitializedCode(string TableName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);

            string Code = "";
            Code += Mode;
            Code += GetBusinessParameters(dtColumns);
            Code += GetdefaultConstructor(dtColumns, TableName);
            Code += GetParametarizedConstructor(dtColumns, TableName);

            return Code;
        }
        public static string GetBussinessFindCode(string TableName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);
            string ColumnIDName = dtColumns.Rows[0]["COLUMN_NAME"].ToString();
            string SingleWord = ConvertToSingle(TableName);

            string Code = $" public static cls{SingleWord} Get{SingleWord} (int {ColumnIDName})\n{"{"}\n";
            Code += GetBussinessFindParameters(dtColumns);
            Code += ReturnBussinessFindCode(dtColumns, TableName);

            return Code;
        }
        public static string GetBussinessEditCode(string TableName)
        {
            DataTable dtColumns = clsShowData.GetColumnsDetails(TableName);
            string Code = "";
            Code += BussinessAddNewCode(dtColumns, TableName);
            Code += BussinessUpdateCode(dtColumns,TableName);
            Code += BussinessSaveCode(TableName);

            return Code;
        }
        public static string GetAnotherBussinessFunctionCode(string DataAccessCode, string TableName)
        {
            string Code = DataAccessCode.Substring(0, DataAccessCode.IndexOf(')') + 1);

            int StartIndex = Code.IndexOf('(');
            int EndIndex = Code.IndexOf(')');
            int StartMethodName = Code.LastIndexOf(" ", StartIndex) + 1;
            string MethodName = Code.Substring(StartMethodName, StartIndex - StartMethodName);
            Code += "\n{\nreturn cls" + ConvertToSingle(TableName) + $"Data.{MethodName}({RemoveDataTypes(Code.Substring(StartIndex, EndIndex - StartIndex))})" +";\n}\n\n";

            return Code;
        } 
    }
}

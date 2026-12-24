using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
//using Microsoft.Data.SqlClient;
namespace SALES.DAL
{
    internal class DataAccessLeyer
    {
        SqlConnection SqlConnection;

        //يقوم هذا المشيد بتهيئة كائن الاتصال
        public DataAccessLeyer()
        {
            SqlConnection = new SqlConnection(
                @"server=(localdb)\MSSQLLocalDB; Database=Sales_DB; integrated Security=true"
            );
        }

        //دالة فتح الاتصال
        public void Open()
        {
            if (SqlConnection.State != ConnectionState.Open)
                SqlConnection.Open();
        }
        //دالة اغلاق الاتصال
        public void Close()
        {
            if (SqlConnection.State != ConnectionState.Closed)
                SqlConnection.Close();
        }
        //دالة تقوم بقراءة البيانات
        public DataTable SelectData(string stored_procedure, SqlParameter[] param)
        {
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = stored_procedure;
            sqlCommand.Connection = SqlConnection;
            if (param != null)
            {
                for (int i = 0; i < param.Length; i++)
                {
                    sqlCommand.Parameters.Add(param[i]);
                }
            }
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            return dataTable; 

        }
        //دالة تقوم بادخال وتحديث وحذف البيانات من قاعدة البيانات
public void ExecuteCommand(string stored_procedure, SqlParameter[] param)
        {
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = stored_procedure;
            sqlCommand.Connection = SqlConnection;
            if (param != null)
            {
                for (int i = 0; i < param.Length; i++)
                {
                    sqlCommand.Parameters.Add(param[i]);
                }
            }
            sqlCommand.ExecuteNonQuery();
        }

    }
}

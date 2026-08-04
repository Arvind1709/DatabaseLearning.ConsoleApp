using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.Helpers
{
    public static class SqlServerStoredProcedureHelper
    {
        //public static SqlCommand CreateStoredProcedureCommand(
        //   string procedureName,
        //   SqlConnection connection)
        //{
        //    SqlCommand command = new SqlCommand(procedureName, connection);

        //    command.CommandType = CommandType.StoredProcedure;

        //    return command;
        //}

        //public static void AddParameters(
        //    SqlCommand command,
        //    Dictionary<string, object> parameters)
        //{
        //    if (parameters == null || parameters.Count == 0)
        //        return;

        //    foreach (var parameter in parameters)
        //    {
        //        command.Parameters.AddWithValue(
        //            parameter.Key,
        //            parameter.Value ?? DBNull.Value);
        //    }
        //}


        #region Command

        public static SqlCommand CreateStoredProcedureCommand(string procedureName,SqlConnection connection)
        {
            SqlCommand command = new SqlCommand(procedureName, connection);
            command.CommandType = CommandType.StoredProcedure;

            return command;
        }

        #endregion

        #region Parameters

        public static void AddParameters(SqlCommand command,Dictionary<string, object> parameters)
        {
            if (parameters == null || parameters.Count == 0)
                return;

            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(
                    parameter.Key,
                    parameter.Value ?? DBNull.Value);
            }
        }

        #endregion

        #region ExecuteNonQuery

        public static int ExecuteNonQuery(string procedureName,Dictionary<string, object> parameters)
        {
            using SqlConnection connection = SqlServerDbHelper_with_Dictionary.GetOpenConnection();

            using SqlCommand command = CreateStoredProcedureCommand(procedureName, connection);

            AddParameters(command, parameters);

            return command.ExecuteNonQuery();
        }

        #endregion

        #region ExecuteScalar

        public static T ExecuteScalar<T>(
            string procedureName,
            Dictionary<string, object> parameters)
        {
            using SqlConnection connection = SqlServerDbHelper_with_Dictionary.GetOpenConnection();

            using SqlCommand command = CreateStoredProcedureCommand(procedureName, connection);

            AddParameters(command, parameters);

            object? result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return default!;

            return (T)Convert.ChangeType(result, typeof(T));
        }

        #endregion

        #region ExecuteReader

        public static SqlDataReader ExecuteReader(
            string procedureName,
            Dictionary<string, object> parameters)
        {
            SqlConnection connection = SqlServerDbHelper_with_Dictionary.GetOpenConnection();

            SqlCommand command = CreateStoredProcedureCommand(procedureName, connection);

            AddParameters(command, parameters);

            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }

        #endregion

        #region DataTable

        public static DataTable FillDataTable(
            string procedureName,
            Dictionary<string, object> parameters)
        {
            using SqlConnection connection = SqlServerDbHelper_with_Dictionary.GetOpenConnection();

            SqlCommand command = CreateStoredProcedureCommand(procedureName, connection);

            AddParameters(command, parameters);

            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataTable table = new DataTable();

            adapter.Fill(table);

            return table;
        }

        #endregion

        #region DataSet

        public static DataSet FillDataSet(
            string procedureName,
            Dictionary<string, object> parameters)
        {
            using SqlConnection connection = SqlServerDbHelper_with_Dictionary.GetOpenConnection();

            SqlCommand command =
                CreateStoredProcedureCommand(procedureName, connection);

            AddParameters(command, parameters);

            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataSet dataSet = new DataSet();

            adapter.Fill(dataSet);

            return dataSet;
        }

        #endregion
    }
}

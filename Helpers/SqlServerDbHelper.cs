using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.Helpers
{
    public static class SqlServerDbHelper
    {
        #region Connection

        public static SqlConnection GetOpenConnection()
        {
            SqlConnection connection = new SqlConnection(ConfigurationHelper.ConnectionString);

            connection.Open();

            return connection;
        }

        #endregion

        #region Command

        public static SqlCommand CreateCommand(
            string commandText,
            SqlConnection connection,
            CommandType commandType = CommandType.Text)
        {
            SqlCommand command = new SqlCommand(commandText, connection);

            command.CommandType = commandType;

            return command;
        }

        #endregion

        #region Parameters

        public static void AddParameters(
            SqlCommand command,
            params SqlParameter[] parameters)
        {
            if (parameters == null || parameters.Length == 0)
                return;

            command.Parameters.AddRange(parameters);
        }

        #endregion

        #region ExecuteScalar

        public static T ExecuteScalar<T>(
            string query,
            params SqlParameter[] parameters)
        {
            using SqlConnection connection = GetOpenConnection();

            using SqlCommand command = CreateCommand(query, connection);

            AddParameters(command, parameters);

            object? result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return default!;

            return (T)Convert.ChangeType(result, typeof(T));
        }

        #endregion

        #region ExecuteNonQuery

        public static int ExecuteNonQuery(
            string query,
            params SqlParameter[] parameters)
        {
            using SqlConnection connection = GetOpenConnection();

            using SqlCommand command = CreateCommand(query, connection);

            AddParameters(command, parameters);

            return command.ExecuteNonQuery();
        }

        #endregion

        #region ExecuteReader

        public static SqlDataReader ExecuteReader(
            string query,
            params SqlParameter[] parameters)
        {
            SqlConnection connection = GetOpenConnection();

            SqlCommand command = CreateCommand(query, connection);

            AddParameters(command, parameters);

            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }

        #endregion

        #region DataTable

        public static DataTable FillDataTable(
            string query,
            params SqlParameter[] parameters)
        {
            using SqlConnection connection = GetOpenConnection();

            using SqlCommand command = CreateCommand(query, connection);

            AddParameters(command, parameters);

            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataTable table = new DataTable();

            adapter.Fill(table);

            return table;
        }

        #endregion

        #region DataSet

        public static DataSet FillDataSet(
            string query,
            params SqlParameter[] parameters)
        {
            using SqlConnection connection = GetOpenConnection();

            using SqlCommand command = CreateCommand(query, connection);

            AddParameters(command, parameters);

            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataSet dataSet = new DataSet();

            adapter.Fill(dataSet);

            return dataSet;
        }

        #endregion
    }
}

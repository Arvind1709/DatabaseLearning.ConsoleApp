using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.Helpers
{
    public static class SqlServerDbHelper_with_Dictionary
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

        public static SqlCommand CreateCommand(string query, SqlConnection connection)
        {
            SqlCommand command = new SqlCommand(query, connection);
            command.CommandType = CommandType.Text;

            return command;
        }

        #endregion

        #region Parameters

        public static void AddParameters(SqlCommand command, Dictionary<string, object> parameters)
        {
            if (parameters == null || parameters.Count == 0)
                return;

            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter.Key, parameter.Value ?? DBNull.Value);
            }
        }

        #endregion

        #region ExecuteScalar

        public static T ExecuteScalar<T>(string query)
        {
            using SqlConnection connection = GetOpenConnection();
            using SqlCommand command = CreateCommand(query, connection);

            object? result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return default!;

            return (T)Convert.ChangeType(result, typeof(T));
        }

        public static T ExecuteScalar<T>(string query, Dictionary<string, object> parameters)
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

        public static int ExecuteNonQuery(string query)
        {
            using SqlConnection connection = GetOpenConnection();
            using SqlCommand command = CreateCommand(query, connection);

            return command.ExecuteNonQuery();
        }

        public static int ExecuteNonQuery(string query, Dictionary<string, object> parameters)
        {
            using SqlConnection connection = GetOpenConnection();
            using SqlCommand command = CreateCommand(query, connection);

            AddParameters(command, parameters);

            return command.ExecuteNonQuery();
        }

        #endregion

        #region ExecuteReader

        public static SqlDataReader ExecuteReader(string query)
        {
            SqlConnection connection = GetOpenConnection();
            SqlCommand command = CreateCommand(query, connection);

            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }

        public static SqlDataReader ExecuteReader(string query, Dictionary<string, object> parameters)
        {
            SqlConnection connection = GetOpenConnection();
            SqlCommand command = CreateCommand(query, connection);

            AddParameters(command, parameters);

            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }

        #endregion

        #region DataTable

        public static DataTable FillDataTable(string query)
        {
            using SqlConnection connection = GetOpenConnection();

            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

            DataTable table = new DataTable();

            adapter.Fill(table);

            return table;
        }

        public static DataTable FillDataTable(string query, Dictionary<string, object> parameters)
        {
            using SqlConnection connection = GetOpenConnection();

            SqlCommand command = CreateCommand(query, connection);

            AddParameters(command, parameters);

            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataTable table = new DataTable();

            adapter.Fill(table);

            return table;
        }

        #endregion

        #region DataSet

        public static DataSet FillDataSet(string query)
        {
            using SqlConnection connection = GetOpenConnection();

            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

            DataSet dataSet = new DataSet();

            adapter.Fill(dataSet);

            return dataSet;
        }

        public static DataSet FillDataSet(string query, Dictionary<string, object> parameters)
        {
            using SqlConnection connection = GetOpenConnection();

            SqlCommand command = CreateCommand(query, connection);

            AddParameters(command, parameters);

            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataSet dataSet = new DataSet();

            adapter.Fill(dataSet);

            return dataSet;
        }

        #endregion
    }
}

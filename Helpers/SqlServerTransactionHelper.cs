using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.Helpers
{
    public static class SqlServerTransactionHelper
    {
        /// <summary>
        /// Begins a SQL Server transaction.
        /// </summary>
        public static SqlTransaction BeginTransaction(SqlConnection connection)
        {
            return connection.BeginTransaction();
        }

        /// <summary>
        /// Commits the current transaction.
        /// </summary>
        public static void Commit(SqlTransaction transaction)
        {
            transaction.Commit();
        }

        /// <summary>
        /// Rolls back the current transaction.
        /// </summary>
        public static void Rollback(SqlTransaction transaction)
        {
            transaction.Rollback();
        }
    }
}

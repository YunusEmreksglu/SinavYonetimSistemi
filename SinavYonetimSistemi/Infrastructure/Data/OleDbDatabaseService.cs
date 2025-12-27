using System;
using System.Data;
using System.Data.OleDb;
using SorumlulukSınavı_Deneme2.Core.Interfaces;

namespace SorumlulukSınavı_Deneme2.Infrastructure.Data
{
    public class OleDbDatabaseService : IDatabaseService
    {
        private readonly string _connectionString;

        public OleDbDatabaseService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public OleDbConnection GetConnection()
        {
            return new OleDbConnection(_connectionString);
        }

        public DataTable ExecuteQuery(string query)
        {
            using (var connection = GetConnection())
            {
                using (var command = new OleDbCommand(query, connection))
                {
                    using (var adapter = new OleDbDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public int ExecuteNonQuery(string query)
        {
             using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new OleDbCommand(query, connection))
                {
                    return command.ExecuteNonQuery();
                }
            }
        }

        public object ExecuteScalar(string query)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new OleDbCommand(query, connection))
                {
                    return command.ExecuteScalar();
                }
            }
        }
    }
}

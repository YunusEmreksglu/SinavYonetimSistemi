using System.Data;
using System.Data.OleDb;

namespace SorumlulukSınavı_Deneme2.Core.Interfaces
{
    public interface IDatabaseService
    {
        DataTable ExecuteQuery(string query);
        int ExecuteNonQuery(string query);
        object ExecuteScalar(string query);
        OleDbConnection GetConnection(); // Temporary exposure for legacy helper compatibility
    }
}

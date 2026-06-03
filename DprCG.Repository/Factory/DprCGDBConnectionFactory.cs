//using System.Data;
//using Microsoft.Data.SqlClient;

//namespace DprCG.Repository.Factory
//{
//    public class DprCGDBConnectionFactory
//        : IDprCGDBConnectionFactory   // ✅ MUST IMPLEMENT
//    {
//        private readonly string _connectionString;

//        public DprCGDBConnectionFactory(string connectionString)
//        {
//            _connectionString = connectionString;
//        }

//        public IDbConnection GetConnection =>
//            new SqlConnection(_connectionString);
//    }
//}


using System.Data;
using System.Data.SqlClient;

namespace DprCG.Repository.Factory
{
    public class DprCGDBConnectionFactory : IDprCGDBConnectionFactory
    {
        private readonly string _connectionString;

        public DprCGDBConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection GetConnection =>
            new SqlConnection(_connectionString);
    }
}

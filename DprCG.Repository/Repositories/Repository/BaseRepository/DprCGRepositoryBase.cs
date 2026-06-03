//using Dapper;
//using DprCG.Repository.Factory;
//using System.Data;

//namespace DprCG.Repository.Repositories.Repository.BaseRepository
//{
//    public abstract class BaseRepository
//    {
//        protected readonly IDprCGDBConnectionFactory _factory;

//        protected BaseRepository(IDprCGDBConnectionFactory factory)
//        {
//            _factory = factory;
//        }

//        protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object param = null)
//        {
//            using IDbConnection db = _factory.CreateConnection();
//            return await db.QueryAsync<T>(sql, param);
//        }

//        protected async Task<int> ExecuteAsync(string sql, object param = null)
//        {
//            using IDbConnection db = _factory.CreateConnection();
//            return await db.ExecuteAsync(sql, param);
//        }
//    }
//}






using System;
using System.Data;
using DprCG.Repository.Factory;

namespace DprCG.Repository.BaseRepository
{
    public class DprCGRepositoryBase : IDisposable
    {
        protected IDbConnection Connection;
        private bool _disposed;

        protected DprCGRepositoryBase(
            IDprCGDBConnectionFactory connectionFactory)
        {
            try
            {
                Connection = connectionFactory.GetConnection;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    Connection?.Dispose();
                }
                _disposed = true;
            }
        }

        ~DprCGRepositoryBase()
        {
            Dispose(false);
        }
    }
}


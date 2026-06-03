using System.Data;

public interface IDprCGDBConnectionFactory
{
    IDbConnection GetConnection { get; }
}
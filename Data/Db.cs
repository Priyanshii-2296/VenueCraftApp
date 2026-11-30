using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
namespace VenueCraftApp.Data;

/// <summary>Thin ADO.NET helper: opens connections and runs parameterized commands (no string-concatenated SQL).</summary>
public sealed class Db
{
    public string ConnectionString { get; }
    public Db(IConfiguration cfg)
    {
        ConnectionString = cfg.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing in appsettings.json");
    }

    public DbConnection Open() { var c = new SqlConnection(ConnectionString); c.Open(); return c; }

    public static (string Name, object? Value) P(string name, object? value) => (name, value);

    private static DbCommand Cmd(DbConnection c, DbTransaction? tx, string sql, (string Name, object? Value)[] ps)
    {
        var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        cmd.Transaction = tx;
        foreach (var (name, value) in ps)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            if (value is decimal)
            {
                p.DbType = DbType.Decimal;
                if (p is IDbDataParameter dp) { dp.Precision = 18; dp.Scale = 2; }
            }
            p.Value = value ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }
        return cmd;
    }

    public int Exec(DbConnection c, DbTransaction? tx, string sql, params (string Name, object? Value)[] ps)
    { using var cmd = Cmd(c, tx, sql, ps); return cmd.ExecuteNonQuery(); }

    public T? Scalar<T>(DbConnection c, DbTransaction? tx, string sql, params (string Name, object? Value)[] ps)
    {
        using var cmd = Cmd(c, tx, sql, ps);
        var o = cmd.ExecuteScalar();
        if (o == null || o is DBNull) return default;
        return (T)Convert.ChangeType(o, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
    }

    public List<T> Query<T>(DbConnection c, DbTransaction? tx, string sql, Func<DbDataReader, T> map, params (string Name, object? Value)[] ps)
    {
        var list = new List<T>();
        using var cmd = Cmd(c, tx, sql, ps);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(map(r));
        return list;
    }

    // Convenience overloads that manage their own connection
    public int Exec(string sql, params (string Name, object? Value)[] ps) { using var c = Open(); return Exec(c, null, sql, ps); }
    public T? Scalar<T>(string sql, params (string Name, object? Value)[] ps) { using var c = Open(); return Scalar<T>(c, null, sql, ps); }
    public List<T> Query<T>(string sql, Func<DbDataReader, T> map, params (string Name, object? Value)[] ps) { using var c = Open(); return Query(c, null, sql, map, ps); }
}

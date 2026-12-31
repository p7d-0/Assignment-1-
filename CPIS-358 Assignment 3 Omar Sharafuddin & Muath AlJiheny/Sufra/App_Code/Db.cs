using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
public static class Db
{
    private const string Server = @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;";
    private static readonly string[] SqlServerTables = new string[]
    {
        "IF OBJECT_ID('dbo.Users','U') IS NULL CREATE TABLE dbo.Users (Id INT IDENTITY(1,1) PRIMARY KEY, Name NVARCHAR(100) NOT NULL, Email NVARCHAR(150) NOT NULL UNIQUE, Phone NVARCHAR(20) NULL, PasswordHash NVARCHAR(200) NOT NULL, Role NVARCHAR(20) NOT NULL, City NVARCHAR(50) NOT NULL, CreatedAt DATETIME NOT NULL)",
        "IF OBJECT_ID('dbo.Meals','U') IS NULL CREATE TABLE dbo.Meals (Id INT IDENTITY(1,1) PRIMARY KEY, Dish NVARCHAR(100) NOT NULL, Area NVARCHAR(100) NOT NULL, DonorId INT NULL REFERENCES dbo.Users(Id), Status NVARCHAR(20) NOT NULL, ClaimedBy INT NULL REFERENCES dbo.Users(Id), CreatedAt DATETIME NOT NULL)",
        "IF OBJECT_ID('dbo.Feedback','U') IS NULL CREATE TABLE dbo.Feedback (Id INT IDENTITY(1,1) PRIMARY KEY, UserId INT NULL REFERENCES dbo.Users(Id), Name NVARCHAR(100) NOT NULL, Rating INT NOT NULL, Comment NVARCHAR(200) NOT NULL, CreatedAt DATETIME NOT NULL)",
        "IF OBJECT_ID('dbo.Messages','U') IS NULL CREATE TABLE dbo.Messages (Id INT IDENTITY(1,1) PRIMARY KEY, Name NVARCHAR(100) NOT NULL, Email NVARCHAR(150) NOT NULL, Details NVARCHAR(500) NOT NULL, CreatedAt DATETIME NOT NULL)"
    };
    private static DbConnection Open(string database = "Sufra")
    {
        SqlConnection c = new SqlConnection(Server + "Initial Catalog=" + database);
        c.Open();
        return c;
    }
    private static DbCommand Build(DbConnection conn, string sql, object[] args)
    {
        DbCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        for (int i = 0; i < args.Length; i += 2)
        {
            DbParameter p = cmd.CreateParameter();
            p.ParameterName = "@" + args[i];
            p.Value = args[i + 1] ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }
        return cmd;
    }
    public static int Execute(string sql, params object[] args)
    {
        using (DbConnection conn = Open()) using (DbCommand cmd = Build(conn, sql, args)) { return cmd.ExecuteNonQuery(); }
    }
    public static DataTable Query(string sql, params object[] args)
    {
        DataTable t = new DataTable();
        using (DbConnection conn = Open()) using (DbCommand cmd = Build(conn, sql, args)) using (DbDataReader r = cmd.ExecuteReader()) { t.Load(r); }
        return t;
    }
    public static int Count(string sql, params object[] args) { return Convert.ToInt32(Query(sql, args).Rows[0][0]); }
    public static void EnsureCreated()
    {
        using (DbConnection conn = Open("master")) using (DbCommand cmd = Build(conn, "IF DB_ID('Sufra') IS NULL CREATE DATABASE Sufra", new object[0])) { cmd.ExecuteNonQuery(); }
        foreach (string sql in SqlServerTables) { Execute(sql); }
        if (Count("SELECT COUNT(*) FROM Meals") > 0) { return; }
        string[,] s = { { "Chicken kabsa", "Al Hamra" }, { "Fresh bread", "Al Rawdah" }, { "Dates and fruit", "Al Safa" }, { "Vegetable stew", "Al Zahra" }, { "Rice and lentils", "Al Balad" } };
        for (int i = 0; i < 5; i++) { Execute("INSERT INTO Meals (Dish, Area, Status, CreatedAt) VALUES (@d, @a, 'Available', GETDATE())", "d", s[i, 0], "a", s[i, 1]); }
    }
}

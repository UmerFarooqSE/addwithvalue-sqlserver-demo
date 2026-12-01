// AddWithValue demo
// Compares three ways to pass a string parameter to a VARCHAR column:
//   A. AddWithValue                         (infers NVARCHAR)
//   B. Add(SqlDbType.VarChar) with no size  (right type, size guessed)
//   C. Add(SqlDbType.VarChar, 100)          (right type, fixed size)
//
// Run 01-setup.sql first. Then: dotnet run
// Test 1 measures logical reads. Test 2 measures time for 200 lookups.

using System.Data;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

const string ConnectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=AddWithValueDemo;Integrated Security=true;TrustServerCertificate=true";

const string Query = "SELECT Id FROM dbo.Customers WHERE Email = @Email";

string targetEmail = "user150000@example.com";

var variants = new (string Name, Action<SqlCommand, string> AddParameter)[]
{
    ("A. AddWithValue", (cmd, value) =>
        cmd.Parameters.AddWithValue("@Email", value)),

    ("B. VarChar, no size", (cmd, value) =>
        cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = value),

    ("C. VarChar(100)", (cmd, value) =>
        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = value),
};

using var connection = new SqlConnection(ConnectionString);
connection.Open();

Console.WriteLine($"SQL Server version: {connection.ServerVersion}");
Console.WriteLine($".NET version:       {Environment.Version}");
Console.WriteLine();

// ---------------------------------------------------------------
// Test 1: logical reads for one lookup
// ---------------------------------------------------------------
Console.WriteLine("=== Test 1: logical reads (one lookup) ===");

int lastLogicalReads = 0;
connection.InfoMessage += (_, e) =>
{
    var match = Regex.Match(e.Message, @"logical reads (\d+)");
    if (match.Success)
        lastLogicalReads = int.Parse(match.Groups[1].Value);
};

Execute(connection, "SET STATISTICS IO ON;");

foreach (var (name, addParameter) in variants)
{
    lastLogicalReads = 0;
    object? id = RunLookup(connection, addParameter, targetEmail);
    Console.WriteLine($"{name,-22} Id = {id}, logical reads = {lastLogicalReads}");
}

Execute(connection, "SET STATISTICS IO OFF;");
Console.WriteLine();

// ---------------------------------------------------------------
// Test 2: time for 200 lookups
// ---------------------------------------------------------------
Console.WriteLine("=== Test 2: time for 200 lookups ===");

const int Runs = 200;

foreach (var (name, addParameter) in variants)
{
    RunLookup(connection, addParameter, targetEmail); // warm-up

    var stopwatch = Stopwatch.StartNew();
    for (int i = 0; i < Runs; i++)
        RunLookup(connection, addParameter, targetEmail);
    stopwatch.Stop();

    Console.WriteLine($"{name,-22} {stopwatch.ElapsedMilliseconds} ms");
}
Console.WriteLine();

// ---------------------------------------------------------------
// Helpers
// ---------------------------------------------------------------
static object? RunLookup(SqlConnection connection, Action<SqlCommand, string> addParameter, string email)
{
    using var cmd = new SqlCommand(Query, connection);
    addParameter(cmd, email);
    return cmd.ExecuteScalar();
}

static void Execute(SqlConnection connection, string sql)
{
    using var cmd = new SqlCommand(sql, connection);
    cmd.ExecuteNonQuery();
}

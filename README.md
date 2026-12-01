# AddWithValue vs typed parameters: a SQL Server demo

Demo code for my DEV post: **[AddWithValue Looked Harmless. My Index Disagreed](POST_URL)**

`AddWithValue` sends a C# `string` as `NVARCHAR`. When the column is `VARCHAR`, SQL Server converts the column on every row, so it can't seek the index and scans it instead. This demo measures the difference.

## What it compares

| Variant | Code | Parameter sent |
|---|---|---|
| A | `cmd.Parameters.AddWithValue("@Email", value)` | `nvarchar` |
| B | `cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = value` | `varchar`, size taken from the value |
| C | `cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = value` | `varchar(100)` |

## What you need

1. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
2. SQL Server LocalDB. It's included with Visual Studio, or available with the SQL Server Express installer.
3. A tool to run SQL scripts against LocalDB, such as SSMS, Visual Studio's SQL Server Object Explorer, or VS Code with the SQL Server (mssql) extension.

## How to run

1. Connect to `(localdb)\MSSQLLocalDB` and run `01-setup.sql`. It creates the `AddWithValueDemo` database, a `Customers` table with 200,000 rows, and an index on the `VARCHAR` `Email` column.
2. In this folder, run:

   ```
   dotnet run
   ```

3. Optional: to see the execution plans, turn on the actual execution plan in your SQL tool and run `02-compare-plans.sql`.

## My results

SQL Server 2019 LocalDB (15.0.4382), .NET 10.0.15:

| Variant | Logical reads | Time for 200 lookups |
|---|---|---|
| A. `AddWithValue` | 884 | 7,134 ms |
| B. `VarChar`, no size | 3 | 15 ms |
| C. `VarChar(100)` | 3 | 16 ms |

I also ran it on a second laptop with SQL Server 2016 LocalDB (13.0.7037). The logical reads were the same, 884 versus 3, and `AddWithValue` again took about 7.5 seconds against well under 50 ms for the typed versions.

Your timings will differ by machine. The logical reads should match closely.

## Notes

1. **Collation matters.** The `Email` column uses `SQL_Latin1_General_CP1_CI_AS`, a SQL collation. With a Windows collation, SQL Server can sometimes still seek after the conversion, so the impact may be smaller.
2. **AUTO_CLOSE.** LocalDB enables `AUTO_CLOSE` by default, which drops cached data and plans whenever the last connection closes. `01-setup.sql` turns it off so timings stay stable.
3. **If your column is `NVARCHAR`,** `AddWithValue` doesn't cause this particular scan. Match the parameter type to the column type.
4. This is a local demo. Run it only on your own machine, not on a shared or production server.

## License

This project is licensed under the [MIT License](LICENSE).

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

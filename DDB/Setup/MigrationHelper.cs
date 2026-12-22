using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using DDB.Persistence;

namespace DDB.Setup;

/// <summary>
/// Helper to apply migrations to CockroachDB without table locking issues
/// </summary>
public static class MigrationHelper
{
    public static void ApplyMigrationsWithoutLocking(AppDbContext context, string? sqlScriptPath = null)
    {
        // CockroachDB doesn't support LOCK TABLE, so always use manual migration approach
        // Skip trying context.Database.Migrate() to avoid locking issues

        if (sqlScriptPath != null && File.Exists(sqlScriptPath))
        {
            var connection = context.Database.GetDbConnection() as NpgsqlConnection
                ?? throw new InvalidOperationException("Connection must be a NpgsqlConnection");

            var sqlScript = File.ReadAllText(sqlScriptPath);

            // Execute the SQL script
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = sqlScript;
                connection.Open();
                try
                {
                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    connection.Close();
                }
            }
        }
        else
        {
            // Apply migrations without table locks (CockroachDB compatible)
            ApplyMigrationsWithoutTableLocks(context);
        }
    }

    private static void ApplyMigrationsWithoutTableLocks(AppDbContext context)
    {
        var statements = new List<string>
        {
            // Create migrations history table if not exists
            @"CREATE TABLE IF NOT EXISTS ""__EFMigrationsHistory"" (
                ""MigrationId"" character varying(150) NOT NULL,
                ""ProductVersion"" character varying(32) NOT NULL,
                CONSTRAINT ""PK___EFMigrationsHistory"" PRIMARY KEY (""MigrationId"")
            );",

            // Create Events table
            @"CREATE TABLE IF NOT EXISTS ""Events"" (
                ""Id"" uuid NOT NULL,
                ""Name"" character varying(200) NOT NULL,
                ""Location"" character varying(300) NOT NULL,
                ""EventDate"" timestamp with time zone NOT NULL,
                CONSTRAINT ""PK_Events"" PRIMARY KEY (""Id"")
            );",

            // Create Users table
            @"CREATE TABLE IF NOT EXISTS ""Users"" (
                ""Id"" uuid NOT NULL,
                ""Name"" character varying(200) NOT NULL,
                ""Email"" character varying(320) NOT NULL,
                CONSTRAINT ""PK_Users"" PRIMARY KEY (""Id""),
                CONSTRAINT ""UX_Users_Email"" UNIQUE (""Email"")
            );",

            // Create TicketInventories table
            @"CREATE TABLE IF NOT EXISTS ""TicketInventories"" (
                ""EventId"" uuid NOT NULL,
                ""TotalQuantity"" integer NOT NULL,
                ""ReservedQuantity"" integer NOT NULL,
                ""SoldQuantity"" integer NOT NULL,
                CONSTRAINT ""PK_TicketInventories"" PRIMARY KEY (""EventId""),
                CONSTRAINT ""FK_TicketInventories_Events_EventId"" FOREIGN KEY (""EventId"") REFERENCES ""Events"" (""Id"") ON DELETE CASCADE
            );",

            // Create Reservations table
            @"CREATE TABLE IF NOT EXISTS ""Reservations"" (
                ""Id"" uuid NOT NULL,
                ""UserId"" uuid NOT NULL,
                ""EventId"" uuid NOT NULL,
                ""Quantity"" integer NOT NULL,
                ""Status"" character varying(50) NOT NULL,
                ""IdempotencyKey"" uuid NOT NULL,
                ""CreatedAt"" timestamp with time zone NOT NULL,
                CONSTRAINT ""PK_Reservations"" PRIMARY KEY (""Id""),
                CONSTRAINT ""FK_Reservations_Events_EventId"" FOREIGN KEY (""EventId"") REFERENCES ""Events"" (""Id"") ON DELETE CASCADE,
                CONSTRAINT ""FK_Reservations_Users_UserId"" FOREIGN KEY (""UserId"") REFERENCES ""Users"" (""Id"") ON DELETE CASCADE,
                CONSTRAINT ""UX_Reservations_IdempotencyKey"" UNIQUE (""IdempotencyKey"")
            );",

            // Create Indexes
            @"CREATE INDEX IF NOT EXISTS ""IX_Reservations_EventId"" ON ""Reservations"" (""EventId"");",
            @"CREATE INDEX IF NOT EXISTS ""IX_Reservations_IdempotencyKey"" ON ""Reservations"" (""IdempotencyKey"");",
            @"CREATE INDEX IF NOT EXISTS ""IX_Reservations_UserId"" ON ""Reservations"" (""UserId"");",
            @"CREATE INDEX IF NOT EXISTS ""IX_Users_Email"" ON ""Users"" (""Email"");",

            // Insert migration history entry if not exists
            @"INSERT INTO ""__EFMigrationsHistory"" (""MigrationId"", ""ProductVersion"")
            SELECT '20261213181825_InitialCreate', '9.0.1'
            WHERE NOT EXISTS (
                SELECT 1 FROM ""__EFMigrationsHistory""
                WHERE ""MigrationId"" = '20261213181825_InitialCreate'
            );"
        };

        var connection = context.Database.GetDbConnection() as NpgsqlConnection
            ?? throw new InvalidOperationException("Connection must be a NpgsqlConnection");

        connection.Open();
        try
        {
            foreach (var statement in statements)
            {
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = statement;
                    cmd.ExecuteNonQuery();
                }
            }
        }
        finally
        {
            connection.Close();
        }
    }
}

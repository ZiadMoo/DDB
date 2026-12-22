using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;

namespace DDB.Persistence.Migrations;

/// <summary>
/// Custom history repository for CockroachDB that doesn't use table locking
/// </summary>
#pragma warning disable EF1001
public class CockroachDBHistoryRepository : Npgsql.EntityFrameworkCore.PostgreSQL.Migrations.Internal.NpgsqlHistoryRepository
{
    public CockroachDBHistoryRepository(HistoryRepositoryDependencies dependencies)
        : base(dependencies)
    {
    }
}
#pragma warning restore EF1001


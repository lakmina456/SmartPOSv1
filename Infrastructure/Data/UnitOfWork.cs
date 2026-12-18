using Microsoft.Data.SqlClient;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// One ADO.NET transaction for multi-table business operations (e.g. save invoice).
/// Repositories share <see cref="Connection"/> / <see cref="Transaction"/>.
/// </summary>
public sealed class UnitOfWork : IAsyncDisposable, IDisposable
{
    private readonly SqlConnection _connection;
    private SqlTransaction? _transaction;
    private bool _committed;

    private UnitOfWork(SqlConnection connection, SqlTransaction transaction)
    {
        _connection = connection;
        _transaction = transaction;
    }

    public SqlConnection Connection => _connection;
    public SqlTransaction Transaction =>
        _transaction ?? throw new ObjectDisposedException(nameof(UnitOfWork));

    public static async Task<UnitOfWork> BeginAsync(IDbConnectionFactory factory, CancellationToken cancellationToken = default)
    {
        var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        var transaction = connection.BeginTransaction();
        return new UnitOfWork(connection, transaction);
    }

    public static UnitOfWork Begin(IDbConnectionFactory factory)
    {
        var connection = factory.CreateOpenConnection();
        var transaction = connection.BeginTransaction();
        return new UnitOfWork(connection, transaction);
    }

    public void Commit()
    {
        Transaction.Commit();
        _committed = true;
        DisposeTransaction();
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        await Transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        _committed = true;
        DisposeTransaction();
    }

    public void Dispose()
    {
        if (!_committed && _transaction is not null)
        {
            try { _transaction.Rollback(); } catch { /* ignore */ }
        }
        DisposeTransaction();
        _connection.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (!_committed && _transaction is not null)
        {
            try { await _transaction.RollbackAsync().ConfigureAwait(false); } catch { /* ignore */ }
        }
        DisposeTransaction();
        await _connection.DisposeAsync().ConfigureAwait(false);
    }

    private void DisposeTransaction()
    {
        _transaction?.Dispose();
        _transaction = null;
    }
}

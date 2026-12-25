using Microsoft.Data.SqlClient;

namespace SmartPOSv1.Infrastructure.Data;

/// <summary>
/// One ADO.NET transaction for multi-table business operations (e.g. save invoice).
/// Repositories share <see cref="Connection"/> / <see cref="Transaction"/>.
/// While a shared unit of work is open (<see cref="BeginShared"/>), every other one begun in the same call flow joins
/// its transaction: its commit only reports success, and the shared one decides. A read that opens its own connection
/// meanwhile would wait for the rows the transaction holds, so do not load data inside one.
/// </summary>
public sealed class UnitOfWork : IAsyncDisposable, IDisposable
{
    private static readonly AsyncLocal<UnitOfWork?> Shared = new();

    private readonly SqlConnection _connection;
    private readonly UnitOfWork? _outer;
    private SqlTransaction? _transaction;
    private bool _committed;
    private bool _partFailed;

    private UnitOfWork(SqlConnection connection, SqlTransaction transaction)
    {
        _connection = connection;
        _transaction = transaction;
    }

    private UnitOfWork(UnitOfWork outer) : this(outer.Connection, outer.Transaction) => _outer = outer;

    public SqlConnection Connection => _connection;
    public SqlTransaction Transaction =>
        _transaction ?? throw new ObjectDisposedException(nameof(UnitOfWork));

    public static async Task<UnitOfWork> BeginAsync(IDbConnectionFactory factory, CancellationToken cancellationToken = default)
    {
        if (Shared.Value is { } outer) return new UnitOfWork(outer);
        var connection = await factory.CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        var transaction = connection.BeginTransaction();
        return new UnitOfWork(connection, transaction);
    }

    public static UnitOfWork Begin(IDbConnectionFactory factory)
    {
        if (Shared.Value is { } outer) return new UnitOfWork(outer);
        var connection = factory.CreateOpenConnection();
        var transaction = connection.BeginTransaction();
        return new UnitOfWork(connection, transaction);
    }

    /// <summary>Begins the one transaction that every repository write joins until it is disposed on the same thread.</summary>
    public static UnitOfWork BeginShared(IDbConnectionFactory factory)
    {
        if (Shared.Value is not null) throw new InvalidOperationException("A shared unit of work is already open.");
        var shared = Begin(factory);
        Shared.Value = shared;
        return shared;
    }

    public void Commit()
    {
        if (JoinedCommit()) return;
        Transaction.Commit();
        _committed = true;
        DisposeTransaction();
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (JoinedCommit()) return;
        await Transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        _committed = true;
        DisposeTransaction();
    }

    /// <summary>True when this one joined a shared unit of work, which then commits for it.</summary>
    private bool JoinedCommit()
    {
        if (_partFailed) throw new InvalidOperationException("A part of the document could not be saved.");
        if (_outer is null) return false;
        _committed = true;
        return true;
    }

    public void Dispose()
    {
        if (LeaveShared()) return;
        if (!_committed && _transaction is not null)
        {
            try { _transaction.Rollback(); } catch { /* ignore */ }
        }
        DisposeTransaction();
        _connection.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (LeaveShared()) return;
        if (!_committed && _transaction is not null)
        {
            try { await _transaction.RollbackAsync().ConfigureAwait(false); } catch { /* ignore */ }
        }
        DisposeTransaction();
        await _connection.DisposeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// A joined one leaves the connection open and marks the shared one failed when it did not commit. Returns true for it.
    /// </summary>
    private bool LeaveShared()
    {
        if (_outer is not null)
        {
            if (!_committed) _outer._partFailed = true;
            _transaction = null;
            return true;
        }
        if (ReferenceEquals(Shared.Value, this)) Shared.Value = null;
        return false;
    }

    private void DisposeTransaction()
    {
        _transaction?.Dispose();
        _transaction = null;
    }
}

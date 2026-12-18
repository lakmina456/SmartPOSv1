namespace SmartPOSv1.Infrastructure.Data.Repositories;

public interface ISettingsRepository
{
    Task<IReadOnlyDictionary<string, string>> LoadAllAsync(CancellationToken cancellationToken = default);
    Task UpsertAsync(string settingName, string? settingValue, string? userLoginId = null, CancellationToken cancellationToken = default);
    Task UpsertManyAsync(IEnumerable<KeyValuePair<string, string>> values, string? userLoginId = null, CancellationToken cancellationToken = default);
}

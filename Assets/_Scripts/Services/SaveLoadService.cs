using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using Data;

public class SaveLoadService : IService
{
    private const string SAVE_KEY = "game_save.json";

    private readonly IStorageService _storageService;
    private readonly SemaphoreSlim _saveLock = new(1, 1);

    public GameData Data { get; private set; } = new();
    public bool HasProgress => !string.IsNullOrEmpty(Data.Progress.LastReachedLevelName);

    public event Action OnLoaded;
    public event Action<Exception> OnSaveFailed;

    public SaveLoadService(IStorageService storageService)
    {
        _storageService = storageService;
    }

    public UniTask Initialize() => LoadAsync();

    public async UniTask SaveAsync()
    {
        await SaveLockedAsync(null, null, default, false);
    }

    public UniTask<bool> TrySaveAsync() => SaveLockedAsync(null, null, default, true);

    public UniTask<bool> TryCommitAsync(Func<bool> apply, Action rollback,
        CancellationToken cancellationToken = default)
    {
        return SaveLockedAsync(apply, rollback, cancellationToken, true);
    }

    public async UniTask LoadAsync()
    {
        await _saveLock.WaitAsync();
        try
        {
            Data = await _storageService.LoadAsync<GameData>(SAVE_KEY) ?? new GameData();
            Data.Progress ??= new ProgressData();
            Data.Settings ??= new SettingsData();
            Data.PowerUps ??= new PowerUpProgressData();
            Data.PowerUps.Levels ??= new Dictionary<string, int>();
            Data.WalletBalance = Math.Max(0, Data.WalletBalance);
            OnLoaded?.Invoke();
        }
        finally
        {
            _saveLock.Release();
        }
    }

    private async UniTask<bool> SaveLockedAsync(Func<bool> apply, Action rollback,
        CancellationToken cancellationToken, bool handleStorageFailure)
    {
        await _saveLock.WaitAsync(cancellationToken);
        bool isWriting = false;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (apply != null && !apply())
                return false;

            isWriting = true;
            await _storageService.SaveAsync(SAVE_KEY, Data);
            return true;
        }
        catch (Exception exception) when (isWriting)
        {
            rollback?.Invoke();
            if (!handleStorageFailure || !(exception is IOException || exception is UnauthorizedAccessException))
                throw;

            OnSaveFailed?.Invoke(exception);
            return false;
        }
        finally
        {
            _saveLock.Release();
        }
    }
}

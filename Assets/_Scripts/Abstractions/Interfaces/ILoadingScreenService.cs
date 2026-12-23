using System.Threading;
using Cysharp.Threading.Tasks;

namespace Abstractions.Interfaces
{
    public interface ILoadingScreenService : IService
    {
        UniTask ShowAsync(CancellationToken cancellationToken);
        UniTask HideAsync(CancellationToken cancellationToken);
    }
}

using System.Threading;
using Cysharp.Threading.Tasks;

namespace Abstractions.Interfaces
{
    public interface ISceneInitializer
    {
        UniTask InitializeSceneAsync(CancellationToken cancellationToken);
    }
}

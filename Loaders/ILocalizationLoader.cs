using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace DevKit.Localization
{
    public interface ILocalizationLoader : IDisposable
    {
        public void Init(ILocalizationCoordinator coordinator);
        public UniTask LoadTablesAsync(CancellationToken token = default);
        public void LoadTables();
    }
}
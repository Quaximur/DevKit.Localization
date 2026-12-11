using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.Localization.Tables;

namespace DevKit.Localization
{
    [Serializable]
    public abstract class BaseLocalizationLoader : ILocalizationLoader
    {
        protected LocalizationLoadingService _localizationLoadingService;

        protected abstract IReadOnlyList<TableReference> TableReferences { get; }
        
        public virtual void Init(ILocalizationCoordinator coordinator)
        {
            _localizationLoadingService = new LocalizationLoadingService();
            _localizationLoadingService.Init(coordinator, TableReferences);
        }

        public virtual UniTask LoadTablesAsync(CancellationToken token = default)
        {
            return _localizationLoadingService.LoadTablesAsync(token);
        }

        public virtual void LoadTables()
        {
            _localizationLoadingService.LoadTables();
        }

        public virtual void Dispose()
        {
            _localizationLoadingService?.Dispose();
        }
    }
}
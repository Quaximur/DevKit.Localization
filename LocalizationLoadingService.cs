using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace DevKit.Localization
{
    /// <summary>
    /// Loads and unloads table collections.
    /// </summary>
    public class LocalizationLoadingService : IDisposable
    {
        private ILocalizationCoordinator _coordinator;
        private IReadOnlyList<TableReference> _tableCollection;

        private Locale _locale;

        public void Init(ILocalizationCoordinator coordinator, IReadOnlyList<TableReference> tableCollection)
        {
            _coordinator = coordinator;
            _tableCollection = tableCollection;
            LocalizationSettings.SelectedLocaleChanged += ReloadTables;
        }

        public async UniTask LoadTablesAsync(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();

            _locale = LocalizationSettings.SelectedLocale;

            try
            {
                var count = _tableCollection.Count;
                var loadings = new UniTask[count];

                for (var i = 0; i < count; i++)
                    loadings[i] = _coordinator.AcquireTableAsync(_tableCollection[i], _locale);

                await UniTask.WhenAll(loadings).AttachExternalCancellation(token);
            }
            catch (OperationCanceledException)
            {
                Debug.LogError($"{nameof(LocalizationLoadingService)}: {nameof(LoadTablesAsync)} has been cancelled");
                throw;
            }
        }

        public void LoadTables()
        {
            _locale = LocalizationSettings.SelectedLocale;

            for (var i = 0; i < _tableCollection.Count; i++)
                _coordinator.AcquireTable(_tableCollection[i], _locale);
        }


        private void ReleaseTables()
        {
            foreach (var tableReference in _tableCollection)
                _coordinator.ReleaseTable(tableReference, _locale);
        }

        private void ReloadTables(Locale _)
        {
            ReleaseTables();
            LoadTablesAsync().Forget();
        }

        public void Dispose()
        {
            LocalizationSettings.SelectedLocaleChanged -= ReloadTables;
            ReleaseTables();
        }
    }
}
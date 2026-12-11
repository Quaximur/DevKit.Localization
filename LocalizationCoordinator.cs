using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace DevKit.Localization
{
    public class LocalizationCoordinator : ILocalizationCoordinator
    {
        private readonly Dictionary<(TableReference, Locale), int> _tablesAcquiringMap = new();
        private readonly HashSet<(TableReference, Locale)> _activeTables = new();

        public async UniTask AcquireTableAsync(TableReference tableReference, Locale locale)
        {
            var tableTuple = (tableReference, locale);
            if (_tablesAcquiringMap.TryGetValue(tableTuple, out var counter))
            {
                _tablesAcquiringMap[tableTuple] = counter + 1;
                if (_activeTables.Contains(tableTuple))
                    return;
            }
            else
            {
                _tablesAcquiringMap[tableTuple] = 1;
            }

            if (LocalizationSettings.StringDatabase.IsTableLoaded(tableReference, locale))
            {
                _activeTables.Add(tableTuple);
                return;
            }

            var handle = LocalizationSettings.StringDatabase.PreloadTables(tableReference, locale);
            handle.Completed += OnCompleted;

            await handle;


            void OnCompleted(AsyncOperationHandle x)
            {
                handle.Completed -= OnCompleted;
                if (_tablesAcquiringMap.ContainsKey(tableTuple))
                {
                    _activeTables.Add(tableTuple);
                }
                else
                {
                    LocalizationSettings.StringDatabase.ReleaseTable(tableReference, locale);
                    _activeTables.Remove(tableTuple);
                }
            }
        }

        public void AcquireTable(TableReference tableReference, Locale locale)
        {
            var tableTuple = (tableReference, locale);
            if (_tablesAcquiringMap.TryGetValue(tableTuple, out var counter))
            {
                _tablesAcquiringMap[tableTuple] = counter + 1;
                if (_activeTables.Contains(tableTuple))
                    return;
            }
            else
            {
                _tablesAcquiringMap[tableTuple] = 1;
            }

            if (LocalizationSettings.StringDatabase.IsTableLoaded(tableReference, locale))
            {
                _activeTables.Add(tableTuple);
                return;
            }

            LocalizationSettings.StringDatabase.PreloadTables(tableReference, locale).WaitForCompletion();

            if (_tablesAcquiringMap.ContainsKey(tableTuple))
            {
                _activeTables.Add(tableTuple);
            }
            else
            {
                LocalizationSettings.StringDatabase.ReleaseTable(tableReference, locale);
                _activeTables.Remove(tableTuple);
            }
        }

        public void ReleaseTable(TableReference tableReference, Locale locale)
        {
            var tableTuple = (tableReference, locale);
            if (_tablesAcquiringMap.TryGetValue(tableTuple, out var counter))
            {
                counter--;
                if (counter == 0)
                {
                    _tablesAcquiringMap.Remove(tableTuple);
                    if (_activeTables.Remove(tableTuple))
                        LocalizationSettings.StringDatabase.ReleaseTable(tableReference, locale);
                }
                else
                {
                    _tablesAcquiringMap[tableTuple] = counter;
                }
            }
            else
            {
                Debug.LogWarning($"{nameof(LocalizationCoordinator)}: {tableReference.TableCollectionName} {locale.Identifier.Code} is not acquired");
            }
        }
    }
}
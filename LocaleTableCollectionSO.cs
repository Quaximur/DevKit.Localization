using System;
using System.Collections.Generic;
using DevKit.Utils;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace DevKit.Localization
{
    [CreateAssetMenu(fileName = nameof(LocaleTableCollectionSO),
        menuName = "Scriptable Objects/" + nameof(LocaleTableCollectionSO))]
    public class LocaleTableCollectionSO : ScriptableObject, ILocaleTableCollection
    {
        public IReadOnlyList<TableReference> TableReferences => _tableReferences;

        [SerializeField, InspectorReadOnly]
        private InspectorReadonlyList<TableReference> _tableReferences;

#if UNITY_EDITOR
        [SerializeField] private UnityEditor.Localization.StringTableCollection[] _tables;

        private void OnValidate()
        {
            UpdateReferences();
        }

        private void OnEnable()
        {
            UpdateReferences();
        }
#endif

        public void UpdateReferences()
        {
#if UNITY_EDITOR
            if (_tables == null)
                return;

            _tableReferences.Clear();
            _tableReferences.Capacity = _tables.Length;

            foreach (var table in _tables)
            {
                if (table is not null)
                {
                    try
                    {
                        _tableReferences.Add(table.TableCollectionName);
                    }
                    catch (NullReferenceException)
                    {
                        // Restored asset may exist but not yet loaded, so we can get null reference exception 
                        // when trying to access its properties.
                        // Ok?
                    }
                    catch (Exception ex)
                    {
                        FLogger.LogError($"Failed to add table reference for {table.name}: {ex.Message}");
                    }
                }
                else
                {
                    FLogger.LogWarning($"Null table in {nameof(LocaleTableCollectionSO)}: {name}");
                }
            }
#endif
        }
    }
}
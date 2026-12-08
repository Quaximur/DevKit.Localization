using System;
using System.Collections.Generic;
using DevKit.Utils;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace DevKit.Localization
{
    [Serializable]
    public class LocaleTableCollection : ILocaleTableCollection
    {
        public IReadOnlyList<TableReference> TableReferences => _tableReferences;

        [SerializeField, InspectorReadOnly]
        private InspectorReadonlyList<TableReference> _tableReferences;

#if UNITY_EDITOR
        [SerializeField] protected UnityEditor.Localization.StringTableCollection[] _tables;
#endif

        public bool CheckReferences()
        {
            var isAllOk = true;
#if UNITY_EDITOR
            if (_tables == null)
            {
                isAllOk = false;
                return isAllOk;
            }

            _tableReferences.Clear();
            _tableReferences.Capacity = _tables.Length;

            foreach (var table in _tables)
            {
                if (table != null)
                {
                    _tableReferences.Add(table.TableCollectionName);
                }
                else
                {
                    isAllOk = false;
                    FLogger.LogWarning($"Null table in {nameof(LocaleTableCollection)}");
                }
            }
#endif
            return isAllOk;
        }
    }
}
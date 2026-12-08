using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace DevKit.Localization
{
    /// <summary>
    /// Tables from SO with Unity OnValidate.
    /// Create a ScriptableObject LocaleTableCollectionSO for it.
    /// </summary>
    [Serializable]
    public class ConfigLocalization : BaseLocalizationLoader
    {
        [field: SerializeField] private LocaleTableCollectionSO _tableCollectionSO;

        protected override IReadOnlyList<TableReference> TableReferences => _tableCollectionSO.TableReferences;
    }
}
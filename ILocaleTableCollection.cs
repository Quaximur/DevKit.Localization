using System.Collections.Generic;
using UnityEngine.Localization.Tables;

namespace DevKit.Localization
{
    public interface ILocaleTableCollection
    {
        public IReadOnlyList<TableReference> TableReferences { get; }
    }
}
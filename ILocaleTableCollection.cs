using System.Collections.Generic;
using UnityEngine.Localization.Tables;

namespace DevKit.Localization
{
    public interface ILocaleTableCollection
    {
        IReadOnlyList<TableReference> TableReferences { get; }
    }
}
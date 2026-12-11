using Cysharp.Threading.Tasks;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace DevKit.Localization
{
    public interface ILocalizationCoordinator
    {
        public UniTask AcquireTableAsync(TableReference tableReference, Locale locale);
        public void AcquireTable(TableReference tableReference, Locale locale);
        public void ReleaseTable(TableReference tableReference, Locale locale);
    }
}
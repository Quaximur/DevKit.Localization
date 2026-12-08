#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Localization;

namespace DevKit.Localization.Editor
{
    [InitializeOnLoad]
    internal static class LocaleTableCollectionEventsWatcher
    {
        static LocaleTableCollectionEventsWatcher() 
        {
            LocalizationEditorSettings.EditorEvents.CollectionRemoved += OnCollectionRemoved;
            LocalizationEditorSettings.EditorEvents.CollectionAdded += OnCollectionAdded;
            LocalizationEditorSettings.EditorEvents.CollectionModified += OnCollectionModified;
        }

        private static void OnCollectionRemoved(LocalizationTableCollection collection)
        {
            EditorApplication.delayCall += () => RefreshAllCollections();
        }

        private static void OnCollectionAdded(LocalizationTableCollection collection)
        {
            EditorApplication.delayCall += () => RefreshAllCollections();
        }

        private static void OnCollectionModified(object sender, LocalizationTableCollection collection)
        {
            EditorApplication.delayCall += () => RefreshAllCollections();
        }

        public static void RefreshAllCollections()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            var guids = AssetDatabase.FindAssets($"t:{nameof(LocaleTableCollectionSO)}");

            for (var i = 0; i < guids.Length; i++)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                var target = AssetDatabase.LoadAssetAtPath<LocaleTableCollectionSO>(assetPath);

                if (target == null)
                    continue;

                target.UpdateReferences();
                EditorUtility.SetDirty(target);
            }
        }
    }
}
#endif
using TMPro;
using UnityEngine.UIElements;

namespace DevKit.Localization
{
    public interface ILocalizer
    {
        public void Localize(TextElement textElement, string table, string entry = null);
        public void Localize(Label label, string table, string entry = null);
        public void Localize(Button button, string table, string entry = null);
        public void Localize(Tab tab, string table, string entry = null);
        public void Localize(DropdownField dropdown, string table, string entry = null);
        public void Localize(TMP_Text tmpText, string table, string entry = null);
    }
}
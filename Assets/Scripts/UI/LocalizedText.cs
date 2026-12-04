using PinchDrop.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PinchDrop.UI
{
    [RequireComponent(typeof(Text))]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string chinese;
        [SerializeField] private string english;
        [SerializeField] private AppLanguage language = AppLanguage.Chinese;
        private Text _text;

        private void Awake() { _text = GetComponent<Text>(); Refresh(); }
        public void SetLanguage(AppLanguage next) { language = next; Refresh(); }
        private void Refresh() { if (_text != null) _text.text = language.Text(chinese, english); }
    }
}

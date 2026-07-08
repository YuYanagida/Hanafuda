using R3;
using UnityEngine;
using UnityEngine.UI;
using ZLinq;

namespace Hanafuda.Title
{
    public class TitleSceneView : MonoBehaviour
    {
        [SerializeField] private Button _playGameButton;
        [SerializeField] private Button _settingButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Image _settingPannel;
        [SerializeField] private Toggle[] _toggles;
        [SerializeField] private Toggle[] _firstPlayerToggles;

        public Observable<Unit> PlayButtonRX => _playGameButton.OnClickAsObservable();
        public Observable<Unit> SettingRX => _settingButton.OnClickAsObservable();
        public Observable<Unit> CloseRX => _closeButton.OnClickAsObservable();
        public Observable<bool>[] Toggles => _toggles.AsValueEnumerable().Select(toggle => toggle.OnValueChangedAsObservable().Where(isOn => isOn == true)).ToArray();
        public Observable<bool>[] FirstPlayerToggles => _firstPlayerToggles.AsValueEnumerable().Select(toggle => toggle.OnValueChangedAsObservable().Where(isOn => isOn == true)).ToArray();

        private void Start()
        {

        }

        public void SettingPanelActive(bool active)
        {
            _settingPannel.gameObject.SetActive(active);
        }
    }
}
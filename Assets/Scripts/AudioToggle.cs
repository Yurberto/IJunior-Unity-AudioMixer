using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class AudioToggle : MonoBehaviour
{
    [SerializeField] AudioMixerGroup _group;

    private Toggle _toggle;

    private float _volume;
    private float _previosVolume;

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        _toggle.onValueChanged.AddListener(Toggle);
    }

    private void OnDisable()
    {
        _toggle.onValueChanged.RemoveListener(Toggle);
    }

    private void Start()
    {
        _volume = AudioMixerData.MaxVolume;
        _toggle.isOn = true;
    }

    private void Toggle(bool isOn)
    {
        _volume = _previosVolume;
        _group.audioMixer.GetFloat(_group.name, out _previosVolume);

        _group.audioMixer.SetFloat(_group.name, isOn ? _volume : AudioMixerData.MinVolume);
    }
}

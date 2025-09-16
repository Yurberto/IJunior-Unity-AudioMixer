using UnityEngine;
using UnityEngine.Audio;

public class AudioToggle : MonoBehaviour
{
    [SerializeField] AudioMixerGroup _group;

    private bool _isOn;
    private float _volume;
    private float _previosVolume;

    private void Start()
    {
        _volume = AudioMixerData.MaxVolume;
        _isOn = false;
    }

    public void Toggle()
    {
        _volume = _previosVolume;
        _group.audioMixer.GetFloat(_group.name, out _previosVolume);

        _group.audioMixer.SetFloat(_group.name, _isOn ? _volume : AudioMixerData.MinVolume);
        _isOn = !(_isOn);
    }
}

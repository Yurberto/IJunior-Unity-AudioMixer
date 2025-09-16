using UnityEngine;
using UnityEngine.Audio;

public class AudioToggle : MonoBehaviour
{
    [SerializeField] AudioMixer _mixer;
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
        _mixer.GetFloat(_group.name, out _previosVolume);

        _mixer.SetFloat(_group.name, _isOn ? _volume : AudioMixerData.MinVolume);
        _isOn = !(_isOn);
    }
}

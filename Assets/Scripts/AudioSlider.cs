using UnityEngine;
using UnityEngine.Audio;

public class AudioSlider : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup _audioMixerGroup;

    public void SetVolume(float volume)
    {
        _audioMixerGroup.audioMixer.SetFloat(_audioMixerGroup.name, AudioMixerData.LinearToDecibel(volume));
    }
}

using UnityEngine;

public static class AudioMixerData 
{
    public const float MaxVolume = 0f;
    public const float MinVolume = -80f;

    public static float LinearToDecibel(float volume)
    {
        return volume <= 0 ? MinVolume : Mathf.Log10(volume) * 20;
    }
}

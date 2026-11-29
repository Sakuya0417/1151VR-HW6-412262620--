using UnityEngine;

/// <summary>
/// 以程式合成音效（不需要任何音檔）：
/// Apple = 清脆的兩音「叮」；Bomb = 雜訊 + 低頻下滑的「轟」。
/// </summary>
public static class SoundFx
{
    const int SampleRate = 44100;

    static AudioClip apple;
    static AudioClip bomb;

    public static AudioClip Apple
    {
        get { if (apple == null) apple = MakeApple(); return apple; }
    }

    public static AudioClip Bomb
    {
        get { if (bomb == null) bomb = MakeBomb(); return bomb; }
    }

    static AudioClip MakeApple()
    {
        float duration = 0.35f;
        int n = (int)(SampleRate * duration);
        float[] data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float freq = t < 0.07f ? 880f : 1318f;           // 兩個音，向上跳
            float env = Mathf.Exp(-t * 9f);
            float wave = Mathf.Sin(2f * Mathf.PI * freq * t)
                       + 0.3f * Mathf.Sin(4f * Mathf.PI * freq * t);
            data[i] = wave * env * 0.35f;
        }
        var clip = AudioClip.Create("AppleDing", n, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip MakeBomb()
    {
        float duration = 0.7f;
        int n = (int)(SampleRate * duration);
        float[] data = new float[n];
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            float freq = Mathf.Lerp(110f, 35f, t / duration);   // 低頻下滑
            phase += 2f * Mathf.PI * freq / SampleRate;
            float low = Mathf.Sin(phase) * Mathf.Exp(-t * 4.5f);
            float noise = (Random.value * 2f - 1f) * Mathf.Exp(-t * 9f);
            data[i] = Mathf.Clamp(low * 0.9f + noise * 0.6f, -1f, 1f) * 0.8f;
        }
        var clip = AudioClip.Create("BombBoom", n, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}

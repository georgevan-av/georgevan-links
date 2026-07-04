// Infinite Worlds - Efeitos sonoros procedurais (tons gerados em código).
// Zero assets de áudio = build leve. Substituir por clipes reais antes do lançamento.
using UnityEngine;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Core
{
    public static class Sfx
    {
        static AudioSource _src;
        static AudioClip _click, _coin, _jump, _hit, _win, _open, _error;

        static AudioSource Src
        {
            get
            {
                if (_src == null)
                {
                    var go = new GameObject("[Sfx]");
                    Object.DontDestroyOnLoad(go);
                    _src = go.AddComponent<AudioSource>();
                    _src.playOnAwake = false;
                }
                return _src;
            }
        }

        /// <summary>Gera um tom senoidal curto com decaimento (bipe amigável).</summary>
        static AudioClip MakeTone(float freq, float duration)
        {
            int rate = 22050;
            int samples = Mathf.Max(1, (int)(rate * duration));
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / rate;
                float decay = 1f - (float)i / samples;
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * decay * 0.5f;
            }
            var clip = AudioClip.Create("tone_" + freq, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static void Play(ref AudioClip clip, float freq, float dur, float pitch = 1f)
        {
            if (clip == null) clip = MakeTone(freq, dur);
            Src.pitch = pitch;
            Src.PlayOneShot(clip, SaveSystem.Data.sfxVolume);
        }

        public static void Click() => Play(ref _click, 880f, 0.06f);
        public static void Coin() => Play(ref _coin, 1320f, 0.09f, Random.Range(0.95f, 1.1f));
        public static void Jump() => Play(ref _jump, 520f, 0.10f);
        public static void Hit() => Play(ref _hit, 180f, 0.15f);
        public static void Win() => Play(ref _win, 660f, 0.5f);
        public static void Open() => Play(ref _open, 440f, 0.2f);
        public static void Error() => Play(ref _error, 220f, 0.2f);
    }
}

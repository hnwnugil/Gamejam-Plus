using UnityEngine;
using UnityEngine.Audio;

namespace WarungMadura.Audio
{
    /// <summary>
    /// Pusat pemutar audio. Menyediakan kolam AudioSource untuk SFX supaya beberapa suara bisa
    /// tumpang tindih, semuanya dialirkan ke grup SFX di MIX_Main.
    /// AudioManager tidak mendengar event gameplay; komponen pendengar (mis. GameplaySfx) yang
    /// memanggil PlaySfx.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioMixerGroup _sfxGroup;
        [SerializeField, Range(1, 16)] private int _sfxVoices = 6;

        private AudioSource[] _pool;
        private int _next;

        private void Awake()
        {
            _pool = new AudioSource[_sfxVoices];
            for (int i = 0; i < _sfxVoices; i++)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.outputAudioMixerGroup = _sfxGroup;
                src.spatialBlend = 0f;   // 2D: tidak bergantung posisi
                _pool[i] = src;
            }
        }

        /// <summary>Putar SFX sekali. Clip kosong = diam (aset boleh menyusul).</summary>
        public void PlaySfx(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (clip == null || _pool == null) return;
            var src = _pool[_next];
            _next = (_next + 1) % _pool.Length;   // bergiliran, suara lama di slot ini diganti
            src.clip = clip;
            src.volume = volume;
            src.pitch = pitch;
            src.Play();
        }
    }
}
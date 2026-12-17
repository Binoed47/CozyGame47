using UnityEngine;
using UnityEngine.Audio;

public class AudioController : MonoBehaviour
{
    [SerializeField] private CarWash carWash;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string masterVolumeParam = "MasterVolume";
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioClip spongeClip;
    [SerializeField] private AudioClip waterClip;
    [SerializeField] private AudioClip microfiberClip;
    [SerializeField] private AudioClip uiClickClip;
    [SerializeField] private AudioClip completeClip;
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;

    private bool scrubbing;
    private WashTool activeTool;

    private void OnEnable()
    {
        carWash.OnToolChanged += HandleToolChanged;
        carWash.OnWashCompleted += PlayComplete;
    }

    private void OnDisable()
    {
        SetScrubbing(false, activeTool);
        carWash.OnToolChanged -= HandleToolChanged;
        carWash.OnWashCompleted -= PlayComplete;
    }

    public void SetMasterVolume(float value)
    {
        float clamped = Mathf.Clamp(value, 0.0001f, 1f);
        AudioListener.volume = value <= 0.001f ? 0f : clamped;

        if (audioMixer != null)
            audioMixer.SetFloat(masterVolumeParam, Mathf.Log10(clamped) * 20f);
    }

    public void SetScrubbing(bool active, WashTool tool)
    {
        if (!active)
        {
            if (scrubbing)
            {
                scrubbing = false;
                sfxSource.Stop();
            }
            return;
        }

        AudioClip clip = GetToolClip(tool);
        if (clip == null || (scrubbing && activeTool == tool && sfxSource.isPlaying))
            return;

        scrubbing = true;
        activeTool = tool;
        sfxSource.clip = clip;
        sfxSource.loop = true;
        sfxSource.pitch = Random.Range(minPitch, maxPitch);
        sfxSource.Play();
    }

    private void HandleToolChanged(WashTool tool)
    {
        if (scrubbing)
            SetScrubbing(false, activeTool);

        if (uiSource != null && uiClickClip != null)
        {
            uiSource.pitch = Random.Range(minPitch, maxPitch);
            uiSource.PlayOneShot(uiClickClip);
        }
    }

    private void PlayComplete()
    {
        SetScrubbing(false, activeTool);

        if (completeClip == null)
            return;

        sfxSource.pitch = 1f;
        sfxSource.PlayOneShot(completeClip);
    }

    private AudioClip GetToolClip(WashTool tool)
    {
        switch (tool)
        {
            case WashTool.Sponge: return spongeClip;
            case WashTool.Water: return waterClip;
            default: return microfiberClip;
        }
    }
}

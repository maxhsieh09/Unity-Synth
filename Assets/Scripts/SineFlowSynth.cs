using UnityEngine;

public class SineFlowSynth : MonoBehaviour, IFlowSynthesizer
{
    [Range(0f, 0.5f)]
    public float volume = 0.2f;

    float sampleRate;
    const float TAU = Mathf.PI * 2f;
    
    float phase = 0f;
    InterpolatedFloat frequency = new();
    InterpolatedFloat amplitude = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sampleRate = AudioSettings.outputSampleRate;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnAudioFilterRead(float[] data, int channels)
    {
        for (int i = 0; i < data.Length; i += channels)
        {
            float value = Mathf.Sin(phase) * amplitude.Get() * volume;
            value = Mathf.Clamp(value, -1f, 1f);

            phase = (phase + frequency.Get() * TAU / sampleRate) % TAU;

            for (int c = 0; c < channels; c++)
            {
                data[i + c] += value;
            }
        }
    }

    public void SetState(float frequency, float velocity)
    {
        this.frequency.Set(frequency);
        amplitude.Set(velocity);
    }
}

using System.Collections.Generic;
using UnityEngine;

public class BowedStringSynth : MonoBehaviour, IFlowSynthesizer
{
    [Range(0f, 0.5f)]
    public float volume = 0.2f;
    [Range(1000f, 10000f)]
    public float cutoffFrequency = 4000f;

    float sampleRate;
    //const float TAU = Mathf.PI * 2f;
    
    float phase = 0f;
    InterpolatedFloat frequency = new();
    InterpolatedFloat amplitude = new();
    List<IAudioFilter> bodyFilters = new()
    {
        new SpringMassResonator(280f, 1/10f, SpringMassResonator.FilterType.BandPass),
        new SpringMassResonator(450f, 1/30f, SpringMassResonator.FilterType.BandPass),
        new SpringMassResonator(530f, 1/30f, SpringMassResonator.FilterType.BandPass),
        new SpringMassResonator(1000f, 1/20f, SpringMassResonator.FilterType.BandPass),
        new SpringMassResonator(3000f, 1/2f, SpringMassResonator.FilterType.BandPass)
    };
    List<float> bodyFilterGains = new() {0.2f, 0.7f, 0.9f, 0.5f, 0.15f};
    SpringMassResonator lowPassFilter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sampleRate = AudioSettings.outputSampleRate;
        lowPassFilter = new(cutoffFrequency, 1f, SpringMassResonator.FilterType.LowPass);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnAudioFilterRead(float[] data, int channels)
    {
        for (int i = 0; i < data.Length; i += channels)
        {
            float value = (phase - 0.5f) * 2f * amplitude.Get() * volume;

            float filteredValue = 0f;
            for (int j = 0; j < bodyFilters.Count; ++j)
            {
                filteredValue += bodyFilters[j].Process(value) * bodyFilterGains[j];
            }
            filteredValue = lowPassFilter.Process(filteredValue);

            filteredValue = Mathf.Clamp(filteredValue, -1f, 1f);

            phase = (phase + frequency.Get() / sampleRate) % 1f;

            for (int c = 0; c < channels; c++)
            {
                data[i + c] += filteredValue;
            }
        }
    }

    public void SetState(float frequency, float velocity)
    {
        this.frequency.Set(frequency);
        amplitude.Set(velocity);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SineSynth : MonoBehaviour, IPolyphonicSynthesizer
{
    [Range(0f, 0.5f)]
    public float amplitude = 0.2f;

    float sampleRate;
    float[] sinP = new float[128];
    float[] cosP = new float[128];
    float[] sinSteps = new float[128];
    float[] cosSteps = new float[128];

    bool[] pressedNotes = new bool[128];

    // Start is called before the first frame update
    void Start()
    {
        sampleRate = AudioSettings.outputSampleRate;

        for (int i = 0; i < 128; i++)
        {
            cosP[i] = 1f;
            float phaseIncrement = Utils.NoteToFrequency(i) * Mathf.PI * 2 / sampleRate;
            sinSteps[i] = Mathf.Sin(phaseIncrement);
            cosSteps[i] = Mathf.Cos(phaseIncrement);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnAudioFilterRead(float[] data, int channels)
    {
        for (int i = 0; i < data.Length; i += channels)
        {
            float value = 0f;

            for (int j = 0; j < 128; j++)
            {
                if (pressedNotes[j])
                {
                    value += sinP[j];
                    float newCos = cosP[j] * cosSteps[j] - sinP[j] * sinSteps[j];
                    float newSin = sinP[j] * cosSteps[j] + cosP[j] * sinSteps[j];
                    cosP[j] = newCos;
                    sinP[j] = newSin;
                }
            }
            for (int c = 0; c < channels; c++)
            {
                data[i + c] += Mathf.Clamp(value * amplitude, -1f, 1f);
            }
        }
    }

    public void TriggerNote(int note)
    {
        sinP[note] = 0f;
        cosP[note] = 1f;
        pressedNotes[note] = true;
    }

    public void ReleaseNote(int note)
    {
        pressedNotes[note] = false;
    }
}

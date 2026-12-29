using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class FlowController : MonoBehaviour, IPolyphonicSynthesizer
{
    public GameObject synthObject;
    public float velocityScale = 0.1f;
    public float mouseSmoothing = 0.1f;
    public float keyDownTransitionTime = 0.1f;
    public float keyUpTransitionTime = 0.01f;
    IFlowSynthesizer synth;

    List<int> pressedNotes = new();
    float frequency = 440f;
    float targetFreq = 440f;
    float freqTransitionTime = 0f;
    float smoothedVelocity = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        synth = synthObject.GetComponent<IFlowSynthesizer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (freqTransitionTime > Time.deltaTime)
        {
            frequency = Mathf.Lerp(frequency, targetFreq, Time.deltaTime / freqTransitionTime);
        }
        else
        {
            frequency = targetFreq;
        }

        float velocity = Mouse.current.delta.ReadValue().magnitude * velocityScale / Time.deltaTime;
        if (pressedNotes.Count == 0)
        {
            velocity = 0;
        }
        
        if (mouseSmoothing > Time.deltaTime)
        {
            smoothedVelocity = Mathf.Lerp(smoothedVelocity, velocity, Time.deltaTime / mouseSmoothing);
        }
        synth.SetState(frequency, smoothedVelocity / (smoothedVelocity + 1));
    }

    public void TriggerNote(int note)
    {
        if (pressedNotes.Count == 0)
        {
            freqTransitionTime = 0f;
        }
        else
        {
            freqTransitionTime = keyDownTransitionTime;
        }

        pressedNotes.Add(note);
        targetFreq = Utils.NoteToFrequency(note);
    }

    public void ReleaseNote(int note)
    {
        pressedNotes.Remove(note);
        if (pressedNotes.Count > 0)
        {
            targetFreq = Utils.NoteToFrequency(pressedNotes.Last());
        }

        freqTransitionTime = keyUpTransitionTime;
    }
}

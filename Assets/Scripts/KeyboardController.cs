using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class KeyboardController : MonoBehaviour
{
    public GameObject synthObject;
    [SerializeField, Range(48, 72)]
    int referenceNote = 60;

    KeyCode[] upperKeys;
    KeyCode[] lowerKeys;

    IPolyphonicSynthesizer synth;

    int[] pressedNoteCounts = new int[128];

    // Start is called before the first frame update
    void Start()
    {
        synth = synthObject.GetComponent<IPolyphonicSynthesizer>();

        string upperKeyNames = "q2w3er5t6y7ui9o0p[=]";
        string lowerKeyNames = "zsxdcvgbhnjm,l.;/";

        upperKeys = upperKeyNames.ToCharArray().Select(c => (KeyCode)c).ToArray();
        lowerKeys = lowerKeyNames.ToCharArray().Select(c => (KeyCode)c).ToArray();
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < lowerKeys.Length; i++)
        {
            int note = referenceNote + i;
            if (Input.GetKeyDown(lowerKeys[i]))
            {
                if (pressedNoteCounts[note] == 0)
                {
                    synth.TriggerNote(note);
                }
                pressedNoteCounts[note]++;
            }
            if (Input.GetKeyUp(lowerKeys[i]))
            {
                pressedNoteCounts[note]--;
                if (pressedNoteCounts[note] == 0)
                {
                    synth.ReleaseNote(note);
                }
            }
        }

        for (int i = 0; i < upperKeys.Length; i++)
        {
            int note = referenceNote + 12 + i;
            if (Input.GetKeyDown(upperKeys[i]))
            {
                if (pressedNoteCounts[note] == 0)
                {
                    synth.TriggerNote(note);
                }
                pressedNoteCounts[note]++;
            }
            if (Input.GetKeyUp(upperKeys[i]))
            {
                pressedNoteCounts[note]--;
                if (pressedNoteCounts[note] == 0)
                {
                    synth.ReleaseNote(note);
                }
            }
        }
    }
}

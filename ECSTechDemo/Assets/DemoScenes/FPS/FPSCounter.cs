using System;
using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    private float[] _times = new float[30];
    private int _index = 0;
    private void Update()
    {
        _times[_index] = Time.unscaledTime;
        var nextIndex = (_index + 1) % 30;

        // Next index is also the oldest.
        var fps = 30f / (_times[_index] - _times[nextIndex]);
        _text.text = $"{fps:0} FPS";
        _index = nextIndex;
    }
}

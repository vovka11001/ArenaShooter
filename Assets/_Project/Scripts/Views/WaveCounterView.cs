using TMPro;
using UnityEngine;

public class WaveCounterView : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    public void Show(int waveNumber, int totalWaves)
    {
        _text.text = $"{waveNumber}/{totalWaves}";
    }
}
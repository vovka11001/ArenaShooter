using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarView : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _valueText;

    public void SetHealth(int current, int max)
    {
        _fill.fillAmount = (float)current / max;
        _valueText.text = $"{current}/{max}";
    }
}
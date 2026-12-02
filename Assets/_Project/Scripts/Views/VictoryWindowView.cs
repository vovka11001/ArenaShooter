using R3;
using UnityEngine;
using UnityEngine.UI;

public class VictoryWindowView : MonoBehaviour
{
    [SerializeField] private Button _restartButton;
    
    public Observable<Unit> RestartClicked => _restartButton.OnClickAsObservable();

    public void Show()
    {
        gameObject.SetActive(true);
    }
}
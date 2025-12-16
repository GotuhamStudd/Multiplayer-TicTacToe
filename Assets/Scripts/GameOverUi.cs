
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUi : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Button  rematchButton;
    [SerializeField] private Color winColor;
    [SerializeField] private Color tieColor;
    [SerializeField] private Color loseColor;

    private void Awake()
    {
        rematchButton.onClick.AddListener(() =>
        {
            GameManager.Instance.RematchRpc();
        });
    }

    private void Start()
    {
        GameManager.Instance.OnGameWin += HandleGameWin;
        GameManager.Instance.OnRematch += HandleRematch;
        GameManager.Instance.OnGameTied+= HandleGameTied;
        Show(false);
    }

    private void Show(bool show)
    {
        gameObject.SetActive(show);
    }

    private void HandleGameWin(GameManager.GameWinEventArgs args)
    {
        Debug.Log("Handled win");
        if(args.winPlayerType == GameManager.Instance.GetLocalPlayerType())
        {
            resultText.SetText("YOU WIN");
            resultText.color = winColor;
        }
        else
        {
            resultText.SetText("YOU LOSE");
            resultText.color = loseColor;
        }
        Show(true);
    }

    private void HandleGameTied()
    {
        resultText.SetText("TIE");
        resultText.color = tieColor;
        Show(true);
    }

    private void HandleRematch()
    {
        Show(false);
    }

}

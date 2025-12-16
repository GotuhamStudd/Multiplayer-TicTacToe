

using UnityEngine;

public class Cell : MonoBehaviour
{
    [SerializeField] private int x;
    [SerializeField] private int y;

    private bool enableClick =false;

    private void Start()
    {
        GameManager.Instance.OnGameStarted+=HandleGameStart;
    }
    void OnMouseDown()
    {
        if (enableClick == false)
        {
            return;
        }
        GameManager.Instance.ClickedOnCellRpc(x,y,GameManager.Instance.GetLocalPlayerType());   
    }

    private void HandleGameStart()
    {
        Debug.Log("enabled click");
        enableClick=true;
    }


    private void OnDisable()
    {
        GameManager.Instance.OnGameStarted+=HandleGameStart;
    }
}

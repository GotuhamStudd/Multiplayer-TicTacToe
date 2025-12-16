
using UnityEngine;

public class PlayerUi : MonoBehaviour
{
    [SerializeField] private GameObject crossArrowGameObject;
    [SerializeField] private GameObject circelArrowGameObject;
    [SerializeField] private GameObject crossYouTextGameObject;
    [SerializeField] private GameObject circleYouTextGameObject;


    private void Awake()
    {
        crossArrowGameObject.SetActive(false);
        circelArrowGameObject.SetActive(false);
        crossYouTextGameObject.SetActive(false);
        circleYouTextGameObject.SetActive(false);
        
    }

    private void Start()
    {
        GameManager.Instance.OnGameStarted += HandleGameStarted;
        GameManager.Instance.onCurrentPlayablePlayerTypeChanged += UpdateArrow;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnGameStarted-= HandleGameStarted;
        GameManager.Instance.onCurrentPlayablePlayerTypeChanged -= UpdateArrow;
    }

    private void HandleGameStarted()
    {
        if(GameManager.Instance.GetLocalPlayerType() == GameManager.PlayerType.Cross)
        {
            crossYouTextGameObject.SetActive(true);
            circleYouTextGameObject.SetActive(false);
        }
        else
        {
            crossYouTextGameObject.SetActive(false);
            circleYouTextGameObject.SetActive(true);
        }
        UpdateArrow();
        
    }
    
    private void UpdateArrow()
    {
        if(GameManager.Instance.GetCurrentPlayerType() == GameManager.PlayerType.Cross)
        {
            crossArrowGameObject.SetActive(true);
            circelArrowGameObject.SetActive(false);
        }
        else
        {
            crossArrowGameObject.SetActive(false);
            circelArrowGameObject.SetActive(true);
        }
    }
}

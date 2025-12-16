

using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class GameVisualManager : NetworkBehaviour
{
    [SerializeField] private float gridSize = 3;
    [SerializeField] Transform XPrefab;
    [SerializeField] Transform OPrefab;
    [SerializeField] Transform winLinePrefab;

    private List<GameObject> visualObjects = new List<GameObject>();
 
    private void Start()
    {
        GameManager.Instance.OnClickedOnCell += HandleGridClick;
        GameManager.Instance.OnGameWin += HandleWin;
        GameManager.Instance.OnRematch += HandleRematch;
    }

    private void HandleRematch()
    {
        if (NetworkManager.Singleton.IsServer == false)
        {
            return;
        }
        foreach(var obj in visualObjects)
        {
            Destroy(obj);
        }
        visualObjects.Clear();
    }

    private void HandleWin(GameManager.GameWinEventArgs args)
    {
        if (NetworkManager.Singleton.IsServer == false)
        {
            return;
        }
        float eulerZ=0f;
        switch (args.line.lineOrientation)
        {
            default:
            case GameManager.LineOrientation.Horizontal:
                eulerZ=0;
                break;

            case GameManager.LineOrientation.Vertical:
                eulerZ=90;
                break;

            case GameManager.LineOrientation.DiagonalA:
                eulerZ=45;
                break;

            case GameManager.LineOrientation.DiagonalB:
                eulerZ=-45;
                break;
        }

        Transform lineCompleteTransform = Instantiate(winLinePrefab,GetCellWorldPos(args.line.centerGridPos.x,args.line.centerGridPos.y),Quaternion.Euler(0,0,eulerZ));
        lineCompleteTransform.GetComponent<NetworkObject>().Spawn(true);
        visualObjects.Add(lineCompleteTransform.gameObject);
    }

    void OnDisable()
    {
        GameManager.Instance.OnClickedOnCell -= HandleGridClick;
        GameManager.Instance.OnGameWin -= HandleWin;
        GameManager.Instance.OnRematch -= HandleRematch;
    }

    private void HandleGridClick(GameManager.CellClickedEventArgs args)
    {
        SpawnObjectRpc(args.x,args.y,args.playerType);
    }

    [Rpc(SendTo.Server)]
    private void SpawnObjectRpc(int x,int y,GameManager.PlayerType playerType)
    {
        Transform prefab;

        switch (playerType)
        {
            default:
            case GameManager.PlayerType.Cross:
                prefab = XPrefab;
                break;
            case GameManager.PlayerType.Circle:
                prefab = OPrefab;
                break;
        }

        Transform spawnedCrossTransform = Instantiate(prefab,GetCellWorldPos(x,y),Quaternion.identity);
        spawnedCrossTransform.GetComponent<NetworkObject>().Spawn(true);
        visualObjects.Add(spawnedCrossTransform.gameObject);
    }

    private Vector3 GetCellWorldPos(int x , int y)
    {
        return new Vector3(-gridSize + gridSize *x, -gridSize + gridSize *y);
    }


}

using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine; 


public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set;}
    public event Action<CellClickedEventArgs> OnClickedOnCell;
    public event Action OnGameStarted;
    public event Action onCurrentPlayablePlayerTypeChanged;
    public event Action<GameWinEventArgs> OnGameWin;
    public event Action OnGameTied;
    public event Action OnRematch;
    private PlayerType localPlayerType;
    private NetworkVariable<PlayerType> currentPlayablePlayerType =  new NetworkVariable<PlayerType>();
    private PlayerType[,] playerTypeArray = new PlayerType[3,3];
    private List<Line> lineList;

    public struct Line
    {
        public List<Vector2Int> linePoints;
        public Vector2Int centerGridPos;

        public LineOrientation lineOrientation;
    }

    public enum PlayerType
    {
        None,
        Cross,
        Circle
    }

    public enum LineOrientation
    {
        Horizontal,
        Vertical,
        DiagonalA,
        DiagonalB
    }

    public class CellClickedEventArgs
    {
        public int x;
        public int y;
        public PlayerType  playerType;
    }

    public class GameWinEventArgs
    {
        public Line line;
        public PlayerType winPlayerType;
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        Instance = this;

        lineList = new List<Line>
        {
            //Horizontal
            new Line
            {
                linePoints = new List<Vector2Int>{new Vector2Int(0,0),new Vector2Int(1,0),new Vector2Int(2,0)},
                centerGridPos = new Vector2Int(1,0),
                lineOrientation = LineOrientation.Horizontal
            },
            new Line
            {
                linePoints = new List<Vector2Int>{new Vector2Int(0,1),new Vector2Int(1,1),new Vector2Int(2,1)},
                centerGridPos = new Vector2Int(1,1),
                lineOrientation = LineOrientation.Horizontal
            },
            new Line
            {
                linePoints = new List<Vector2Int>{new Vector2Int(0,2),new Vector2Int(1,2),new Vector2Int(2,2)},
                centerGridPos = new Vector2Int(1,2),
                lineOrientation = LineOrientation.Horizontal
            },

            //Vetical
            new Line
            {
                linePoints = new List<Vector2Int>{new Vector2Int(0,0),new Vector2Int(0,1),new Vector2Int(0,2)},
                centerGridPos = new Vector2Int(0,1),
                lineOrientation = LineOrientation.Vertical
            },
            new Line
            {
                linePoints = new List<Vector2Int>{new Vector2Int(1,0),new Vector2Int(1,1),new Vector2Int(1,2)},
                centerGridPos = new Vector2Int(1,1),
                lineOrientation = LineOrientation.Vertical
            },
            new Line
            {
                linePoints = new List<Vector2Int>{new Vector2Int(2,0),new Vector2Int(2,1),new Vector2Int(2,2)},
                centerGridPos = new Vector2Int(2,1),
                lineOrientation = LineOrientation.Vertical
            },

            //diagonal

            new Line
            {
                linePoints = new List<Vector2Int>{new Vector2Int(0,0),new Vector2Int(1,1),new Vector2Int(2,2)},
                centerGridPos = new Vector2Int(1,1),
                lineOrientation = LineOrientation.DiagonalA
            },
            new Line
            {
                linePoints = new List<Vector2Int>{new Vector2Int(0,2),new Vector2Int(1,1),new Vector2Int(2,0)},
                centerGridPos = new Vector2Int(1,1),
                lineOrientation = LineOrientation.DiagonalB
            },
            

        };
    }


    [Rpc(SendTo.Server)]
    public void ClickedOnCellRpc(int x, int y,PlayerType playerType)
    {
        if(playerType != currentPlayablePlayerType.Value)
        {
            return;
        }

        if (playerTypeArray[x, y] != PlayerType.None)
        {
            return;
        }

        playerTypeArray[x,y] = playerType;

        OnClickedOnCell?.Invoke(new CellClickedEventArgs
        {
            x = x,
            y = y,
            playerType = playerType
        });

        switch(currentPlayablePlayerType.Value)
        {
            default:
            case PlayerType.Cross:
                currentPlayablePlayerType.Value = PlayerType.Circle;
                break;

            case PlayerType.Circle:
                currentPlayablePlayerType.Value = PlayerType.Cross;
                break;
        }
        TestWinner();
    }

    public PlayerType GetLocalPlayerType()
    {
        return localPlayerType;
    }

    public PlayerType GetCurrentPlayerType()
    {
        return currentPlayablePlayerType.Value;
    }

    public override void OnNetworkSpawn()
    {
        if(NetworkManager.LocalClientId == 0)
        {
            localPlayerType = PlayerType.Cross;
        }
        else
        {
            localPlayerType = PlayerType.Circle;
        }

        if (IsServer)
        {
            
            NetworkManager.Singleton.OnClientConnectedCallback += ClientConnected;
        }

        currentPlayablePlayerType.OnValueChanged += (PlayerType oldPlayerType,PlayerType newPlayerType) =>
        {
            onCurrentPlayablePlayerTypeChanged?.Invoke();
        };


    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameStartedRpc()
    {
        OnGameStarted?.Invoke();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameWinRpc(int lineIndex,PlayerType winPlayerType)
    {
        Line line = lineList[lineIndex];
        OnGameWin.Invoke(new GameWinEventArgs
            {
                line = line,
                winPlayerType = winPlayerType
            });
    }


    private void ClientConnected(ulong obj)
    {
        if (NetworkManager.ConnectedClientsList.Count == 2)
        {
            currentPlayablePlayerType.Value = PlayerType.Cross;
            TriggerOnGameStartedRpc();
        }
    }

    private bool TestWinnerLine(Line line)
    {
        return TestWinnerLine(
            playerTypeArray[line.linePoints[0].x,line.linePoints[0].y],
            playerTypeArray[line.linePoints[1].x,line.linePoints[1].y],
            playerTypeArray[line.linePoints[2].x,line.linePoints[2].y]
        );
    }

    private bool TestWinnerLine(PlayerType a , PlayerType b , PlayerType c)
    {
        return a!=PlayerType.None && a==b && b==c;
    }

    private void TestWinner()
    {
        foreach(var line in lineList)
        {
            if (TestWinnerLine(line))
            {
                currentPlayablePlayerType.Value = PlayerType.None;
                TriggerOnGameWinRpc(lineList.IndexOf(line),playerTypeArray[line.centerGridPos.x,line.centerGridPos.y]);
                return;
            }
        }

        bool tied = true;
        for(int i= 0;i< playerTypeArray.GetLength(0);i++)
        {
            for(int j = 0; j < playerTypeArray.GetLength(1); j++)
            {
                if (playerTypeArray[i, j] == PlayerType.None)
                {
                    tied = false;
                    break;
                }
                
            }
        }

        if (tied)
        {
           TriggerOnGameTiedRpc(); 
        }
    }
    [Rpc(SendTo.Server)]
    public void RematchRpc()
    {
        for(int i=0;i < playerTypeArray.GetLength(0); i++)
        {
            for(int j =0 ; j < playerTypeArray.GetLength(1); j++)
            {
                playerTypeArray[i,j] = PlayerType.None;
            }
        }

        currentPlayablePlayerType.Value = PlayerType.Cross;
        TriggerOnRematchRpc();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnRematchRpc()
    {
        OnRematch?.Invoke();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameTiedRpc()
    {
        OnGameTied?.Invoke();
    }


}

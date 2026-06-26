using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameDetailManager : MonoBehaviour 
{
    public GameObject topLeft;
    public GameObject topRight;
    public GameObject bottomLeft;
    public GameObject bottomRight;
    public GameObject entryScreen;
    public GameObject statesUI;

    public Text blackTurn;
    public Text whiteTurn;
    public Text blackNumber;
    public Text whiteNumber;
    public Text horizontalBlack;
    public Text horizontalWhite;
    public Text verticalBlack;
    public Text verticalWhite;
    public Text diagonalLUBlack;
    public Text diagonalLUWhite;
    public Text diagonalRUBlack;
    public Text diagonalRUWhite;
    public Text roundWinBlack;
    public Text roundWinWhite;
    public Button reverseButton;
    public Button restartButton;
    public Button BackToMenuButton;

    Vector3 localTL;
    Vector3 localTR;
    Vector3 localBL;
    float localGapWidth;
    float localGapHeight;

    public GameObject GoBlack;
    public GameObject GoWhite;
    public GameObject HoverBlack;
    public GameObject HoverWhite;
    GameObject blackHovered;
    GameObject whiteHovered;

    Vector2 pos_tl;
    Vector2 pos_tr;
    Vector2 pos_bl;
    float gap;
    float gridWidth;
    float gridHeight;
    bool isPlaying;

    int goBcount;
    int goWcount;

    int winBcount;
    int winWcount;

    enum Turn { black, white };
    Turn gameTurn;

    bool hovered;

    Vector2[,] boardGrid;
    Vector3[,] boardLocalPos;
    int[,] boardStatus;//tracks each grid has which colour. 1 for black, 2 for white.

    // Update is called once per frame
    void Update () 
    {
        if (!isPlaying)
            return;

        if(Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Input.mousePosition;

            //check which player is controlling the game
            GameObject currentStep = gameTurn == Turn.black ? blackHovered : whiteHovered;

            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 15; j++)
                {
                    //make sure we find the nearest point for placing a go
                    if (Distance(mousePos, boardGrid[i, j]) < gap / 2 && boardStatus[i, j] == 0)
                    {
                        if(hovered && currentStep.transform.position == boardLocalPos[i,j])
                        {
                            TurnSetUpIndicator(currentStep, i, j);
                            currentStep.SetActive(false);
                            hovered = false;
                            break;
                        }
                        //not hovered
                        currentStep.transform.position = boardLocalPos[i, j];
                        currentStep.SetActive(true);
                        DisplayInformation(i, j);
                        hovered = true;
                        break;
                    }
                }
            }
        }
	}

    //set up the hovered situation depending on which turn it is
    void TurnSetUpIndicator(GameObject currentStep, int i, int j)
    {
        GameObject actualStep = null;
        if(gameTurn == Turn.black)
        {
            boardStatus[i, j] = 1;
            actualStep = Instantiate(GoBlack, transform);
            actualStep.transform.position = currentStep.transform.position;
            blackNumber.text = "数量:" + ++goBcount;
            gameTurn = Turn.white;
            whiteTurn.gameObject.SetActive(true);
            blackTurn.gameObject.SetActive(false);

            if(WinnerChecker(1, i, j))
            {
                Restart();
                roundWinBlack.text = "胜场:" + ++winBcount;
            }
        }

        else //else if current turn is white
        {
            boardStatus[i, j] = -1;
            actualStep = Instantiate(GoWhite, transform);
            actualStep.transform.position = currentStep.transform.position;
            whiteNumber.text = "数量:" + ++goWcount;
            gameTurn = Turn.black;
            blackTurn.gameObject.SetActive(true);
            whiteTurn.gameObject.SetActive(false);

            if(WinnerChecker(-1, i, j))
            {
                Restart();
                roundWinWhite.text = "胜场:" + ++winWcount;
            }
        }
    }

    //check if the current step that player made leads to a victory, c for colour(1 for black, -1 for white)
    //i,j is the coordinate of the step.
    bool WinnerChecker(int c, int i, int j)
    {
        //initialise them to 1 because c needs to be counted.
        int horizontal = 1;
        bool stopHp = false;//if we hit a coordinate with empty or other colour, we need to stop
        bool stopHm = false;//p for plus, for right hand side, m for minus, for the left hand side

        int vertical = 1;
        bool stopVp = false;
        bool stopVm = false;

        int diagonalLU = 1;
        bool stopLUp = false;
        bool stopLUm = false;

        int diagonalRU = 1;
        bool stopRUp = false;
        bool stopRUm = false;

        for (int x = 1; x < 6; x++)
        {
            //check horizontal with positive value
            if (i + x < 15 && !stopHp && boardStatus[i + x, j] == c)
                horizontal++;
            else
                stopHp = true;
            //check horizontal with negative value
            if (i - x > -1 && !stopHm && boardStatus[i - x, j] == c)
                horizontal++;
            else
                stopHm = true;


            //check vertical with positive value
            if (j + x < 15 && !stopVp && boardStatus[i, j + x] == c)
                vertical++;
            else
                stopVp = true;
            //check vertical with negative value
            if (j - x > -1 && !stopVm && boardStatus[i, j - x] == c)
                vertical++;
            else
                stopVm = true;


            //check diagonal Right Up positive and negative
            if (i + x < 15 && j + x < 15 && !stopRUp && boardStatus[i + x, j + x] == c)
                diagonalRU++;
            else
                stopRUp = true;
            if (i - x > -1 && j - x > -1 && !stopRUm && boardStatus[i - x, j - x] == c)
                diagonalRU++;
            else
                stopRUm = true;

            //check diagonal Left Up positive and negative
            if (i + x < 15 && j - x > -1 && !stopLUp && boardStatus[i + x, j - x] == c)
                diagonalLU++;
            else
                stopLUp = true;
            if (i - x > -1 && j + x < 15 && !stopLUm && boardStatus[i - x, j + x] == c)
                diagonalLU++;
            else
                stopLUm = true;
        }

        return horizontal == 5 || vertical == 5 || diagonalLU == 5 || diagonalRU == 5 ? true : false;
    }

    //display varies information on screen
    void DisplayInformation(int i, int j)
    {
        //initialise them to 1 because c needs to be counted.
        int horizontal = 1;
        bool stopHp = false;//if we hit a coordinate with empty or other colour, we need to stop
        bool stopHm = false;//p for plus, for right hand side, m for minus, for the left hand side

        int vertical = 1;
        bool stopVp = false;
        bool stopVm = false;

        int diagonalLU = 1;
        bool stopLUp = false;
        bool stopLUm = false;

        int diagonalRU = 1;
        bool stopRUp = false;
        bool stopRUm = false;

        //colour
        int c = gameTurn == Turn.black ? 1 : -1;

        for (int x = 1; x < 5; x++)
        {
            //check horizontal with positive value
            if (i + x < 15 && !stopHp && boardStatus[i + x, j] == c)
                horizontal++;
            else
                stopHp = true;
            //check horizontal with negative value
            if (i - x > -1 && !stopHm && boardStatus[i - x, j] == c)
                horizontal++;
            else
                stopHm = true;


            //check vertical with positive value
            if (j + x < 15 && !stopVp && boardStatus[i, j + x] == c)
                vertical++;
            else
                stopVp = true;
            //check vertical with negative value
            if (j - x > -1 && !stopVm && boardStatus[i, j - x] == c)
                vertical++;
            else
                stopVm = true;


            //check diagonal Right Up positive and negative
            if (i + x < 15 && j + x < 15 && !stopRUp && boardStatus[i + x, j + x] == c)
                diagonalRU++;
            else
                stopRUp = true;
            if (i - x > -1 && j - x > -1 && !stopRUm && boardStatus[i - x, j - x] == c)
                diagonalRU++;
            else
                stopRUm = true;

            //check diagonal Left Up positive and negative
            if (i + x < 15 && j - x > -1 && !stopLUp && boardStatus[i + x, j - x] == c)
                diagonalLU++;
            else
                stopLUp = true;
            if (i - x > -1 && j + x < 15 && !stopLUm && boardStatus[i - x, j + x] == c)
                diagonalLU++;
            else
                stopLUm = true;

            if (c == 1)
            {
                horizontalBlack.text = "水平:"+horizontal;
                verticalBlack.text = "垂直:"+vertical;
                diagonalLUBlack.text = "斜(↖):"+diagonalLU;
                diagonalRUBlack.text = "斜(↗️):"+diagonalRU;
            }
            else if(c == -1)
            {
                horizontalWhite.text = "水平:"+horizontal;
                verticalWhite.text = "垂直:"+vertical;
                diagonalLUWhite.text = "斜(↖):"+diagonalLU;
                diagonalRUWhite.text = "斜(↗️):"+diagonalRU;
            }
        }
    }

    public void InitialiseBoard()
    {
        blackHovered = Instantiate(HoverBlack, transform);
        blackHovered.SetActive(false);
        whiteHovered = Instantiate(HoverWhite, transform);
        whiteHovered.SetActive(false);

        pos_tl = new Vector2(Camera.main.WorldToScreenPoint(topLeft.transform.position).x, Camera.main.WorldToScreenPoint(topLeft.transform.position).y);
        pos_tr = new Vector2(Camera.main.WorldToScreenPoint(topRight.transform.position).x, Camera.main.WorldToScreenPoint(topRight.transform.position).y);
        pos_bl = new Vector2(Camera.main.WorldToScreenPoint(bottomLeft.transform.position).x, Camera.main.WorldToScreenPoint(bottomLeft.transform.position).y);

        localTL = topLeft.transform.position;
        localTR = topRight.transform.position;
        localBL = bottomLeft.transform.position;

        localGapWidth = (localTR.x - localTL.x) / 14;
        localGapHeight = (localTL.y - localBL.y) / 14;

        gameTurn = Turn.black;
        hovered = false;
        goBcount = 0;
        goWcount = 0;

        gridWidth = (pos_tr.x - pos_tl.x) / 14;
        gridHeight = (pos_tl.y - pos_bl.y) / 14;
        gap = gridWidth < gridHeight ? gridWidth : gridHeight;

        boardStatus = new int[15, 15];
        boardGrid = new Vector2[15, 15];
        boardLocalPos = new Vector3[15, 15];

        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                boardGrid[i, j] = new Vector2(pos_bl.x + gridWidth * i, pos_bl.y + gridHeight * j);
                boardLocalPos[i, j] = new Vector3(localBL.x + localGapWidth * i, localBL.y + localGapHeight * j, 0.0f);
            }
        }
        isPlaying = true;
    }

    public void InitialiseUI()
    {
        blackTurn.gameObject.SetActive(true);
        whiteTurn.gameObject.SetActive(false);
        winBcount = 0;
        winWcount = 0;
        blackNumber.text = "数量:0";
        whiteNumber.text = "数量:0";
        horizontalBlack.text = "水平:0";
        horizontalWhite.text = "水平:0";
        verticalBlack.text = "垂直:0";
        verticalWhite.text = "垂直:0";
        diagonalLUBlack.text = "斜(↖):0";
        diagonalLUWhite.text = "斜(↖):0";
        diagonalRUBlack.text = "斜(↗️):0";
        diagonalRUWhite.text = "斜(↗️):0";
        roundWinBlack.text = "胜场:0";
        roundWinWhite.text = "胜场:0";
        reverseButton.onClick.AddListener(Reverse);
        restartButton.onClick.AddListener(Restart);
        BackToMenuButton.onClick.AddListener(BackToMenu);
    }



    float Distance(Vector3 mousePos, Vector2 boardPos)
    {
        return Mathf.Sqrt(Mathf.Pow(mousePos.x - boardPos.x, 2) + Mathf.Pow(mousePos.y - boardPos.y, 2));
    }

    void Reverse()
    {
        int lastMove = transform.childCount - 1;
        if (lastMove < 6)//cannot reverse anymore!
            return;
        GameObject tobeReversed = transform.GetChild(lastMove).gameObject;
        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                if(boardLocalPos[i,j] == tobeReversed.transform.position)
                {
                    boardStatus[i, j] = 0;
                    ReverseHandler();
                    Destroy(tobeReversed);
                    break;
                }
            }
        }
    }

    void ReverseHandler()
    {
        hovered = false;
        if(gameTurn == Turn.black)
        {
            blackHovered.SetActive(false);
            gameTurn = Turn.white;
            blackTurn.gameObject.SetActive(false);
            whiteTurn.gameObject.SetActive(true);
            whiteNumber.text = "数量:" + --goWcount;
        }
        else
        {
            whiteHovered.SetActive(false);
            gameTurn = Turn.black;
            whiteTurn.gameObject.SetActive(false);
            blackTurn.gameObject.SetActive(true);
            blackNumber.text = "数量:" + --goBcount;
        }
    }

    void Restart()
    {
        CleanUP();
        InitialiseBoard();
        blackTurn.gameObject.SetActive(true);
        whiteTurn.gameObject.SetActive(false);
        blackNumber.text = "数量:0";
        whiteNumber.text = "数量:0";
        horizontalBlack.text = "水平:0";
        horizontalWhite.text = "水平:0";
        verticalBlack.text = "垂直:0";
        verticalWhite.text = "垂直:0";
        diagonalLUBlack.text = "斜(↖):0";
        diagonalLUWhite.text = "斜(↖):0";
        diagonalRUBlack.text = "斜(↗️):0";
        diagonalRUWhite.text = "斜(↗️):0";
    }

    void BackToMenu()
    {
        CleanUP();
        gameObject.SetActive(false);
        statesUI.SetActive(false);
        entryScreen.SetActive(true);
        reverseButton.onClick.RemoveListener(Reverse);
        restartButton.onClick.RemoveListener(Restart);
        BackToMenuButton.onClick.RemoveListener(BackToMenu);
    }

    void CleanUP()
    {
        isPlaying = false;
        int childrenCount = transform.childCount;
        Stack<GameObject> list = new Stack<GameObject>();
        for (int i = 0; i < childrenCount; i++)
        {
            GameObject temp = transform.GetChild(i).gameObject;
            if (temp.tag.Equals("go"))
            {
                list.Push(temp);
            }
        }

        while (list.Count > 0)
            Destroy(list.Pop());
    }
}

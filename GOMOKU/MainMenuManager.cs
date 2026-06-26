using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour {

    public Button pvpButton;
    public Button pvcButton;

    public GameObject gameStats;
    public GameObject gameBoard;

	// Use this for initialization
	void Start () 
    {
        pvpButton.onClick.AddListener(initialisePVP);
        pvcButton.onClick.AddListener(initialisePVC);
	}

    void initialisePVP()
    {
        gameStats.SetActive(true);
        gameObject.SetActive(false);
        gameBoard.SetActive(true);
        gameBoard.GetComponent<GameDetailManager>().InitialiseBoard();
        gameBoard.GetComponent<GameDetailManager>().InitialiseUI();
    }

    void initialisePVC()
    {
        gameStats.SetActive(true);
        gameObject.SetActive(false);
        gameBoard.SetActive(true);
        gameBoard.GetComponent<GameDetailManager>().InitialiseBoard();
        gameBoard.GetComponent<GameDetailManager>().InitialiseUI();
    }
}

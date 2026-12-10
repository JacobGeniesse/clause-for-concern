using Unity.VisualScripting;
using UnityEngine;

public class WinReward : MonoBehaviour, IReward
{
    [SerializeField] private GameObject winScreen;
    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    public void Reward()
    {
        gameManager.ModTime(0);
        gameManager.DisablePause();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        winScreen.SetActive(true);
        Debug.Log("A winner is you");
    }
}

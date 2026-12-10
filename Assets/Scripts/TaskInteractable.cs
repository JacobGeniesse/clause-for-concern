using UnityEngine;
using System.Collections;

public class TaskInteractable : MonoBehaviour, IInteractable
{
    public bool currentTask = false;

    [SerializeField] private GameObject inputPopup;
    private Transform playerTrans;
    [SerializeField] private float minDistance = 10;

    private TaskManager taskManager;

    [SerializeField] private CanvasGroup fadeScreen; // black fade screen
    [SerializeField] float fadeDuration = .5f; // fade duration 
    [SerializeField] float blackDuration = 1f; // how long the screen stays black
    private bool isFading = false;

    void Start()
    {
        if (taskManager == null)
        {
            taskManager = GameObject.Find("GameManager").GetComponent<TaskManager>();
        }

        if (playerTrans == null)
        {
            playerTrans = GameObject.Find("PlayerBody").GetComponent<Transform>();
        }
        if (fadeScreen == null) // checks if its assigned
        {
            GameObject fadeObj = GameObject.Find("FadeScreen"); // assigns the fade screen objt
            if (fadeObj != null)
            {
                fadeScreen = fadeObj.GetComponent<CanvasGroup>(); // if assigned get the canvas group 
            }
            if (fadeScreen == null)
            {
                Debug.LogWarning("No FadeScreen with a CanvasGroup in scene! Tasks will complete without fading.");
            }
            else
            {
                fadeScreen.blocksRaycasts = false;
            }
        }
    }


    void Update()
    {
        Vector3 playerOffest = playerTrans.position - transform.position;
        float distanceToPlayer = Vector3.SqrMagnitude(playerOffest);

        if (distanceToPlayer < minDistance && currentTask == true)
        {
            inputPopup.SetActive(true);
        }
        else
        {
            inputPopup.SetActive(false);
        }
    }


    public void Interact()
    {
        if (currentTask == true)
        {
            StartCoroutine(FadeTask());
        }
    }

    public void IncrementTask()
    {
        taskManager.CompleteTask();
    }
    private IEnumerator FadeTask()
    {
        isFading = true;
        GameManager.instance.ModTime(0); // freeze game time
        yield return Fade(1f);
        yield return new WaitForSecondsRealtime(blackDuration);
        IncrementTask();
        yield return Fade(0f);
        GameManager.instance.ModTime(1);
        isFading = false;
    }

    IEnumerator Fade(float target)
    {
        float from = 0f;
        if (fadeScreen != null)
        {
            from = fadeScreen.alpha;
            fadeScreen.blocksRaycasts = true; // block clicks while the screen is up
        }

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime; // unscaled so it still counts while time is frozen
            if (fadeScreen != null)
            {
                fadeScreen.alpha = Mathf.Lerp(from, target, t / fadeDuration);
            }
            yield return null;
        }

        if (fadeScreen != null)
        {
            fadeScreen.alpha = target;
            if (target == 0f)
            {
                fadeScreen.blocksRaycasts = false;
            }
        }
    }
}

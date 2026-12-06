using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

// Requires a key item. InteractPop-up is the prompt. DialogPop-up shows the dialog.
// The object is removed only when the player is carrying that key.
public class KeyItemInteractable : MonoBehaviour, IInteractable
{
    [Header("Dialog")]
    [TextArea(2, 4)]
    public string hasKeyDialog;

    [TextArea(2, 4)]
    public string noKeyDialog;

    [TextArea(2, 4)]
    public string finishedDialog;

    [Header("Required Key")]
    [Tooltip("Must match the keyName on the KeyItemPickup the player collects")]
    public string requiredKeyName;

    [Header("Popup")]
    [Tooltip("Same check as Interactable")]
    public float minDistance = 10f;

    [Tooltip("How long the has-key dialog stays on the popup before the object is removed")]
    public float removeDelay = 2f;

    PlayerInventory inventory;
    Transform playerTrans;
    GameObject interactPopup;
    GameObject dialogPopup;
    TextMeshProUGUI dialogLabel;
    bool showingDialog;
    bool removing;
    [SerializeField] private bool removeObject;
    bool claimedItem = false;

    private IReward resultScript;

    void Start()
    {
        inventory = PlayerInventory.Instance;
        if (inventory == null)
        {
            inventory = FindAnyObjectByType<PlayerInventory>();
        }

        interactPopup = transform.Find("InteractPop-up").gameObject;
        dialogPopup = transform.Find("DialogPop-up").gameObject;
        dialogLabel = dialogPopup.GetComponentInChildren<TextMeshProUGUI>(true);
        dialogPopup.SetActive(false);
        playerTrans = GameObject.Find("PlayerBody")?.transform;

        resultScript = GetComponent<IReward>();
    }

    void Update()
    {
        if (playerTrans == null)
        {
            return;
        }

        bool inRange = Vector3.SqrMagnitude(playerTrans.position - transform.position) < minDistance;
        if (!inRange && showingDialog)
        {
            RestorePopup();
        }

        if (!showingDialog)
        {
            interactPopup.SetActive(inRange);
        }
    }

    public void Interact()
    {
        if(claimedItem == true)
        {
            ShowDialog(finishedDialog);
            return;
        }

        if (removing)
        {
            return;
        }

        if (string.IsNullOrEmpty(requiredKeyName))
        {
            Debug.LogWarning("KeyItemInteractable has no required key name assigned.", this);
            return;
        }

        bool hasKey = HasRequiredKey();

        if(hasKey == true && resultScript != null)
        {
            resultScript.Reward();
        }

        ShowDialog(hasKey ? hasKeyDialog : noKeyDialog);
        if (!hasKey)
        {
            return;
        }

        removing = true;
        StartCoroutine(RemoveAfterDialog());
    }

    public void IncrementTask()
    {
    }

    bool HasRequiredKey()
    {
        if (inventory == null)
        {
            inventory = PlayerInventory.Instance;
            if (inventory == null)
            {
                inventory = FindAnyObjectByType<PlayerInventory>();
            }
        }

        if (inventory == null)
        {
            return false;
        }

        for (int i = 0; i < inventory.KeyItems.Count; i++)
        {
            KeyItem held = inventory.KeyItems[i];
            if (held != null && held.name == requiredKeyName)
            {
                return true;
            }
        }

        return false;
    }

    private void RemoveItem()
    {
        if (inventory == null)
        {
            inventory = PlayerInventory.Instance;
            if (inventory == null)
            {
                inventory = FindAnyObjectByType<PlayerInventory>();
            }
        }

        if (inventory == null)
        {
            return;
        }

        for (int i = 0; i < inventory.KeyItems.Count; i++)
        {
            KeyItem held = inventory.KeyItems[i];
            if (held != null && held.name == requiredKeyName)
            {
                inventory.RemoveKeyItem(held);
                return;
            }
        }
    }

    void ShowDialog(string message)
    {
        showingDialog = true;
        interactPopup.SetActive(false);
        dialogLabel.text = message;
        dialogPopup.SetActive(true);
    }

    void RestorePopup()
    {
        showingDialog = false;
        dialogPopup.SetActive(false);
    }

    IEnumerator RemoveAfterDialog()
    {
        if (removeDelay > 0f)
        {
            yield return new WaitForSeconds(removeDelay);
        }

        RemoveItem();

        if (removeObject == true)
        {
            gameObject.SetActive(false);
        }
        else
        {
            claimedItem = true;
        }
    }
}

using Unity.VisualScripting;
using UnityEngine;

public class EnableReward : MonoBehaviour, IReward
{
    [SerializeField] private GameObject[] objectsToEnable;
    [SerializeField] private GameObject[] objectsToDisable;

    void Start()
    {
        
    }

    public void Reward()
    {
        foreach(GameObject obj in objectsToEnable)
        {
            obj.SetActive(true);
        }

        foreach (GameObject obj in objectsToDisable)
        {
            obj.SetActive(false);
        }
    }
}

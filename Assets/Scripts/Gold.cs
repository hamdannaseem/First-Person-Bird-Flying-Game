using UnityEngine;

public class Gold : MonoBehaviour
{
    public string ObjectiveID;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIManager.Instance.HandleGoldUI();
            MissionManager.Instance.UpdateObjective(ObjectiveID);
            Destroy(gameObject);
        }
    }
}

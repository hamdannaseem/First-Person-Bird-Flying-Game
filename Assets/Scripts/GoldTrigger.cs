using UnityEngine;

public class GoldTrigger : MonoBehaviour
{
    public string ObjectiveID;
    public GameObject Gold;
    void OnTriggerEnter(Collider other)
    {
        if (ObjectiveID != MissionManager.Instance.CurrentObjective.ObjectiveID) { return; }
        Gold.SetActive(true);
        UIManager.Instance.HandleGoldUI();
        MissionManager.Instance.UpdateObjective(ObjectiveID);
        Destroy(gameObject);
    }
}

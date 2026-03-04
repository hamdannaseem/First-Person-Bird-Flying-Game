using System.Collections;
using UnityEngine;

public class KeyAndLockHandler : MonoBehaviour
{
    public static KeyAndLockHandler Instance;
    public string ObjectiveIDKey, ObjectiveIDUnlock;
    public GameObject Key, Lock, Bird;
    public Transform CageTop;
    void Awake() { Instance = this; }
    public void KeyTaken()
    {
        MissionManager.Instance.UpdateObjective(ObjectiveIDKey);
        GetComponent<BoxCollider>().enabled = true;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PickablesManager PM = other.GetComponent<PickablesManager>();
            if (PM.HoldingObject.gameObject == Key)
            {
                StartCoroutine(OpenCage(PM));
                GetComponent<BoxCollider>().enabled = false;
            }
        }
    }
    IEnumerator OpenCage(PickablesManager PM)
    {
        yield return new WaitForSeconds(1);
        PM.Throw();
        Destroy(Key);
        Lock.SetActive(false);
        yield return new WaitForSeconds(1);
        CageTop.localRotation = Quaternion.Euler(0, 0, 90);
        yield return new WaitForSeconds(1);
        Bird.SetActive(false);
        MissionManager.Instance.UpdateObjective(ObjectiveIDUnlock);
    }
}

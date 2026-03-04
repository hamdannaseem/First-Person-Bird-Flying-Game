using System.Collections;
using UnityEngine;
using UnityEngine.AI;
public class NPCMovement : MonoBehaviour
{
    public NavMeshAgent agent;
    public float range;
    public Transform centrePoint;
    public string ObjectiveID;
    bool Panicking;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            Vector3 point;
            if (RandomPoint(centrePoint.position, range, out point))
            {
                Debug.DrawRay(point, Vector3.up, Color.blue, 1.0f);
                agent.SetDestination(point);
            }
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Bottle")
        {
            Panic();
            MissionManager.Instance.UpdateObjective(ObjectiveID);
        }
    }
    bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, range, NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }
        result = Vector3.zero;
        return false;
    }
    void Panic()
    {
        if (Panicking) { return; }
        GetComponent<Animator>().SetBool("Panic", true);
        agent.speed = 7f;
        Panicking = true;
        StartCoroutine(CalmDown());
    }
    IEnumerator CalmDown()
    {
        yield return new WaitForSeconds(30);
        GetComponent<Animator>().SetBool("Panic", false);
        agent.speed = 1.75f;
        Panicking = false;
    }


}
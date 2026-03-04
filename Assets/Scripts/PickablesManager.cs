using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

public class PickablesManager : MonoBehaviour
{
    public float PickupDetectionRadius, PickupDetectionAngle, ThrowForce, ThrowDistance;
    public Image InteractButton;
    public Sprite GrabInteraction, ThrowInteraction;
    public Transform PickupHolder;
    public Rigidbody HoldingObject;
    public bool Holding; bool Picking;
    public string ObjectiveIDBottle;
    Camera PlayerCamera;
    OnScreenButton InteractOnScreenButton;
    void Start()
    {
        PlayerCamera = Camera.main;
        InteractOnScreenButton = InteractButton.GetComponentInParent<OnScreenButton>();
    }
    void Update()
    {
        if (!Holding) { DetectPickables(); }
    }
    void DetectPickables()
    {
        bool PickupDetected = false;
        Collider[] hits = Physics.OverlapSphere(transform.position, PickupDetectionRadius);
        foreach (Collider hit in hits)
        {
            if (PickupDetectionAngle / 2 >= Vector3.Angle(PlayerCamera.transform.forward, (hit.transform.position - PlayerCamera.transform.position).normalized) && hit.CompareTag("Pickup"))
            {
                PickupDetected = true;
                InteractButton.color = new Color(InteractButton.color.r, InteractButton.color.g, InteractButton.color.b, 1);
                InteractOnScreenButton.enabled = true;
                if (Picking)
                {
                    HoldingObject = hit.attachedRigidbody;
                    Picking = false;
                    Holding = true;
                    HoldObject();
                    CheckObjectives();
                    return;
                }
                break;
            }
        }
        if (!PickupDetected)
        {
            InteractButton.color = new Color(InteractButton.color.r, InteractButton.color.g, InteractButton.color.b, 0.25f);
            InteractOnScreenButton.enabled = false;
        }
    }
    public void PickOrThrow(InputAction.CallbackContext context)
    {
        if (!context.performed) { return; }
        if (!Holding)
        {
            if (!InteractOnScreenButton.enabled) { return; }
            InteractButton.sprite = ThrowInteraction;
            Picking = true;
        }
        else
        {
            if (HoldingObject.name != "Key") { Throw(); }
        }
    }
    void HoldObject()
    {
        HoldingObject.useGravity = false;
        HoldingObject.isKinematic = true;
        HoldingObject.transform.SetParent(PickupHolder);
        HoldingObject.transform.localPosition = Vector3.zero;
        HoldingObject.transform.localRotation = Quaternion.identity;
        if (HoldingObject.name == "Key") { HoldingObject.transform.localRotation = Quaternion.Euler(0, 180, 0); }
    }
    public void Throw()
    {
        InteractButton.sprite = GrabInteraction;
        Holding = false;
        HoldingObject.useGravity = true;
        HoldingObject.isKinematic = false;
        HoldingObject.transform.SetParent(null);
        Ray ray = PlayerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, ThrowDistance))
        {
            HoldingObject.AddForce((hit.point - HoldingObject.position).normalized * ThrowForce, ForceMode.Impulse);
        }
        else
        {
            HoldingObject.AddForce((ray.GetPoint(ThrowDistance) - HoldingObject.position).normalized * ThrowForce, ForceMode.Impulse);
        }
        HoldingObject = null;
    }
    void CheckObjectives()
    {
        if (HoldingObject.name == "Key") { KeyAndLockHandler.Instance.KeyTaken(); }
        if (HoldingObject.name == "Bottle") { MissionManager.Instance.UpdateObjective(ObjectiveIDBottle); }
    }
}

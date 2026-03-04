using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    public float FlightSpeed, WalkSpeed, SlerpSpeed;
    public Animator Wings, Talons;
    public Transform AttackTalon;
    public Image StateButton;
    public Sprite FlyState, LandState;
    CharacterController Player;
    Transform PlayerCamera, WingsTransform;
    Vector3 Input;
    float Speed, YVelocity;
    bool Flying, Hitting;
    PickablesManager PM;
    void Awake()
    {
        Instance=this;
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Player = GetComponent<CharacterController>();
        PlayerCamera = Camera.main.transform;
        PM = GetComponent<PickablesManager>();
        WingsTransform = Wings.transform;
        Speed = WalkSpeed;
    }
    public void Move(InputAction.CallbackContext context)
    {
        Input = context.ReadValue<Vector2>();
    }
    void Update()
    {
        HandleMovement();
        if (!Flying) { HandleGravity(); }
        HandleAnimations();
    }
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.rigidbody;
        if (body != null)
        {
            Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
            body.AddForce(pushDir * 5f, ForceMode.Impulse);
        }
    }
    void HandleMovement()
    {
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, PlayerCamera.eulerAngles.y, 0), SlerpSpeed * Time.deltaTime);
        WingsTransform.rotation = Quaternion.Slerp(WingsTransform.rotation, Quaternion.Euler(PlayerCamera.eulerAngles.x, PlayerCamera.eulerAngles.y, 0), SlerpSpeed * Time.deltaTime);
        Player.Move(CalculateDirection() * Speed * Time.deltaTime);
        if (Hitting || PM.Holding)
        {
            AttackTalon.localRotation = Quaternion.Slerp(AttackTalon.localRotation, Quaternion.Euler(PlayerCamera.eulerAngles.x - 35, 0, 0), SlerpSpeed * Time.deltaTime);
        }
        else
        {
            AttackTalon.localRotation = Quaternion.Slerp(AttackTalon.localRotation, Quaternion.identity, SlerpSpeed * Time.deltaTime);
        }
    }
    Vector3 CalculateDirection()
    {
        if (Flying)
        {
            return PlayerCamera.forward * Input.y + PlayerCamera.right * Input.x;
        }
        else
        {
            return transform.right * Input.x + transform.forward * Input.y;
        }
    }
    void HandleGravity()
    {
        if (Player.isGrounded && YVelocity < 0) { YVelocity = 0f; }
        YVelocity += Physics.gravity.y * Time.deltaTime;
        Player.Move(Vector3.up * YVelocity * Time.deltaTime);
    }
    void HandleAnimations()
    {
        if (Flying)
        {
            if (!Wings.GetBool("Flying"))
            {
                Wings.SetBool("Falling", false);
                Wings.SetBool("Flying", true);
                Talons.SetBool("Falling", false);
                Talons.SetBool("Flying", true);
            }
            Wings.SetFloat("WingSpeed", (0.5f + (0.5f * Input.y)));
        }
        else
        {
            if (Wings.GetBool("Flying"))
            {
                Wings.SetBool("Flying", false);
                Talons.SetBool("Flying", false);
            }
            if (Player.isGrounded)
            {
                if (Wings.GetBool("Falling"))
                {
                    Wings.SetBool("Falling", false);
                    Talons.SetBool("Falling", false);
                }
                Talons.SetFloat("ForwardVelocity", Input.y);
                Talons.SetFloat("StrafeVelocity", Input.x);
            }
            else
            {
                if (!Wings.GetBool("Falling"))
                {
                    Wings.SetBool("Falling", true);
                    Talons.SetBool("Falling", true);
                }
            }
        }
        if (PM.Holding != Talons.GetBool("Grab"))
        {
            Talons.SetBool("Grab", PM.Holding);
            if (!PM.Holding)
            {
                Talons.SetTrigger("Throw");
            }
        }

    }
    public void Fly(InputAction.CallbackContext context)
    {
        if (!context.performed) { return; }
        if (!Flying)
        {
            StateButton.sprite = LandState;
            Flying = true;
            Speed = FlightSpeed;
        }
        else
        {
            StateButton.sprite = FlyState;
            Flying = false;
            YVelocity = 0;
            Speed = WalkSpeed;
        }

    }
    public void Hit(InputAction.CallbackContext context)
    {
        if (!context.performed) { return; }
        Hitting = true;
        StartCoroutine(AnimateHit());
    }
    IEnumerator AnimateHit()
    {
        Talons.SetTrigger("Hit");
        yield return new WaitForSeconds(.283f);
        Hitting = false;
    }
}

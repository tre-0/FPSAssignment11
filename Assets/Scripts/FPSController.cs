using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
public class FPSController : MonoBehaviour
{
    // references
    CharacterController controller;
    [SerializeField] GameObject cam;
    [SerializeField] Transform gunHold;
    [SerializeField] Gun initialGun;

    // stats
    [SerializeField] float movementSpeed = 2.0f;
    [SerializeField] float lookSensitivityX = 1.0f;
    [SerializeField] float lookSensitivityY = 1.0f;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float jumpForce = 10;

    // private variables
    Vector3 origin;
    Vector3 velocity;
    bool grounded;
    float xRotation;
    List<Gun> equippedGuns = new List<Gun>();
    int gunIndex = 0;
    Gun currentGun = null;

    Vector3 moveInput;
    Vector2 rawInput;
    Vector2 lookInput;
    
    bool isFiring = false;
    //This bool was created as a way to connect the new input system and main function together.
    //The bool needs to be true in order for the gun to fire, but more importantly this is checked with
    //a combination of the holdFire value input to see if the mouse has let go or not when firing.

    // properties
    public GameObject Cam { get { return cam; } }
    

    private void Awake()
    {
        
    }

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;

        // start with a gun
        if(initialGun != null)
            AddGun(initialGun);

        origin = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        Look();
        HandleSwitchGun();
        FireGun();

        // always go back to "no velocity"
        // "velocity" is for movement speed that we gain in addition to our movement (falling, knockback, etc.)
        Vector3 noVelocity = new Vector3(0, velocity.y, 0);
        velocity = Vector3.Lerp(velocity, noVelocity, 5 * Time.deltaTime);

    }

    void Movement()
    {
        grounded = controller.isGrounded;
        Debug.Log("Grounded: " + grounded);

        if(grounded && velocity.y < 0)
        {
            velocity.y = -1;// -0.5f;
        }

        /*Vector2 movement = GetPlayerMovementVector();
        Vector3 move = transform.right * movement.x + transform.forward * movement.y;
        controller.Move(move * movementSpeed * (GetSprint() ? 2 : 1) * Time.deltaTime);*/

       /* if (Input.GetButtonDown("Jump") && grounded)
        {
            velocity.y += Mathf.Sqrt (jumpForce * -1 * gravity);
        }*/

        velocity.y += gravity * Time.deltaTime;

        moveInput = transform.right * rawInput.x + transform.forward * rawInput.y;
        //Move in the direction the body is facing.

        controller.Move(moveInput * movementSpeed * (GetSprint() ? 2 : 1) * Time.deltaTime);
        controller.Move(velocity * Time.deltaTime);
    }
    

    void Look()
    {
        /*Vector2 looking = GetPlayerLook();*/
        float lookX = lookInput.x * lookSensitivityX;
        float lookY = lookInput.y * lookSensitivityY;

        xRotation -= lookY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * lookX);
        //Needed for camera movement to rotate player.
    }

    void HandleSwitchGun()
    {
        if (equippedGuns.Count == 0)
            return;

        if(Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            gunIndex++;
            if (gunIndex > equippedGuns.Count - 1)
                gunIndex = 0;

            EquipGun(equippedGuns[gunIndex]);
        }

        else if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            gunIndex--;
            if (gunIndex < 0)
                gunIndex = equippedGuns.Count - 1;

            EquipGun(equippedGuns[gunIndex]);
        }
    }

    void FireGun()
    {
        // don't fire if we don't have a gun
        if (currentGun == null || !isFiring)
            return;

        // pressed the fire button
        /*if(GetPressFire())
        {
            currentGun?.AttemptFire();
        }*/

        // holding the fire button (for automatic)
        /*else if(GetHoldFire())
        {
            if (currentGun.AttemptAutomaticFire())
                currentGun?.AttemptFire();
        }
        */

        if (currentGun.AttemptAutomaticFire())
            currentGun.AttemptFire();

        // pressed the alt fire button
        /*if (GetPressAltFire())
        {
            currentGun?.AttemptAltFire();
        }*/
    }

    void EquipGun(Gun g)
    {
        // disable current gun, if there is one
        currentGun?.Unequip();
        currentGun?.gameObject.SetActive(false);

        // enable the new gun
        g.gameObject.SetActive(true);
        g.transform.parent = gunHold;
        g.transform.localPosition = Vector3.zero;
        currentGun = g;

        g.Equip(this);
    }

    // public methods

    public void AddGun(Gun g)
    {
        // add new gun to the list
        equippedGuns.Add(g);

        // our index is the last one/new one
        gunIndex = equippedGuns.Count - 1;

        // put gun in the right place
        EquipGun(g);
    }

    public void IncreaseAmmo(int amount)
    {
        currentGun.AddAmmo(amount);
    }

    public void Respawn()
    {
        transform.position = origin;
    }

    // Input methods

    /*bool GetPressFire()
    {
        return Input.GetButtonDown("Fire1");
    }*/

    /*bool GetHoldFire()
    {
        return Input.GetButton("Fire1");
    }*/

    /*bool GetPressAltFire()
    {
        return Input.GetButtonDown("Fire2");
    }*/

    /*Vector2 GetPlayerMovementVector()
    {
        return new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
    }*/

    /*Vector2 GetPlayerLook()
    {
        return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
    }*/

    bool GetSprint()
    {
        return Input.GetButton("Sprint");
    }

    // Collision methods

    // Character Controller can't use OnCollisionEnter :D thanks Unity
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.GetComponent<Damager>())
        {
            var collisionPoint = hit.collider.ClosestPoint(transform.position);
            var knockbackAngle = (transform.position - collisionPoint).normalized;
            velocity = (20 * knockbackAngle);
        }

        if (hit.gameObject.GetComponent <KillZone>())
        {
            Respawn();
        }
    }
    
    void OnJump(InputValue v)
    {
        Debug.Log("OnJump fired! Grounded: " + grounded);
        if (grounded)
        {
            Debug.Log("Applying jump force");
            velocity.y = Mathf.Sqrt(jumpForce * -1 * gravity);
        }
}
    void OnHoldFire(InputValue v)
    {
        isFiring = v.isPressed;
        //isFiring is binded to left mouse, which is a value. When held, the value is changed to true, but when let go, it turns back to false.
        //I had to change the action to value to simulate a a hold-to-click fire button for auto weapons, and add a boolean as a way to switch between
        //true and false easily.
        if (isFiring && currentGun != null)
        {
            currentGun.AttemptFire();
        }
    }
    //OnFire is actually not needed, as Hold fire can deal with both functions properly.

    void OnAltFire(InputValue v)
    {
        currentGun?.AttemptFire();
        //Same as normal gun firing
    }

    void OnMove(InputValue v)
    {
        rawInput = v.Get<Vector2>();
    }

    void OnLook(InputValue v)
    {
        lookInput = v.Get<Vector2>();
    }

    //Both OnLook and OnMove are rawInput to make movement as snappy as the old event system.
    //Im not sure exactly how it works, but I needed to force the camera to tilt the whole body of the player
    //Again.
    //rawInput is important as it checks which way the player is pointed every frame.
}

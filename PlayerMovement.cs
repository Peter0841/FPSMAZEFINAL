using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    //Looking
    public Camera playerCamera;
    public float mSensitivity = 2f;
    float xRotation = 0f;

    //movement
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    //general values
    CharacterController cc;
    float verticalVelocity;
    bool isSliding = false;

    //slide
    public float SlideDur = 0.9f;
    public float slideSpeed = 1.8f;
    public float slideHeight = 0.1f;

    //hunger
    public float maxHunger = 100f;
    public float hunger = 100f;
    public float hungerDrain = 2f; 

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        if (playerCamera == null) playerCamera = Camera.main;
        hunger = maxHunger;
        HudManager.Instance?.UpdateHunger(hunger, maxHunger);
    }

    void Update()
    {
        Look();
        Move();
        HungerTick();
    }

    void Look()
    {
        float mx = Input.GetAxis("Mouse X") * mSensitivity;
        float my = Input.GetAxis("Mouse Y") * mSensitivity;

        xRotation -= my;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);

        if(playerCamera)
            playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        transform.Rotate(Vector3.up * mx);
    }

    void Move()
    {
        bool sprint = Input.GetKey(KeyCode.LeftShift);
        float targetSpeed = sprint ? sprintSpeed : walkSpeed;
        if (isSliding) targetSpeed *= slideSpeed;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = transform.right * h + transform.forward * v;

        if (cc.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        if (Input.GetKeyDown(KeyCode.Space) && cc.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move.normalized * targetSpeed;
        velocity.y = verticalVelocity;
        cc.Move(velocity * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.C) && cc.isGrounded && !isSliding)
        {
            StartCoroutine(Slide());
        }
    }


    IEnumerator Slide()
    {
        isSliding = true;
        float prevHeight = cc.height;
        Vector3 prevCenter = cc.center;

        cc.height = slideHeight;
        cc.center = new Vector3(0, slideHeight / 2f, 0);

        yield return new WaitForSeconds(SlideDur);

        cc.height = prevHeight;
        cc.center = prevCenter;
        isSliding = false;
    }

    void HungerTick()
    {
        hunger -= (hungerDrain / 60f) * Time.deltaTime;
        hunger = Mathf.Clamp(hunger, 0f, maxHunger);
        HudManager.Instance?.UpdateHunger(hunger, maxHunger);
    }


}

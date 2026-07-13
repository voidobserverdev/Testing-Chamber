using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private int playerScore = 0;
    private float xRotation = 0f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float lookSensitivity = 10f;
    [SerializeField] private CharacterController characterController;


    [Header("Input")]
    [SerializeField] private InputAction fireAction;
    [SerializeField] private InputAction interactAction;
    [SerializeField] private InputAction moveAction;
    [SerializeField] private InputAction lookAction;

    [Header("Raycast Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float weaponRange = 100f;
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private LayerMask interactMask;

    [Header("Visuals")]
    [SerializeField] private LineRenderer laserLine;

    private IEnumerator RenderLaser(Vector3 start, Vector3 end)
    {
        laserLine.SetPosition(0, start);
        laserLine.SetPosition(1, end);
        laserLine.enabled = true;

        // Wait for 0.1 seconds
        yield return new WaitForSeconds(0.1f);

        laserLine.enabled = false;
    }

    void OnEnable()
    {
        fireAction.Enable();
        moveAction.Enable();
        lookAction.Enable();
        interactAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        lookAction.Disable();
        fireAction.Disable();
        interactAction.Disable();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        MovePlayer();
        MouseLook();

        if (fireAction.WasPressedThisFrame())
        {
            Debug.Log("Weapon fired!");
            FireWeapon();
        }
        if (interactAction.WasPressedThisFrame())
        {
            Debug.Log("Object interacted!");
            InteractWithObject();
        }
    }

    void MovePlayer()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 move = (transform.right * input.x) + (transform.forward * input.y);
        move = Vector3.ClampMagnitude(move, 1f);

        characterController.Move(moveSpeed * Time.deltaTime * move);
    }

    void MouseLook()
    {
        Vector2 mouseInput = lookAction.ReadValue<Vector2>();
        float mouseX = mouseInput.x * lookSensitivity * Time.deltaTime;
        float mouseY = mouseInput.y * lookSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void FireWeapon()
    {
        Vector3 startPos = cameraTransform.position + (cameraTransform.right * 0.5f) - (cameraTransform.up * 0.5f);
        Vector3 endPos = cameraTransform.position + (cameraTransform.forward * weaponRange);

        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, weaponRange, interactMask))
        {
            endPos = hit.point;

            if (hit.collider.TryGetComponent(out IDamageable damageable))
            {
                if (damageable.TakeDamage(10))
                {
                    playerScore += damageable.PointValue;
                }
            }
        }

        StartCoroutine(RenderLaser(startPos, endPos));
    }

    void InteractWithObject()
    {
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, interactRange, interactMask))
        {
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact();
            }
        }
    }

}

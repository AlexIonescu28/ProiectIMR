using UnityEngine;

public class PhoneInteract : MonoBehaviour
{
    [Header("Setari Telefon")]
    public GameObject phoneCanvas; 
    public float interactDistance = 3f; 
    public KeyCode interactKey = KeyCode.G;

    private Camera playerCamera;
    private Collider phoneCollider;
    private bool isPhoneOpen = false;

    void Start()
    {
        playerCamera = Camera.main;
        phoneCollider = GetComponent<Collider>();

        if (phoneCanvas != null)
            phoneCanvas.SetActive(false);
    }

    void Update()
    {
        if (isPhoneOpen && (Input.GetKeyDown(interactKey) || Input.GetKeyDown(KeyCode.Escape)))
        {
            TogglePhone(false);
            return;
        }

        if (!isPhoneOpen && Input.GetKeyDown(interactKey))
        {
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            {
                if (hit.collider == phoneCollider)
                {
                    TogglePhone(true);
                }
            }
        }
    }

    public void TogglePhone(bool state)
    {
        isPhoneOpen = state;
        if (phoneCanvas != null)
            phoneCanvas.SetActive(isPhoneOpen);

        Cursor.lockState = isPhoneOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPhoneOpen;
    }
}
using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.InputSystem;

public class ChairSitController : MonoBehaviour
{
    [Header("Referințe XR")]
    public XROrigin xrOrigin;
    public CharacterController characterController;
    public GameObject locomotionObject;

    [Header("Puncte de pozitionare")]
    public Transform sitPoint;
    [Tooltip("Pune-l pe podea (Y = 0), lângă sau în spatele scaunului.")]
    public Transform standPoint;

    [Header("Iesire (Ridicare)")]
    [Tooltip("Apasa E pe tastatura pentru a te ridica de pe scaun")]
    public Key exitKey = Key.E;
    [Tooltip("SecondaryButton din controller (Tasta N) pentru a te ridica de pe scaun")]
    public InputActionReference exitVRAction;

    private bool isSitting = false;
    private XRSimpleInteractable interactable;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
    }

    private void OnEnable()
    {
        if (interactable != null)
            interactable.selectEntered.AddListener(OnChairSelected);

        if (exitVRAction != null)
        {
            exitVRAction.action.Enable();
            exitVRAction.action.performed += OnExitVRPerformed;
        }
    }

    private void OnDisable()
    {
        if (interactable != null)
            interactable.selectEntered.RemoveListener(OnChairSelected);

        if (exitVRAction != null)
            exitVRAction.action.performed -= OnExitVRPerformed;
    }

    private void Update()
    {
        if (exitVRAction != null && exitVRAction.action.WasPressedThisFrame())
        {
            Debug.Log("N apasat! isSitting = " + isSitting);
            if (isSitting) StandUp();
        }

        if (!isSitting) return;

        if (Keyboard.current != null && Keyboard.current[exitKey].wasPressedThisFrame)
        {
            Debug.Log("E apasat! Ma ridic.");
            StandUp();
        }
    }

    private void OnChairSelected(SelectEnterEventArgs args)
    {
        if (!isSitting)
            SitDown();
    }

    private void OnExitVRPerformed(InputAction.CallbackContext ctx)
    {
        Debug.Log("Buton VR apasat! isSitting = " + isSitting);
        if (isSitting)
            StandUp();
    }

    public void SitDown()
    {
        isSitting = true;

        if (locomotionObject != null) locomotionObject.SetActive(false);
        if (characterController != null) characterController.enabled = false;

        xrOrigin.MatchOriginUpCameraForward(sitPoint.up, sitPoint.forward);
        xrOrigin.MoveCameraToWorldLocation(sitPoint.position);
    }

    public void StandUp()
    {
        isSitting = false;

        if (standPoint != null)
        {
            xrOrigin.transform.position = standPoint.position;
            xrOrigin.MatchOriginUpCameraForward(standPoint.up, standPoint.forward);
        }

        if (characterController != null) characterController.enabled = true;
        if (locomotionObject != null) locomotionObject.SetActive(true);
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class LeftHandManager : MonoBehaviour
{
    //Teleportation and Controller Input
    [SerializeField] private InputActionAsset actionAsset;
    [SerializeField] private XRRayInteractor ray;
    [SerializeField] private TeleportationProvider tele;
    private InputAction thumbstick;
    private bool isActive;

    //Switching Controllers
    [SerializeField] private GameObject directController;
    [SerializeField] private GameObject teleportController;
    public UnityEvent DirectControllerEvents;
    public UnityEvent TeleportControllerEvents;

    //Finding the Player and PlayerManager
    PlayerManager playerManager;
    [SerializeField] private GameObject player;

    //Trigger
    private bool triggered;

    void Start()
    {
        //Enabling the Direct Controller
        DirectControllerEvents.Invoke();
        triggered = false;

        //Locating the PlayerManager Script to access player information
        playerManager = player.GetComponent<PlayerManager>();

        //Teleport Mode
        var activate = actionAsset.FindActionMap("XRI LeftHand Locomotion").FindAction("Teleport Mode Activate");
        activate.Enable();
        activate.performed += OnActivate;

        //Grip Pressed
        var cancel = actionAsset.FindActionMap("XRI LeftHand Locomotion").FindAction("Teleport Mode Cancel");
        cancel.Enable();
        cancel.performed += OnCancel;

        //Left Stick Forward
        thumbstick = actionAsset.FindActionMap("XRI LeftHand Locomotion").FindAction("Move");
        thumbstick.Enable();

        //Trigger Pressed
        var trigger = actionAsset.FindActionMap("XRI LeftHand Interaction").FindAction("Activate");
        trigger.Enable();
        trigger.performed += OnTrigger;
    }

    void Update()
    {
        //Check if teleport mode is on
        if (!isActive)
            return;

        //Check if thumbstick is moved - trigger for teleport mode 
        if (thumbstick.triggered)
            return;

        //Check if the ray hits anything
        if (!ray.TryGetCurrent3DRaycastHit(out RaycastHit hit))
        {
            //Check if Trigger has been pressed
            if (triggered == true)
            {
                //if defeated win, else teleport random
                if (Vector3.Distance(player.transform.position, playerManager.sentinelLastLocation) <= 1)
                {
                    //Load the victory scene and disable the ray/trigger
                    SceneManager.LoadScene(2);
                    triggered = false;
                    isActive = false;
                }
                else
                {
                    //this is where the random teleportation code would go
                    triggered = false;
                    isActive = false;
                }
                
            }
            else
            {
                //Turn the teleport off if the ray doesn't hit
                DirectControllerEvents.Invoke();
                isActive = false;
                return;
            }
        }
        else
        {
            //Cancel the ray if it hits something other than the teleportation layer
            if (hit.transform.gameObject.layer != LayerMask.NameToLayer("Teleportation"))
            {
                DirectControllerEvents.Invoke();
                isActive = false;
                return;
            }
        }

        //Teleport
        TeleportRequest req = new TeleportRequest()
        {
            //Get the location the ray hits
            destinationPosition = hit.point,
        };
        
        //Teleports to the hit point of the ray
        tele.QueueTeleportRequest(req);
        isActive = false;
        DirectControllerEvents.Invoke();
        triggered = false;
    }

    //Activates when the thumbstick moves
    private void OnActivate(InputAction.CallbackContext context)
    {
        TeleportControllerEvents.Invoke();
        isActive = true;
    }

    //Activates when the grip is pressed
    private void OnCancel(InputAction.CallbackContext context)
    {
        DirectControllerEvents.Invoke();
        isActive = false;
    }

    //Activates when the trigger is pressed
    private void OnTrigger(InputAction.CallbackContext context)
    {
        triggered = true;
    }

    //Direct on, Teleport off
    private void DirectControl(InputAction.CallbackContext obj)
    {
        DirectControllerEvents.Invoke();
    }

    //Teleport on, Direct input actions off
    private void TeleportControl(InputAction.CallbackContext obj)
    {
        TeleportControllerEvents.Invoke();
    }
}

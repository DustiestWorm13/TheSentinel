using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.Events;

public class RightHandManager : MonoBehaviour
{
    //Controller Input
    [SerializeField] private InputActionAsset actionAsset;
    [SerializeField] private XRRayInteractor ray;
    private InputAction thumbstick;
    private bool isActive;

    //Switching Controllers
    [SerializeField] private GameObject directController;
    [SerializeField] private GameObject rayController;
    [SerializeField] UnityEvent DirectControllerEvents;
    [SerializeField] UnityEvent RayControllerEvents;

    //Finding the Player and PlayerManager
    PlayerManager playerManager;
    [SerializeField] GameObject player;

    //Finding the Platform prefab
    [SerializeField] private GameObject platform;

    //Trigger
    private bool triggered;

    void Start()
    {
        //Enabling the Direct Controller
        DirectControllerEvents.Invoke();
        triggered = false;

        //Locating the PlayerManager Script to access player information
        playerManager = player.GetComponent<PlayerManager>();

        //Trigger Pressed
        var activate = actionAsset.FindActionMap("XRI RightHand Interaction").FindAction("Activate");
        activate.Enable();
        activate.performed += OnActivate;

        //Left Stick Forward
        thumbstick = actionAsset.FindActionMap("XRI RightHand Locomotion").FindAction("Move");
        thumbstick.Enable();
        thumbstick.performed += OnThumbstickMove;
    }

    void Update()
    {
        //Check if teleport mode is on
        if (!isActive)
            return;

        //Check if thumbstick is moved - trigger for ray mode 
        if (thumbstick.triggered)
            return;

        //Check if the ray hits anything
        if (!ray.TryGetCurrent3DRaycastHit(out RaycastHit hit))
        {
            //Turn the ray off if the ray doesn't hit
            DirectControllerEvents.Invoke();
            isActive = false;
            Debug.Log("Miss");
            return;
        }
        else
        {
            //Check if the ray hits a tree
            if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Tree"))
            {
                //Has the trigger been pressed
                if (triggered == true)
                {
                    //Destroy the object and give the player resources
                    playerManager.gainResources(playerManager.treeValue);
                    Debug.Log(playerManager.resources + " resources");
                    Destroy(hit.transform.gameObject);
                    triggered = false;
                    isActive = false;
                    return;
                }
                else
                {
                    return;
                }
            }
            //Check if the ray hits the Sentinel
            else if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Sentinel"))
            {
                //Is the player above the Sentinel
                if (player.transform.position.y > hit.transform.position.y)
                {
                    //Destroy the Sentinel
                    playerManager.defeatSentinel(hit.transform.position);
                    Destroy(hit.transform.gameObject);
                    isActive = false;
                    return;
                }
                else
                {
                    return;
                }
            }
            //Check if the ray hits any Platforms
            else if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Platform"))
            {
                //Has the trigger been pressed
                if (triggered == true)
                {
                    //Destroy the platform and give the player resources
                    playerManager.gainResources(playerManager.platformValue);
                    Debug.Log(playerManager.resources + " resources");
                    Destroy(hit.transform.gameObject);
                    triggered = false;
                    isActive = false;
                    return;
                }
                else
                {
                    return;
                }
            }
            //Check if the ray hits the ground
            else if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Teleportation"))
            {
                //Does the player have enough resources to place a platform
                if (playerManager.resources >= 3)
                {
                    //Has the trigger been pressed
                    if (triggered == true)
                    {
                        //Place a platform
                        Instantiate(platform, hit.transform.position, Quaternion.identity);
                        playerManager.useResources(playerManager.platformValue);
                        triggered = false;
                        isActive = false;
                        return;
                    }
                    
                }
            }
            else
            {
                //Turn the ray off if the ray doesn't hit
                DirectControllerEvents.Invoke();
                isActive = false;
                return;
            }
        }

        isActive = false;
        DirectControllerEvents.Invoke();
        triggered = false;
    }

    //Activates when the trigger is pressed
    private void OnActivate(InputAction.CallbackContext context)
    {
        triggered = true;
    }

    //Activates when the thumbstick moves
    private void OnThumbstickMove(InputAction.CallbackContext context)
    {
        RayControllerEvents.Invoke();
        isActive = true;
    }

    //Direct on, Ray off
    private void DirectControl(InputAction.CallbackContext obj)
    {
        DirectControllerEvents.Invoke();
    }

    //Teleport on, Direct input actions off
    private void RayControl(InputAction.CallbackContext obj)
    {
        RayControllerEvents.Invoke();
    }
}
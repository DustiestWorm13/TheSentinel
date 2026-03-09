using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SentinelBehaviour : MonoBehaviour
{
    //Rotation of the Sentinel
    [SerializeField] private float turnSpeed = 2.0f;

    //Setting up the view size
    [SerializeField] private float radius;
    [Range(0, 360)]
    [SerializeField] private float angle;
    //Finding the Player information
    [SerializeField] private GameObject player;
    PlayerManager playerManager;

    //Two LayerMasks, one for the player and another for any solid elements
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask obstMask;
    private bool canSeePlayer;

    //LineRenderer for the beam that the Sentinel fires
    [SerializeField] private LineRenderer line;
    //Eyepoint on the Sentinel
    [SerializeField] private Transform eyePoint;

    //Information on the target compared to the Sentinel
    private Vector3 dirToTarget;
    private float distToTarget;

    //Damage and cooldown, adjustable with difficulty
    [SerializeField] private float damage;
    private int cooldown = 0;

    void Start()
    {
        //Locate the Player and LineRenderer in the scene
        player = GameObject.FindGameObjectWithTag("Player");
        playerManager = player.GetComponent<PlayerManager>();

        line = GetComponent<LineRenderer>();
    }

    void Update()
    {
        //function to check the FOV of the Sentinel
        checkFOV();

        if (canSeePlayer)
        {
            //Enable the LineRenderer
            line.enabled = true;
            //function to deal damage to the Player and update the LineRenderer
            shootPlayer();
        }
        else
        {
            //Disable the LineRenderer and keep spinning
            line.enabled = false;
            transform.Rotate(Time.deltaTime * turnSpeed * Vector3.forward);
        }

        //Count up on the cooldown variable
        cooldown++;
    }

    private void checkFOV()
    {
        //Check all colliders on the target mask (the player) to see if they're in range
        Collider[] rangeCheck = Physics.OverlapSphere(transform.position, radius, targetMask);

        //If there is one in range, continue. Else, the Sentinel cannot see the player
        if (rangeCheck.Length != 0)
        {
            //Set a new Transform for the player's location - would loop through if there were more than one
            Transform target = rangeCheck[0].transform;
            //Find the direction to the player using the eyepoint
            dirToTarget = (target.position - eyePoint.position).normalized;
            //Find the distance to the player using the eyepoint
            distToTarget = Vector3.Distance(eyePoint.position, target.position);
            
            //Check the angle to see if the player is in sight (divide by 2 for the cone shape), or check if player is near
            if(Vector3.Angle(eyePoint.forward, dirToTarget) < angle / 2 || distToTarget <= 3)
            {
                //If the player is in sight or near, check that there is nothing between the player and the Sentinel
                if(!Physics.Raycast(eyePoint.position, dirToTarget, distToTarget, obstMask))
                    canSeePlayer = true;
                else
                    canSeePlayer = false;
            }
            else
                canSeePlayer = false;
        }
        else if (canSeePlayer)
            canSeePlayer = false;
    }

    private void shootPlayer()
    {
        //The two points for the LineRenderer, the Eye point and the Player position
        line.SetPosition(0, eyePoint.position);
        line.SetPosition(1, player.transform.position);

        //Only deal damage if the cooldown has passed - stops the player from dying immediately
        if (cooldown >= 60)
        {
            playerManager.loseHealth(damage);
            cooldown = 0;
        }
    }
}
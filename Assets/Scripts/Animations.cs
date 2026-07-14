using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Animations : MonoBehaviour
{
    public Player_Interactions playerInteractions;
    public Player_Movement playerMovement;
    public Animator animator;
    private Controls controls; // Points to shared global controls

    void Start()
    {
        playerInteractions = gameObject.GetComponent<Player_Interactions>();
        playerMovement = gameObject.GetComponent<Player_Movement>();

        // Safely link into the centralized, shared controls instance
        if (Player_Management.SharedControls != null)
        {
            controls = Player_Management.SharedControls;
        }
        else
        {
            Debug.LogError($"[Animations] SharedControls on Player_Management is not initialized yet on {gameObject.name}!", this);
        }
    }

    void Update()
    {
        if (controls == null || playerInteractions == null || playerMovement == null) return;

        // Check if this player is currently controlled before processing inputs
        bool isCurrentPlayer = (playerInteractions.playerManagement.CurrentPlayer == gameObject || 
                                playerInteractions.playerManagement.CurrentPlayer2 == gameObject);

        // Read input values safely
        bool passPressed = isCurrentPlayer && controls.Player.Pass.IsPressed();
        bool slidePressed = isCurrentPlayer && controls.Player.Slide.IsPressed();

        // Block animation takes priority when pass is pressed and the player is not holding the ball.
        if (passPressed && !playerInteractions.holdingBall)
        {
            if (!IsAnimationPlaying("block"))
            {
                animator.Play("block");
            }
        }
        // Slide animation should play whenever slide input is active.
        else if (slidePressed)
        {
            if (!IsAnimationPlaying("slide-front"))
            {
                animator.Play("slide-front");
            }
        }
        // Care ball animation when the player is idle and caring for the ball.
        else if (playerInteractions.careBall && playerMovement.idle)
        {
            if (!IsAnimationPlaying("Ball-Back"))
            {
                animator.Play("Ball-Back");
            }
        }
        // Idle while holding the ball.
        else if (playerMovement.idle && playerInteractions.holdingBall)
        {
            if (!IsAnimationPlaying("IdleBall"))
            {
                animator.Play("IdleBall");
            }
        }
        // Idle when not holding the ball.
        else if (playerMovement.idle)
        {
            if (!IsAnimationPlaying("Idle"))
            {
                animator.Play("Idle");
            }
        }
        // Default swimming animation when moving.
        else if (!playerMovement.idle)
        {
            if (!IsAnimationPlaying("Swim"))
            {
                animator.Play("Swim");
            }
        }
    }

    bool IsAnimationPlaying(string stateName)
    {
        // Get info about what is running on Layer 0
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        
        // Check if the current state name matches
        return stateInfo.IsName(stateName);
    }
}
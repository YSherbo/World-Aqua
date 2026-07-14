//This script is used to rotate the player left or right based on the input from the player.
using UnityEngine;

public class Player_Rotation : MonoBehaviour
{
    public Player_Management playerManagement;
    public float rotationSpeed = 3f;
    private Controls controls; // Points to shared global controls

    void Start()
    {
        // Find the player manager and access the shared input controller
        playerManagement = GameObject.Find("Manager").GetComponent<Player_Management>();
        
        if (Player_Management.SharedControls != null)
        {
            controls = Player_Management.SharedControls;
        }
    }

    void Update()
    {
        if (controls == null || playerManagement == null) return;

        bool isCurrentPlayer = (playerManagement.CurrentPlayer == gameObject || playerManagement.CurrentPlayer2 == gameObject);

        if (isCurrentPlayer)
        {
            if (controls.Player.Rotate_Left.IsPressed())
            {
                gameObject.transform.rotation = Quaternion.Euler(0, gameObject.transform.rotation.eulerAngles.y - rotationSpeed, 0);
            }
            if (controls.Player.Rotate_Right.IsPressed())
            {
                gameObject.transform.rotation = Quaternion.Euler(0, gameObject.transform.rotation.eulerAngles.y + rotationSpeed, 0);
            }
        }
    }
}
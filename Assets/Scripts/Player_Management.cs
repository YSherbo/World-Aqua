//This Script Handles The Game's Rules, Switching Players, and Master Input Delivery
using UnityEngine;

public class Player_Management : MonoBehaviour
{
    public GameObject[] Team1;
    public Transform[] Team1Transforms;
    public GameObject[] Team2;
    public Transform[] Team2Transforms;
    public GameObject ball;
    public GameObject CurrentPlayer;
    public GameObject CurrentPlayer2;
    
    // MASTER SINGLETON INPUT INSTANCE (Shared by all scripts to prevent OS polling lag)
    public static Controls SharedControls;
    
    public bool isAI = true;
    public GameObject SelectedUI;

    // Cached arrays to prevent runtime GetComponent calls
    private Player_Interactions[] team1Interactions;
    private Player_Interactions[] team2Interactions;

    private void Awake()
    {
        // Only initialize the input system once globally
        if (SharedControls == null)
        {
            SharedControls = new Controls();
        }
    }

    void OnEnable()
    {
        if (SharedControls != null) SharedControls.Enable();
    }

    void OnDisable()
    {
        // Only disable if we are destroying the manager
        if (SharedControls != null) SharedControls.Disable();
    }

    void Start()
    {
        ball = GameObject.Find("Ball");
        
        // Cache Team 1 interactions
        team1Interactions = new Player_Interactions[Team1.Length];
        for (int i = 0; i < Team1.Length; i++)
        {
            if (Team1[i] != null)
                team1Interactions[i] = Team1[i].GetComponent<Player_Interactions>();
        }

        // Cache Team 2 interactions
        team2Interactions = new Player_Interactions[Team2.Length];
        for (int i = 0; i < Team2.Length; i++)
        {
            if (Team2[i] != null)
                team2Interactions[i] = Team2[i].GetComponent<Player_Interactions>();
        }

        CurrentPlayer = GetNearestObject(ball.transform.position, Team1Transforms).gameObject;
    }

    void Update()
    {
        // 1. Safe, zero-allocation holding ball checks using cached arrays
        for (int i = 0; i < Team1.Length; i++)
        {
            if (team1Interactions[i] != null && team1Interactions[i].holdingBall)
            {
                CurrentPlayer = Team1[i];
                break;
            }
            else if (team2Interactions[i] != null && team2Interactions[i].holdingBall && !isAI)
            {
                CurrentPlayer2 = Team2[i];
                break;
            }
        }

        // 2. Read from the shared controls
        if (SharedControls.Player.Switch.triggered) // Use .triggered instead of .IsPressed() so it only fires once per tap
        {
            CurrentPlayer = GetNearestObject(ball.transform.position, Team1Transforms).gameObject;
            Debug.Log("Switching Player");
        }

        // Move UI Selector
        if (CurrentPlayer != null && SelectedUI != null)
        {
            Vector3 selectedUIPos = SelectedUI.transform.position;
            selectedUIPos.x = CurrentPlayer.transform.position.x;
            selectedUIPos.z = CurrentPlayer.transform.position.z;
            selectedUIPos.y = CurrentPlayer.transform.position.y + 1.5f;
            SelectedUI.transform.position = selectedUIPos;
        }
    }

    Transform GetNearestObject(Vector3 position, Transform[] objects)
    {
        Transform nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (Transform obj in objects)
        {
            if (obj == null) continue;
            float distance = Vector3.Distance(position, obj.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = obj;
            }
        }

        return nearest;
    }
}
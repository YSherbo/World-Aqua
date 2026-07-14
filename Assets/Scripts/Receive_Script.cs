//This script is used to receive the ball from the player when the ball enters the trigger area of the player's hand.
using Fusion.Fluid;
using UnityEngine;

public class Receive_Script : MonoBehaviour
{
    public GameObject Ball;
    public Transform handTransform;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Ball")
        {
            Ball = other.gameObject;                

            if(other.gameObject.transform.parent != null && other.gameObject.transform.parent.name == "Hand")
            {
            other.gameObject.
            transform.parent.
            transform.parent.
            transform.parent.
            transform.parent.
            transform.parent.
            transform.parent.
            transform.parent.
            transform.parent.
            transform.parent.
            transform.parent.
            transform.parent
            .GetComponent<Player_Interactions>().holdingBall = false; //gets the player holding the ball and sets holdingBall to false (Tagged "Player") NOTE: There Are Multiple Players with the same tag

            other.gameObject.transform.parent = handTransform;//Adds The Ball As a child of The Current Player's hand
            other.gameObject.transform.localPosition = new Vector3(0, 0, 0);
            other.gameObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
            other.gameObject.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
            other.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
            other.gameObject.GetComponent<Rigidbody>().useGravity = false;
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            other.gameObject.GetComponent<BasicFluidInteractor>().enabled = false;

            Debug.Log("Ball Taken");
            }
            else if (other.gameObject.transform.parent != null && other.gameObject.transform.parent.name == "Front")
            {
            other.gameObject.
            transform.parent.
            transform.parent
            .GetComponent<Player_Interactions>().holdingBall = false; //gets the player holding the ball and sets holdingBall to false (Tagged "Player") NOTE: There Are Multiple Players with the same tag

            other.gameObject.transform.parent = handTransform;//Adds The Ball As a child of The Current Player's hand
            other.gameObject.transform.localPosition = new Vector3(0, 0, 0);
            other.gameObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
            other.gameObject.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
            other.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
            other.gameObject.GetComponent<Rigidbody>().useGravity = false;
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            other.gameObject.GetComponent<BasicFluidInteractor>().enabled = false;

            Debug.Log("Ball Taken");
            }

            else if (other.gameObject.transform.parent == null)
            {
            Debug.Log("Ball is not being held by any hand.");
            other.gameObject.transform.parent = handTransform;
            other.gameObject.transform.localPosition = new Vector3(0, 0, 0);
            other.gameObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
            other.gameObject.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
            other.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
            other.gameObject.GetComponent<Rigidbody>().useGravity = false;
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            other.gameObject.GetComponent<BasicFluidInteractor>().enabled = false;

            Debug.Log("Ball Taken");
            }

        }
    }

}

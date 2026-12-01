using Unity.VisualScripting;
using UnityEngine;

public class Ballberring : MonoBehaviour
{
    public PlayerController Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // React to hitting a trigger
	private void OnTriggerEnter2D(Collider2D Trigger)
	{
        // React to hitting the KillPlane
        if(Trigger.CompareTag("KillPlane"))
        {
            Debug.Log($"Destroying {gameObject.name}");
            
            // Destroy self
            if(!Player.IsUnityNull())
            {
                Player.KillBall(this);
            }
        }
	}
}

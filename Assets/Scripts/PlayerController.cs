using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	[SerializeField]
	protected float MuzzleVelocity = 20f;
    
    [SerializeField]
    protected GameObject BallPrefab;

	[SerializeField]
	protected Transform BarrelTransform;

    protected System.Collections.Generic.List<Ballberring> Balls;

	protected InputSystem_Actions Inputs;

    protected Camera GameCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Start");

        // Setup input actions
        Inputs = new();
        Inputs.Enable();
        Inputs.Player.FireAction.performed += Fire;

        // Retrieve GameCamera
        GameCamera = FindFirstObjectByType<Camera>();

        // Initialise Balls arraylist
        Balls = new();
    }

    // Update is called once per frame
    void Update()
    {
        // Point cannon at cursor
        Vector2 MouseScreenPosition = Mouse.current.position.ReadValue();
        Vector3 MouseWorldPosition = GameCamera.ScreenToWorldPoint(MouseScreenPosition);
        Vector2 MouseDirection = MouseWorldPosition - transform.position;
        transform.up = MouseDirection;
    }

    void Fire(InputAction.CallbackContext C)
    {
        if(Balls.Count <= 0)
        {
            Debug.Log("Fire");

            // Spawn in a ball prefab & set its velocity
            GameObject NewBall = Instantiate(BallPrefab, BarrelTransform.position, Quaternion.identity);
            NewBall.GetComponent<Rigidbody2D>().linearVelocity = MuzzleVelocity * transform.up;

		    // Add the Ball to the Balls arraylist
            Ballberring Ball = NewBall.GetComponent<Ballberring>();
            Ball.Player = this;
		    Balls.Add(Ball);

            Debug.Log($"Ball in play: {Balls.Count}");
        }
        else
        {
            Debug.Log($"Cannot fire!! {Balls.Count} balls are in play already.");
        }
    }

    public void KillBall(Ballberring Ball)
    {
        if(Balls.Contains(Ball))
        {
            Balls.Remove(Ball);
            Destroy(Ball.gameObject);
        }
    }
}

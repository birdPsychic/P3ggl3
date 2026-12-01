using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	[SerializeField]
	protected float MuzzleVelocity = 10f;
    
    [SerializeField]
    protected GameObject BallPrefab;

	[SerializeField]
	protected Transform BarrelTransform;

	protected InputSystem_Actions Inputs;

    protected Camera GameCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Start");

        Inputs = new();
        Inputs.Enable();
        Inputs.Player.FireAction.performed += Fire;

        GameCamera = FindFirstObjectByType<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 MouseScreenPosition = Mouse.current.position.ReadValue();
        Vector3 MouseWorldPosition = GameCamera.ScreenToWorldPoint(MouseScreenPosition);
        Vector2 MouseDirection = MouseWorldPosition - transform.position;
        transform.up = MouseDirection;
    }

    void Fire(InputAction.CallbackContext C)
    {
        Debug.Log("Fire");
        GameObject Ball = Instantiate(BallPrefab, BarrelTransform.position, Quaternion.identity);
        Ball.GetComponent<Rigidbody2D>().linearVelocity = MuzzleVelocity * transform.up;
    }
}

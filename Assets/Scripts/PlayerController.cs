using System;
using UnityEngine;

public class PlayerController : MonoBehaviour, IPlayer
{
    [SerializeField] private Animator animator; 
    [SerializeField] private float moveSpeed;

    private IGrass grass;
    
    void Start()
    {
        animator.SetBool(AnimatorParams.walk.ToString(), false);
        animator.SetBool(AnimatorParams.mow.ToString(), false);

        GameEvents.OnGrassTriggerEntered += OnGrassEntered;
        GameEvents.OnGrassTriggerExited += OnGrassExited;
    }

    private void OnDestroy()
    {
        GameEvents.OnGrassTriggerEntered -= OnGrassEntered;
        GameEvents.OnGrassTriggerExited -= OnGrassExited;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetBool(AnimatorParams.walk.ToString(), false);
            Mow();
            return;
        }
        var horizontalInput = Input.GetAxis("Horizontal");
        var verticalInput = Input.GetAxis("Vertical");

        if (horizontalInput != 0 || verticalInput != 0)
        {
            animator.SetBool(AnimatorParams.walk.ToString(), true);
            Move(horizontalInput, verticalInput);
            Rotate(horizontalInput, verticalInput);
        }

        if (horizontalInput == 0 && verticalInput == 0)
        {
            animator.SetBool(AnimatorParams.walk.ToString(), false);
        }
    }

    public void Move(float horizontalInput, float verticalInput)
    {
        var moveDirection = Vector3.right * horizontalInput + Vector3.forward * verticalInput;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    public void Rotate(float horizontalInput, float verticalInput)
    {
        var movementDirection = Vector3.right * horizontalInput + Vector3.forward * verticalInput;
        transform.rotation = Quaternion.LookRotation(movementDirection.normalized);
    }

    public void Mow()
    {
        animator.SetBool(AnimatorParams.mow.ToString(), true);
    }

    private void OnGrassEntered(IGrass grass)
    {
        this.grass = grass;
        Debug.Log("grass entered");
    }

    private void OnGrassExited(IGrass grass)
    {
        this.grass = null;
        Debug.Log("grass exited");
    }
}

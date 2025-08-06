using System;
using UnityEngine;

public class PlayerController : MonoBehaviour, IPlayer
{
    [SerializeField] private Animator animator;

    private IGrass grass;

    private bool CanMow => grass != null;
    private bool mowing;
    private float mowingTime;
    private float moveSpeed;
    private float mowSpeed;
    
    private PlayerConfig config => ConfigManager.Instance.GetPlayerConfig();
    
    void Start()
    {
        moveSpeed = config.BaseMoveSpeed + SaveManager.Instance.GetMoveSpeedLevel();
        mowSpeed = SaveManager.Instance.GetMowSpeedLevel() + 1;
        
        animator.SetBool(AnimatorParams.walk.ToString(), false);
        animator.SetBool(AnimatorParams.mow.ToString(), false);
        animator.SetFloat(AnimatorParams.walkSpeedMultiplier.ToString(), moveSpeed);
        animator.SetFloat(AnimatorParams.mowSpeedMultiplier.ToString(), mowSpeed);

        GameEvents.OnGrassTriggerEntered += OnGrassEntered;
        GameEvents.OnGrassTriggerExited += OnGrassExited;
        GameEvents.OnGrassDestroyed += OnGrassExited;
    }

    private void OnDestroy()
    {
        GameEvents.OnGrassTriggerEntered -= OnGrassEntered;
        GameEvents.OnGrassTriggerExited -= OnGrassExited;
        GameEvents.OnGrassDestroyed -= OnGrassExited;
    }

    void Update()
    {
        if (mowing)
        {
            mowingTime += Time.deltaTime;
            if (mowingTime >= config.BaseTimeToMow/mowSpeed)
            {
                GrassMowed();
            }
            return;
        }
        
        if (Input.GetKeyDown(KeyCode.Space) && CanMow)
        {
            animator.SetBool(AnimatorParams.walk.ToString(), false);
            Mow();
            return;
        }

        CheckMovingInput();
    }

    public void Move(float horizontalInput, float verticalInput)
    {
        var moveDirection = Vector3.right * horizontalInput + Vector3.forward * verticalInput;
        moveDirection.y = 0;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    public void Rotate(float horizontalInput, float verticalInput)
    {
        var movementDirection = Vector3.right * horizontalInput + Vector3.forward * verticalInput;
        Rotate(movementDirection);
    }

    public void Mow()
    {
        Rotate((grass as MonoBehaviour).transform.position - transform.position);
        animator.SetBool(AnimatorParams.mow.ToString(), true);
        mowing = true;
    }

    public void StopMowing()
    {
        animator.SetBool(AnimatorParams.mow.ToString(), false);
        mowing = false;
        mowingTime = 0;
    }

    private void OnGrassEntered(IGrass grass)
    {
        this.grass = grass;
    }

    private void OnGrassExited(IGrass grass)
    {
        this.grass = null;
    }
    
    private void GrassMowed()
    {
        GameEvents.InvokeGrassMowing(grass);
        StopMowing();
    }
    
    private void Rotate(Vector3 direction)
    {
        transform.rotation = Quaternion.LookRotation(direction.normalized);
    }

    private void CheckMovingInput()
    {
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
}

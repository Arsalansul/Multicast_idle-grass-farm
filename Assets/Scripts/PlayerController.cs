using System;
using UnityEngine;

public class PlayerController : MonoBehaviour, IPlayer
{
    [SerializeField] private Animator animator; 
    [SerializeField] private float moveSpeed;
    [SerializeField] private float mowSpeed;

    private IGrass grass;
    private ICashBox cashBox;

    private bool CanMow => grass != null;
    private bool CanCashOut => cashBox != null;
    private bool mowing;
    private float mowingTime;
    
    private const float BaseTimeToMow = 1.5f;
    
    void Start()
    {
        animator.SetBool(AnimatorParams.walk.ToString(), false);
        animator.SetBool(AnimatorParams.mow.ToString(), false);
        animator.SetFloat(AnimatorParams.walkSpeedMultiplier.ToString(), moveSpeed);
        animator.SetFloat(AnimatorParams.mowSpeedMultiplier.ToString(), mowSpeed);

        GameEvents.OnGrassTriggerEntered += OnGrassEntered;
        GameEvents.OnGrassTriggerExited += OnGrassExited;
        GameEvents.OnGrassDestroyed += OnGrassExited;
        GameEvents.OnCashBoxEntered += OnCashBoxEntered;
        GameEvents.OnCashBoxExited += OnCashBoxExited;
    }

    private void OnDestroy()
    {
        GameEvents.OnGrassTriggerEntered -= OnGrassEntered;
        GameEvents.OnGrassTriggerExited -= OnGrassExited;
        GameEvents.OnGrassDestroyed -= OnGrassExited;
        GameEvents.OnCashBoxEntered -= OnCashBoxEntered;
        GameEvents.OnCashBoxExited -= OnCashBoxExited;
    }

    void Update()
    {
        if (mowing)
        {
            mowingTime += Time.deltaTime;
            if (mowingTime >= BaseTimeToMow/mowSpeed)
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

        if (Input.GetKeyDown(KeyCode.C) && CanCashOut)
        {
            CashOutGrass();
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

    private void CashOutGrass()
    {
        cashBox.CashOutGrass();
        Debug.Log("Cash out grass");
    }

    private void OnCashBoxEntered(ICashBox cashBox)
    {
        this.cashBox = cashBox;
    }

    private void OnCashBoxExited(ICashBox cashBox)
    {
        this.cashBox = null;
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

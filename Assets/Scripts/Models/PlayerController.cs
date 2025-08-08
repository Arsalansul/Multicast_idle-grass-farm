using System.Linq;
using UnityEngine;

public class PlayerController : MonoBehaviour, ICharacter, IFarmer
{
    [SerializeField] private Animator animator;
    [SerializeField] private Scythe scythe;
    [SerializeField] private bool showScytheAngle;
    
    private float moveSpeed;

    private bool CanMow => scythe.SelectInCone().Count() > 0;
    private bool mowing;
    private float mowingTime;
    private float mowSpeed;
    
    private PlayerConfig config => ConfigManager.Instance.GetPlayerConfig();
    
    void Start()
    {
        moveSpeed = config.BaseMoveSpeed + SaveManager.Instance.GetMoveSpeedLevel();
        mowSpeed = SaveManager.Instance.GetMowSpeedLevel() + 1;

        UpdateScytheParams();
        
        animator.SetBool(AnimatorParams.walk.ToString(), false);
        animator.SetBool(AnimatorParams.mow.ToString(), false);
        animator.SetFloat(AnimatorParams.walkSpeedMultiplier.ToString(), moveSpeed);
        animator.SetFloat(AnimatorParams.mowSpeedMultiplier.ToString(), mowSpeed);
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

    public void Move(Vector3 moveDirection)
    {
        moveDirection.y = 0;
        transform.position += moveDirection.normalized * moveSpeed * Time.deltaTime;
    }
    
    public void Rotate(Vector3 direction)
    {
        transform.rotation = Quaternion.LookRotation(direction.normalized);
    }

    public void Mow()
    {
        var grasses = scythe.SelectInCone();
        animator.SetBool(AnimatorParams.mow.ToString(), true);
        mowing = true;
        GameEvents.InvokeGrassStartMowing(grasses.Select(g => g.GetComponent<IGrass>()), config.BaseTimeToMow/mowSpeed);
    }

    public void StopMowing()
    {
        animator.SetBool(AnimatorParams.mow.ToString(), false);
        mowing = false;
        mowingTime = 0;
    }

    public void SetMowLevel(int mowLevel)
    {
        scythe.SetDamageLevel(mowLevel);
    }
    
    public void SetRangeLevel(int rangeLevel)
    {
        scythe.SetRangeLevel(rangeLevel);
    }
    
    public void SetAngleLevel(int angleLevel)
    {
        scythe.SetAngleLevel(angleLevel);
    }
    
    private void GrassMowed()
    {
        GameEvents.InvokeGrassMowing(scythe.SelectInCone().Select(g => g.GetComponent<IGrass>()), scythe.Damage);
        StopMowing();
    }

    private void CheckMovingInput()
    {
        var horizontalInput = Input.GetAxis("Horizontal");
        var verticalInput = Input.GetAxis("Vertical");

        if (horizontalInput != 0 || verticalInput != 0)
        {
            animator.SetBool(AnimatorParams.walk.ToString(), true);
            Move(Vector3.right * horizontalInput + Vector3.forward * verticalInput);
            Rotate(Vector3.right * horizontalInput + Vector3.forward * verticalInput);
        }

        if (horizontalInput == 0 && verticalInput == 0)
        {
            animator.SetBool(AnimatorParams.walk.ToString(), false);
        }
    }

    public void UpdateScytheParams()
    {
        scythe.SetAngleLevel(SaveManager.Instance.GetScytheConeAngleLevel());
        scythe.SetRangeLevel(SaveManager.Instance.GetScytheRadiusLevel());
        scythe.SetDamageLevel(SaveManager.Instance.GetMowLevel());
    }
}

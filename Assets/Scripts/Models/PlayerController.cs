using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerController : MonoBehaviour, ICharacter, IFarmer
{
    [SerializeField] private Animator animator;
    [SerializeField] private Scythe scythe;
    [SerializeField] private MeshRenderer scytheAngle;
    
    private float moveSpeed;

    private bool CanTryMow => scythe.Grasses.Count > 0;
    private bool mowing;
    private float mowingTime;
    private float mowSpeed;
    
    private HashSet<Collider> grassesInCone;
    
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
        
        scytheAngle.gameObject.SetActive(config.ShowScytheAngle);

        grassesInCone = new HashSet<Collider>();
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
        
        if (Input.GetKeyDown(KeyCode.Space) && CanTryMow)
        {
            SelectGrassesInCone();

            if (grassesInCone.Count > 0)
            {
                animator.SetBool(AnimatorParams.walk.ToString(), false);
                Mow();
                return;
            }
            grassesInCone.Clear();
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
        UpdateScytheAngleShaderParams();
    }

    public void Mow()
    {
        animator.SetBool(AnimatorParams.mow.ToString(), true);
        mowing = true;
        GameEvents.InvokeGrassStartMowing(grassesInCone.Select(g => g.GetComponent<IGrass>()), config.BaseTimeToMow/mowSpeed);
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
        scytheAngle.transform.localScale = new Vector3(scythe.Range, 1, scythe.Range) * 2;
        scytheAngle.material.SetFloat("_Radius", scythe.Range);
    }
    
    public void SetAngleLevel(int angleLevel)
    {
        scythe.SetAngleLevel(angleLevel);
    }
    
    private void GrassMowed()
    {
        GameEvents.InvokeGrassMowing(grassesInCone.Select(g => g.GetComponent<IGrass>()), scythe.Damage);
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

    private void UpdateScytheParams()
    {
        SetRangeLevel(SaveManager.Instance.GetScytheRadiusLevel());
        SetAngleLevel(SaveManager.Instance.GetScytheConeAngleLevel());
        SetMowLevel(SaveManager.Instance.GetMowLevel());
        
        UpdateScytheAngleShaderParams();
    }

    private void UpdateScytheAngleShaderParams()
    {
        if (!config.ShowScytheAngle) return;
        
        var startAngle = transform.rotation.eulerAngles.y - scythe.Angle / 2;
        var endAngle = transform.rotation.eulerAngles.y + scythe.Angle / 2;
        startAngle = Mathf.Repeat(startAngle, 360);
        endAngle = Mathf.Repeat(endAngle, 360);
        scytheAngle.material.SetFloat("_StartAngle", startAngle);
        scytheAngle.material.SetFloat("_EndAngle", endAngle);
    }
    
    private void SelectGrassesInCone()
    {
        grassesInCone.Clear();

        var cosAngleThreshold = Mathf.Cos(scythe.Angle / 2 * Mathf.Deg2Rad);

        var cardinalDirections = new[] { Vector3.forward, Vector3.back, Vector3.right, Vector3.left };

        foreach (var grass in scythe.Grasses)
        {
            var toObj = grass.transform.position - transform.position;
            var distance = toObj.magnitude;

            var boxSize = (grass as BoxCollider).size;
            var boxSize2 = new Vector2(boxSize.x, boxSize.z);
            var radius = boxSize2.magnitude;
            // если, объект под нами
            if (distance < radius / 2)
            {
                grassesInCone.Add(grass);
                continue;
            }

            foreach (var dir in cardinalDirections)
            {
                toObj = grass.transform.position - transform.position + dir * radius / 2;
                float dotProduct = Vector3.Dot(transform.forward, toObj.normalized);

                // Проверяем, что объект находится внутри угла конуса
                if (dotProduct > cosAngleThreshold)
                {
                    grassesInCone.Add(grass);
                    break;
                }
            }
        }
    }
}

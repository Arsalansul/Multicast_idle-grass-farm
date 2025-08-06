using UnityEngine;

public class CashBox : MonoBehaviour, ICashBox
{
    private Material material;
    
    private Vector2 textureOffsetPosition_0;
    private Vector2 textureOffsetPosition_1;

    void Start()
    {
        material = GetComponent<MeshRenderer>().material;
        textureOffsetPosition_0 = Vector2.zero;
        textureOffsetPosition_1 = new Vector2(1.4f, 0);
    }
    
    void OnTriggerEnter(Collider other) 
    {
        if (other.tag == "Player")
        {
            GameEvents.InvokeCashBoxEntered(this);
            material.SetTextureOffset("_MainTex", textureOffsetPosition_1);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            GameEvents.InvokeCashBoxExited(this);
            material.SetTextureOffset("_MainTex", textureOffsetPosition_0);
        }
    }
    
    public void CashOutGrass()
    {
        GameEvents.InvokeGrassCashOut();
    }
}
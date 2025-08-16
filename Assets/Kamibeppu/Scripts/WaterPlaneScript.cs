using UnityEngine;

public class WaterPlaneScript : MonoBehaviour
{
    public Material waterMaterial;
    public Vector2 scrollSpeed = new Vector2(0.1f, 0.1f);

    void Update()
    {
        Vector2 offset = Time.time * scrollSpeed;
        waterMaterial.SetTextureOffset("_BumpMap", offset);
    }
}

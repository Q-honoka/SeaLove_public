using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    private GameObject player;
    private Vector3 pos;

    private void Start()
    {
        player = this.transform.parent.gameObject;
    }

    void Update()
    {
        if (CheckWall() == true)
        {
            this.transform.position = pos + player.transform.forward * 0.1f;
        }
        else
        {
            this.transform.localPosition = new Vector3(0, 1, -2.5f);
        }
    }

    bool CheckWall()
    {
        float dis = 1.35f;
        int layerMask = ~(1 << 3);

        Ray ray = new Ray(player.transform.position, this.transform.forward * -1.25f);
        Debug.DrawRay(ray.origin, ray.direction * dis);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, dis, layerMask))
        {
            pos = hit.point;
            return true;
        }

        return false;
    }
}

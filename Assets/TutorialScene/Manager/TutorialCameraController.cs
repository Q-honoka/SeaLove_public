using Mirror;
using UnityEditor.Rendering;
using UnityEngine;
//using static UnityEditor.PlayerSettings;

public class TutorialCameraController : MonoBehaviour
{
    GameObject player;

    void Update()
    {
        if (player == null)
            player = MyPlayerOb();
        else
        {
            Vector3 pos = CheckWall();
            if (pos != Vector3.zero)
            {
                this.transform.position = pos + player.transform.forward * 0.1f;
            }
            else
            {
                this.transform.localPosition = new Vector3(0, 1, -2.5f);
            }
        }
    }
    Vector3 CheckWall()
    {
        float dis = 1.35f;
        int layerMask = (1 << 7);

        Ray ray = new Ray(this.transform.position, this.transform.forward * -1.25f + this.transform.up * 0.5f);
        Debug.DrawRay(ray.origin, ray.direction * dis);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, dis, layerMask))
        {
            return hit.point;
        }

        return Vector3.zero;
    }

    GameObject MyPlayerOb()
    {
        GameObject[] myPlayer;
        myPlayer = GameObject.FindGameObjectsWithTag("Player");
        for(int i = 0;i < myPlayer.Length;i++)
        {
            if(myPlayer[i].GetComponent<NetworkIdentity>().isLocalPlayer == true)
                return myPlayer[i];
        }
        return null;
    }
}

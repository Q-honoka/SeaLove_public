using Mirror;
using UnityEngine;
//using static UnityEditor.PlayerSettings;

public class TutorialCameraController : MonoBehaviour
{
    public GameObject player;

    void Update()
    {
        if (player == null)
        {
            player = MyPlayerOb();
            this.transform.parent = player.transform;
            this.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            Vector3 pos = CheckWall(player);
            if (pos != Vector3.zero)
            {
                this.transform.position = pos + player.transform.forward * 0.1f;
            }
            else
            {
                this.transform.localPosition = new Vector3(0, 1, -2.5f);
                this.transform.localRotation = Quaternion.Euler(0, 0, 0);
            }
        }
    }

    Vector3 CheckWall(GameObject playerOb)
    {
        float dis = 1.35f;
        int layerMask = (1 << 7);

        Ray ray = new Ray(playerOb.transform.position, playerOb.transform.forward * -1.25f + playerOb.transform.up * 0.5f);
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

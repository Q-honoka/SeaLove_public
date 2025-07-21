using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    private GameObject cameraOb;
    private Vector3 pos;

    bool firstView;

    private void Start()
    {
        cameraOb = this.transform.Find("Camera").gameObject;
    }

    void Update()
    {
        if (firstView == false)
        {
            if (CheckWall() == true)
            {
                cameraOb.transform.position = pos + this.transform.forward * 0.1f;
            }
            else
            {
                cameraOb.transform.localPosition = new Vector3(0, 1, -2.5f);
            }
        }
    }

    bool CheckWall()
    {
        float dis = 1.35f;
        int layerMask = (1 << 7);

        Ray ray = new Ray(this.transform.position, this.transform.forward * -1.25f + this.transform.up * 0.5f);
        Debug.DrawRay(ray.origin, ray.direction * dis);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, dis, layerMask))
        {
            pos = hit.point;
            return true;
        }

        return false;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.transform.tag == "CameraAngleChange")
        {
            cameraOb.transform.localPosition = new Vector3(0, 0.2f, 0.2f);
            firstView = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.tag == "CameraAngleChange")
        {
            firstView = false;
        }
    }
}

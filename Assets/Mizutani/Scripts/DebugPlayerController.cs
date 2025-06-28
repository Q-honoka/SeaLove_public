using UnityEngine;

public class DebugPlayerController : MonoBehaviour
{
    [SerializeField] private bool debug;

    [SerializeField] private float rotSpeed;

    [SerializeField] private float speed;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (debug)
            DebugController();
    }

    void DebugController()
    {
        Vector3 rot = this.transform.eulerAngles;
        if (Input.GetKey(KeyCode.W))
        {
            this.transform.position = new Vector3(rot.x - rotSpeed, rot.y, rot.z);
        }
        if (Input.GetKey(KeyCode.S))
        {
            this.transform.position = new Vector3(rot.x + rotSpeed, rot.y, rot.z);
        }
        if (Input.GetKey(KeyCode.A))
        {
            this.transform.position = new Vector3(rot.x, rot.y - rotSpeed, rot.z);
        }
        if (Input.GetKey(KeyCode.D))
        {
            this.transform.position = new Vector3(rot.x, rot.y + rotSpeed, rot.z);
        }
        if(Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(this.transform.forward * speed);
        }
    }
}

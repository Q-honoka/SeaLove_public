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
            this.transform.rotation = Quaternion.Euler(rot.x - rotSpeed, rot.y, rot.z);
        }
        if (Input.GetKey(KeyCode.S))
        {
            this.transform.rotation = Quaternion.Euler(rot.x + rotSpeed, rot.y, rot.z);
        }
        if (Input.GetKey(KeyCode.A))
        {
            this.transform.rotation = Quaternion.Euler(rot.x, rot.y - rotSpeed, rot.z);
        }
        if (Input.GetKey(KeyCode.D))
        {
            this.transform.rotation = Quaternion.Euler(rot.x, rot.y + rotSpeed, rot.z);
        }
        if(Input.GetKey(KeyCode.Space))
        {
            transform.position += transform.forward * speed * Time.deltaTime;
        }
    }
}

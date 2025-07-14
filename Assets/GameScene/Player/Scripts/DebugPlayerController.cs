using UnityEngine;

public class DebugPlayerController : MonoBehaviour
{
    [SerializeField] private bool debug;

    [SerializeField] private float rotSpeed = 1;

    [SerializeField] private float speed = 2;

    private PlayerAnimationController anController;
    private Rigidbody rb;
    private bool run;

    void Start()
    {
        anController = GetComponent<PlayerAnimationController>();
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
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(this.transform.forward * speed * 200);
            run = true;
        }

        if (run == true)
        {
            if (rb.velocity.magnitude < 1)
                rb.AddForce(this.transform.forward * speed);
        }

        if (rb.velocity.magnitude != 0)
            anController.Run();
        else
            anController.Stop();
    }
}

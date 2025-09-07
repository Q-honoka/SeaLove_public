using Mirror;
using System.Collections;
using UnityEngine;

public class PlayerAnimationController : NetworkBehaviour
{
    Rigidbody rb;
    Animator antor;

    private void Awake()
    {
        StartCoroutine(SetSkin());
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (isLocalPlayer == false)
        {
            if (antor == null) { return; }
            if (rb.velocity.magnitude != 0)
                antor.SetBool("Run", true);
            else
                antor.SetBool("Run", false);
        }
    }

    public void Run()
    {
        if (antor != null)
            antor.SetBool("Run", true);
    }

    public void Stop()
    {
        if (antor != null)
            antor.SetBool("Run", false);
    }

    public void Get()   // 9/7’Ç‹L
    {
        if (antor != null)
            antor.SetTrigger("Get");
    }

    public void Stun()  // 9/7’Ç‹L
    {
        if (antor != null)
            antor.SetTrigger("Stun");
    }

    IEnumerator SetSkin()
    {
        NetPlayerController netPlayerController = GetComponent<NetPlayerController>();
        int id = 0;

        do
        {
            id = netPlayerController.playerId;
            yield return null;
        } while (id == 0);

        if (id == 1)
        {
            this.transform.Find("LoveSkin").gameObject.SetActive(true);
            this.transform.Find("SeaSkin").gameObject.SetActive(false);

            antor = this.transform.GetChild(0).GetComponentInChildren<Animator>();
        }
        else if (id == 2)
        {
            this.transform.Find("LoveSkin").gameObject.SetActive(false);
            this.transform.Find("SeaSkin").gameObject.SetActive(true);

            antor = this.transform.GetChild(1).GetComponentInChildren<Animator>();
        }

        yield return null;
    }
}

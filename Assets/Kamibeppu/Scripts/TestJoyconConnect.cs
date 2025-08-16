using System.Collections.Generic;
using UnityEngine;

public class TestJoyconConnect : MonoBehaviour
{
    public Vector3 gyro;

    private List<Joycon> joycons;
    private Joycon joyconR;
    private Joycon joyconL;

    // Start is called before the first frame update
    void Start()
    {
        // joyconÇÃéÊìæ
        joycons = JoyconManager.Instance.j;
        if (joycons == null || joycons.Count <= 0)
        {
            Debug.Log("joyconÇ™éÊìæÇ≈Ç´Ç»Ç¢");
            return;
        }

        joyconL = joycons.Find(j => j.isLeft);
        joyconR = joycons.Find(j => !j.isLeft);
        Debug.Log("joyconê⁄ë±ê¨å˜");
    }

    // Update is called once per frame
    void Update()
    {
        if(joycons.Count < 0 || joyconL == null || joyconR == null)
        {
            Debug.Log("joyconÇ™ê⁄ë±Ç≥ÇÍÇƒÇ¢Ç»Ç¢");
            return;
        }

        Debug.Log("joyconê⁄ë±çœÇ›");

        gyro = joyconL.GetGyro();
    }
}

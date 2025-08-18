using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private List<Joycon> joycons;
    private Joycon joyconR;
    private Joycon joyconL;

    void Start()
    {
        // joycon‚Ìæ“¾
        joycons = JoyconManager.Instance.j;
        if(joycons.Count <= 0 || joycons == null)
        {
            Debug.LogWarning("joycon‚ªæ“¾‚Å‚«‚È‚¢");
            return;
        }

        joyconL = joycons.Find(j => j.isLeft);
        joyconR = joycons.Find(j => !j.isLeft);
    }

    void Update()
    {
        if(joyconL == null || joyconR == null)
        {
            Debug.LogWarning("joycon‚ªÚ‘±‚³‚ê‚Ä‚¢‚È‚¢");
            return;
        }


    }

    /// <summary>
    /// ƒf[ƒ^‚Ìæ“¾ŠÖ”
    /// </summary>
    /// <returns></returns>
    private bool InputData()
    {


        return false;
    }
}

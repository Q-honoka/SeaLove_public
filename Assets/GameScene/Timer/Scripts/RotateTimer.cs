using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateTimer : MonoBehaviour
{

    void Start()
    {
        
    }

    void Update()
    {
        // 360度を60秒で回る 1秒に360/60=60度まわす
        // 6 * Time.deltaTime;
        //チュートリアル画面で30秒を一回転にしたい場合は12 * Time.deltaTime
        float rotateValue = 6 * Time.deltaTime;

        transform.Rotate(new Vector3(0f, 0f, -rotateValue));
    }
}

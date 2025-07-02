using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    public float myDeltaTime;

    void Update()
    {
        myDeltaTime = Time.deltaTime;
    }
}

using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    public float myDeltaTime;

    void Start()
    {
        
    }

    void Update()
    {
        myDeltaTime = Time.deltaTime;
    }
}

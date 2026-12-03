using UnityEngine;

public class SpawnTimer : MonoBehaviour
{
    public float interval = 2f;
    float timer = 0f;
    int count = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer -= interval;
            count++;
            Debug.Log("스폰" + count);
        }
    }
}

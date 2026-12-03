using UnityEngine;
using System.Collections;
public class WaveTimer : MonoBehaviour
{
    public float waveTime = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        for (int wave = 1; wave <= 3; wave++)
        {
            Debug.Log("웨이브 " + wave + " 시작");
            yield return new WaitForSeconds(waveTime);
        }
        Debug.Log("모든 웨이브 끝");
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}

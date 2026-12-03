using UnityEngine;

public class InheritPractice : MonoBehaviour
{
    [ContextMenu("상속 실습")]
    void UseItems()
    {
        Item stone = new Item();
        stone.name = "돌";
        Potion potion = new Potion();
        potion.name = "빨간 물약";
        potion.heal = 30;
        stone.Use();
        potion.Use();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

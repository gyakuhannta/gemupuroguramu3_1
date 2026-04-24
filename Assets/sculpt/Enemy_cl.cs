using UnityEngine;

public class Enemy_cl : MonoBehaviour
{

    [SerializeField] int dameglt=3;
    int damegct = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy") 
        {
            dameglt--;
            Debug.Log("ダメージ");

        }

    }
    // Update is called once per frame
    void Update()
    {
        if (dameglt <damegct) 
        {
            Debug.Log("ゲームオーバー");
        }

    }
}

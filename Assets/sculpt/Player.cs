using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float jumpSpeed;
    [SerializeField] int jampct=2;//最大ジャンプ回数
    [SerializeField] Vector2 kickwoll;//壁キックの移動値
    int janptl=0;//現在のジャンプ回数
    PlayerInput playerInput;
    Rigidbody2D rb;
    bool isguraund;//着地判定フラグ
    bool iswoll=false;//壁フラグ   
    public bool janpon=true;//ジャンプ機能使用
    public bool moveon=true;//キャラクター移動使用
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
        isguraund = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
 
        if (collision.gameObject.tag == "woll") //壁判定処理
        {
            Debug.Log("壁です");
            iswoll=true;
            isguraund = false;
            
        }
        else if (collision.gameObject.tag == "Guraund")//着地判定処理
        {
            iswoll=false;//地面にいる時は壁キック不可

            isguraund = true;
            janptl = 0;

        }
    }
    // Update is called once per frame
    void Update()
    {
        if (moveon == true)//移動処理
        {
            var move = playerInput.actions["Move"].ReadValue<Vector2>();

            rb.linearVelocityX = move.x * speed;

            if (move.x < 0)
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
           
            }
            else if (move.x > 0) 
            { 
                transform.eulerAngles = new Vector3(0, 0, 0);
            }
          

            if (janpon == true)//ジャンプ処理
            {
                if (janptl < jampct)
                {

                    
                   if (playerInput.actions["Jump"].WasPressedThisFrame()&&isguraund==true)
                    {
                        rb.linearVelocity = new Vector2(speed,jumpSpeed);
                        janptl++;
                    }

                }
            }
        }
    }
}

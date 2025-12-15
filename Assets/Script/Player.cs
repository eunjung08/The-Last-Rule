using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    public Vector2 inputVec;
    Rigidbody2D rigid;
    Quaternion rotation;

    public float speed = 3;
    bool ViewRight = true;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        inputVec.x = Input.GetAxisRaw("Horizontal");
        inputVec.y = Input.GetAxisRaw("Vertical");

        ViewTurn();
    }

    private void FixedUpdate()
    {
        Vector2 nextVec = inputVec.normalized * speed * Time.fixedDeltaTime;
        rigid.MovePosition(rigid.position + nextVec);
    }

    void ViewTurn()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (ViewRight)
            {
                ViewRight = false;
                rotation.y = -180;
                transform.rotation = rotation;
            }
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            if (!ViewRight)
            {
                ViewRight = true;
                rotation.y = 0;
                transform.rotation = rotation;
            }
        }
    }
}

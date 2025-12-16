using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{

    Quaternion rotation;        //방향
    bool ViewRight = true;      //바라보는 방향

    //체력
    public int hp = 10;

    void Update()
    {
        ViewTurn();
    }


    public void Damage(int Damage)
    {
        hp-= Damage;
        if (hp <= 0)
        {
            hp = 0;
            this.gameObject.SetActive(false);
            Time.timeScale = 0;
        }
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

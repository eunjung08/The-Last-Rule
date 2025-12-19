using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    Quaternion rotation;        // 방향
    bool ViewRight = true;      // 바라보는 방향

    // 체력
    public int hp = 10;

    // 데미지 관련
    public bool isDamage = false;
    public SpriteRenderer sprite;

    bool isTouchEnemy = false;  // 적과 닿아있는지

    public int currentExp = 0;     // 경험치
    public int level = 1;   //레벨

    void Update()
    {
        ViewTurn();

        if (currentExp >= 5)
        {
            currentExp = 0;
            level++;
        }
    }

    IEnumerator DamageCoroutine(int damage)
    {
        isDamage = true;

        hp -= damage;
        sprite.color = Color.red;

        // 🔥 여기서 바로 죽음 판정
        if (hp <= 0)
        {
            hp = 0;
            StopAllCoroutines();     // 데미지 루프 중단
            gameObject.SetActive(false);
            Time.timeScale = 0;
            yield break;
        }

        yield return new WaitForSeconds(0.5f);
        sprite.color = Color.white;

        yield return new WaitForSeconds(0.5f);
        isDamage = false;

        // 아직 적에 닿아있으면 다시 데미지
        if (isTouchEnemy)
        {
            StartCoroutine(DamageCoroutine(damage));
        }
    }

    public void Damage(int damage)
    {
        if (!isDamage)
        {
            StartCoroutine(DamageCoroutine(damage));
        }
    }

    void ViewTurn()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (ViewRight)
            {
                ViewRight = false;
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            if (!ViewRight)
            {
                ViewRight = true;
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        }
    }

    public void giveExp(int exp)
    {
        currentExp += exp;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy_1"))
        {
            isTouchEnemy = true;
            Damage(3);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy_1"))
        {
            isTouchEnemy = false;
        }
    }
}

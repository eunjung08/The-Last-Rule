using System.Collections;
using System.ComponentModel;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    // 체력
    public int hp = 10;

    // 데미지 관련
    public bool isDamage = false;
    public SpriteRenderer sprite;

    bool isTouchSword = false;  // 적과 닿아있는지

    public Player player;

    Rigidbody2D rigid;
    public float speed = 2.5f;
    public Rigidbody2D target;

    // 생존 여부
    public bool live = false;

    // 타켓팅 여부
    public bool targeting = false;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        live = true;
    }
    void Update()
    {
        if (GameManager.instance.startTargeting)
        {
            target = GameManager.instance.playerObj.GetComponent<Rigidbody2D>();
            targeting = true;
        }
    }

    void FixedUpdate()
    {
        if (!live)
        {
            return;
        }

        if (targeting)
        {
            Vector2 dirVec = target.position - rigid.position;
            Vector2 nextVec = dirVec.normalized * speed * Time.fixedDeltaTime;
            rigid.MovePosition(rigid.position + nextVec);
            rigid.velocity = Vector2.zero;
        }
    }

    void LateUpdate()
    {
        if (!live)
        {
            return;
        }
        if (targeting)
        {
            sprite.flipX = target.position.x > rigid.position.x;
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
            GameManager.instance.killEnemy++;
            player.giveExp(3);
            yield break;
        }

        yield return new WaitForSeconds(0.5f);
        sprite.color = Color.white;

        yield return new WaitForSeconds(0.5f);
        isDamage = false;

        // 아직 적에 닿아있으면 다시 데미지
        if (isTouchSword)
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Sword"))
        {
            isTouchSword = true;
            Damage(3);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Sword"))
        {
            isTouchSword = false;
        }
    }

    public void Targeting()
    {
    }
}

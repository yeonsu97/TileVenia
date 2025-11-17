using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 20f;
    Rigidbody2D myRigidbody;
    PlayerMovement player;
    float xSpeed;


    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<PlayerMovement>(); //플레이어를 찾고,
        xSpeed = player.transform.localScale.x * bulletSpeed;
    }


    void Update()
    {
        myRigidbody.velocity = new Vector2(xSpeed, 0f);
    }

    void OnTriggerEnter2D(Collider2D other) //이 함수는 이 총알의 콜라이더(Collider)가 "Is Trigger" (트리거)로 설정되어 있고, 다른 콜라이더와 @겹쳤을 때 실행됩니다.
    {
        if(other.tag == "Enemy") //총알과 부딪힌 other(다른 오브젝트)의 태그(Tag)가 "Enemy"인지 확인합니다.
        {
            Destroy(other.gameObject); // 만약 "Enemy" 태그가 맞다면, 그 적 오브젝트(other.gameObject, 즉 @겹친 오브젝트 제거)를 파괴합니다.
        }
        Destroy(gameObject); //적을 맞혔든 아니든(if문 밖), 트리거에 닿은 것이 확인되면 총알 자신(gameObject)을 파괴합니다.@ 이 스크립트가 들어간 오브젝트 파괴
    }

    void OnCollisionEnter2D(Collision2D other) //이 함수는 이 총알의 콜라이더가 트리거가 아닐 때 (즉, 물리적 형태가 있을 때) 다른 콜라이더와 @"부딪혔을" 때 실행됩니다.
    {
        Destroy(gameObject); //어떤 물체든(예: 벽, 바닥 등) 물리적으로 부딪히면 총알 자신을 파괴합니다.
    }
}

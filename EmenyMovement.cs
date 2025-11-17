using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmenyMovement : MonoBehaviour
{

    [SerializeField] float moveSpeed = 1f;
    Rigidbody2D myRigidbody;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        myRigidbody.velocity = new Vector2(moveSpeed, 0f); // 무브스피드가 1이므로 오른쪽으로 계속 이동한다.
    }

    void OnTriggerExit2D(Collider2D other) //어떤 오브젝트가 나의 @"트리거 영역 밖으로 나갔을 때" 실행되는 함수, @아무 콜리전이나 겹쳐져있던게 벗어나면 실행!
                                           // 앞에 아주 작고 긴 박스 콜라이더가 있는데 이게 벽과 바닥 콜라이더를 벗어나면 함수 작동!
    {
        moveSpeed = -moveSpeed; // 오른쪽 이동에서 왼쪽 이동으로 변경
        FlipEnemyFacing(); // 스프라이트도 왼쪽으로 돌림
    }

    void FlipEnemyFacing()
    {
        transform.localScale = new Vector2(-Mathf.Sign(myRigidbody.velocity.x), 1f); // Sign: 양수는 +1, 음수는 -1
    }
}

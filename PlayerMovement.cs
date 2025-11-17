using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float runSpeed = 10f;
    [SerializeField] float jumpSpeed = 25f;
    [SerializeField] float climbSpeed = 5f;
    [SerializeField] Vector2 deathKick = new Vector2 (10f, 10f);
    [SerializeField] GameObject bullet;
    [SerializeField] Transform gun;

    Vector2 moveInput;
    Rigidbody2D myRigidbody;
    Animator myAnimator;
    CapsuleCollider2D myBodyCollider;
    BoxCollider2D myFeetCollider;
    float gravityScaleAtStart;

    bool isAlive = true;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        myBodyCollider = GetComponent<CapsuleCollider2D>();
        myFeetCollider = GetComponent<BoxCollider2D>();
        gravityScaleAtStart = myRigidbody.gravityScale;
    }


    void Update()
    {
        if (!isAlive) // 만약 살아있지 않다면 그냥 리턴
        {
            return;
        }

        Run();
        FlipSprite();
        ClimbLadder();
        Die();
    }

    void OnFire(InputValue value)
    {
        if (!isAlive)
        {
            return;
        }

        Instantiate(bullet, gun.position, transform.rotation);
        // bullet (무엇을 복제할 것인가?) 이것은 '원본' 또는 **'설계도'**입니다.
        // gun.position (어디에 생성할 것인가?) 이것은 **'생성 위치'**입니다.
        // transform.rotation (어떤 방향으로 생성할 것인가?) 이것은 **'생성 방향(회전값)'**입니다.  여기서 transform은 이 PlayerMovement 스크립트가 붙어있는 플레이어 자신의 Transform을 의미합니다. 새로 만들 총알의 회전값을 플레이어의 현재 회전값과 동일하게 맞춰라"
    }


    void OnMove(InputValue value) // 인풋 시스템 타입이 Value이여서, 값이 계속 입력됨.
    {
        if (!isAlive)
        {
            return;
        }

        moveInput = value.Get<Vector2>();
        Debug.Log(moveInput);
    }

    void OnJump(InputValue value) // 인풋 시스템 타입이 버튼이여서, 눌리면 작동함
    {
        if (!isAlive)
        {
            return;
        }

        if (!myFeetCollider.IsTouchingLayers(LayerMask.GetMask("Ground"))) // 만약 땅과 닿지 않았다면 그냥 리턴
        {
            return;
        }

        if (value.isPressed)
        {
            myRigidbody.velocity += new Vector2 (0f, jumpSpeed);
        }
    }


    void Run()
    {
        Vector2 playerVelocity = new Vector2(moveInput.x * runSpeed, myRigidbody.velocity.y);
        myRigidbody.velocity = playerVelocity;

        bool playerHasHorizontalSpeed = Mathf.Abs(myRigidbody.velocity.x) > Mathf.Epsilon; // Abs: 절대값 변환, Epsilon: 0 의미,, 움직이면 참, 아니면 불
        myAnimator.SetBool("isRunning", playerHasHorizontalSpeed);
    }

    void FlipSprite()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(myRigidbody.velocity.x) > Mathf.Epsilon; // Abs: 절대값 변환, Epsilon: 0 의미

        if (playerHasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(myRigidbody.velocity.x), 1f); // Sign: 양수는 +1, 음수는 -1
        }
    }

    void ClimbLadder()
    {
        if (!myFeetCollider.IsTouchingLayers(LayerMask.GetMask("Climbing"))) // 만약 '사다리'과 닿지 않았다면 그냥 리턴
        {
            myRigidbody.gravityScale = gravityScaleAtStart; //사다리와 닿지 않았다면 시작 중력 적용
            myAnimator.SetBool("isClimbing", false);
            return;
        }

        Vector2 climbVelocity = new Vector2 (myRigidbody.velocity.x, moveInput.y * climbSpeed);
        myRigidbody.velocity = climbVelocity;
        myRigidbody.gravityScale = 0f;

        bool playerHasVerticalSpeed = Mathf.Abs(myRigidbody.velocity.y) > Mathf.Epsilon; // Abs: 절대값 변환, Epsilon: 0 의미,, 움직이면 참, 아니면 불
        myAnimator.SetBool("isClimbing", playerHasVerticalSpeed); // 사다리와 닿았지만 수직적인 움직임이 있으면 참, 없으면 거짓
    }

    void Die()
    {
        if (myBodyCollider.IsTouchingLayers(LayerMask.GetMask("enemies", "Hazards")))
        {
            isAlive = false;
            myAnimator.SetTrigger("Dying");
            myRigidbody.velocity = deathKick;
            FindObjectOfType<GameSession>().ProcessPlayerDeath();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPickUp : MonoBehaviour
{
    [SerializeField] AudioClip coinPickupSFX;
    [SerializeField] int poointsForCoinPicup = 100;

    bool wasCollected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && !wasCollected)
        {
            wasCollected = true;
            FindObjectOfType<GameSession>().AddToScore(poointsForCoinPicup);
            AudioSource.PlayClipAtPoint(coinPickupSFX, Camera.main.transform.position); // 2D 게임이라서 코인에서 소리가 나는게 아니라 카메라 시점에서 나서 설정
            gameObject.SetActive(false); // 이미 wasCollected 조건 걸어서 없어도 되긴 함.
            Destroy(gameObject);
        }
    }
}

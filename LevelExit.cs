using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 1f; //다음 레벨로 넘어가기 전 대기 시간을 설정합니다.

    void OnTriggerEnter2D(Collider2D other) // other 이기 때문에 몬스터도 포함이다.
    {
        if (other.tag == "Player")
        {
            StartCoroutine(LoadNextLevel()); //닿는 순간 바로 씬을 바꾸지 않고, StartCoroutine을 사용하여 LoadNextLevel이라는 코루틴 함수를 실행합니다. (@지연 시간을 주기 위함)
        }
        
    }

    IEnumerator LoadNextLevel() //이 함수가 실제 레벨 이동 로직을 담당하는 **코루틴(Coroutine)**입니다., 시간을 멈추거나 대기할 수 있는 특수한 함수(코루틴)를 정의합니다.
    {
        yield return new WaitForSecondsRealtime(levelLoadDelay); //설정해둔 levelLoadDelay(1초)만큼 대기합니다., 여기서 코드가 잠시 멈춥니다. 위에서 설정한 levelLoadDelay(1초)만큼 기다린 뒤, 다음 줄을 실행합니다.
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex; //현재 활성화된 씬의 번호(Index)를 가져옵니다.
        int nextSceneIndex = currentSceneIndex + 1; //현재 번호에 1을 더해 다음 씬 번호를 계산합니다.

        if (nextSceneIndex == SceneManager.sceneCountInBuildSettings) //무한 루프 로직: 계산된 다음 씬 번호가 전체 씬의 개수와 같은지 확인합니다.
        {
            nextSceneIndex = 0; //마지막 씬이라면 다음 씬 번호를 **0번(첫 번째 씬)**으로 되돌립니다.
        }

        FindObjectOfType<ScenePersist>().ResetScenePersist();
        SceneManager.LoadScene(nextSceneIndex); //최종적으로 결정된 번호의 씬을 불러옵니다.
    }
}

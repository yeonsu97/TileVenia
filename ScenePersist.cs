using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScenePersist : MonoBehaviour 
{
    void Awake() // 유니티 싱글턴 , 전체 게임 속에서 오직 하나만 존재하며, 어디서든 쉽게 불러올 수 있는 객체"를 만드는 방법
    {
        int ScenePersists = FindObjectsOfType<ScenePersist>().Length; // 1. 현재 씬에 'GameSession' 컴포넌트가 몇 개 있는지 찾습니다.
        if (ScenePersists > 1) // 2. 만약 1개보다 많다면 (즉, 이미 DontDestroyOnLoad로 유지된 GameSession이 있는데 새로 또 생성되려 한다면)
        {
            Destroy(gameObject); // 3. 새로 생성된 자기 자신을 파괴합니다.
        }
        else // 4. 1개뿐이라면 (최초의 GameSession이라면)
        {
            DontDestroyOnLoad(gameObject); // 5. 이 오브젝트를 씬이 바뀌어도 파괴되지 않도록 설정합니다.
        }
    }

    public void ResetScenePersist()
    {
        Destroy(gameObject);
    }
}

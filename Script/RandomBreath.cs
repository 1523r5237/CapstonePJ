using UnityEngine;

public class RandomBreath : MonoBehaviour
{
    // 시작할 때 애니메이션 속도도 랜덤으로 줄지 결정 (선택사항)
    public bool randomizeSpeed = false;

    void Start()
    {
        Animator anim = GetComponent<Animator>();

        // 1. 시작 타이밍 섞기 (핵심!)
        // Play(상태이름해시, 레이어, 시작시간0~1)
        // 0은 "기본 상태(Idle)", -1은 "기본 레이어", Random.value는 "0.0 ~ 1.0 랜덤"
        anim.Play(0, -1, Random.value);

        // 2. 속도도 미세하게 다르게 하기 (선택)
        // 남들은 1초에 1번 쉬는데 나는 0.9초, 쟤는 1.1초에 쉼 -> 절대 박자가 안 겹침
        if (randomizeSpeed)
        {
            anim.speed = Random.Range(0.8f, 1.2f);
        }
    }
}

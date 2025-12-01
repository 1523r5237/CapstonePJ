using UnityEngine;
using System.Collections;

public class CharacterEffect : MonoBehaviour
{
    public GameObject idleSprite;
    public GameObject attackSprite;

    public float attackDuration = 0.1f;

    private void Start()
    {
        // 초기 상태 : idle 켜고 attack 끄기
        idleSprite.SetActive(true);
        attackSprite.SetActive(false);
        Debug.Log("이펙트준비완료");
    }


    public IEnumerator PlayAttackMotion()
    {
        Debug.Log("PlayAttackMotion 시작");

        idleSprite.SetActive(false);
        attackSprite.SetActive(true);
        Debug.Log("공격 이미지 활성화");

        Debug.Log("대기 시작");
        yield return new WaitForSeconds(0.6f);
        Debug.Log("대기 종료");

        idleSprite.SetActive(true);
        attackSprite.SetActive(false);
        Debug.Log("공격 이미지 비활성화");
    }
}

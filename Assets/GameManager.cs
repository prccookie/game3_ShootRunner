using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text message;
    public Text scoreTX;
    public Text damagedTX;

    public int missile = 0; //メッセージ進行フラグ、Shinkouオブジェクトで増加、3以上でミサイル装備
    public int score = 0; //
    public int damaged = 0; //
    public bool boss = false; //ボスフラグ、ONになるとスクロール停止
    public bool clear = false; //ボス撃破フラグ、ONになると取り巻き全滅、自機操作不可
    public bool exit = false; //ボス撃破フラグ2、ONになると自機が中央後ろへ移動
    public bool ending = false; //ボス撃破フラグ3、ONになると自機がエンディング用自機に入れ替わってから画面外へ消えていく
    public bool isFalled = false; //
    public bool isDameged = false; //
    public bool muteki = false; //

    public GameObject endingPlayer; //エンディング用自機
    public GameObject mutekiYUKA; //復帰時用床

    // Start is called before the first frame update
    void Start()
    {
        message = GameObject.Find("TEXTmessage").GetComponent<Text>();
        scoreTX = GameObject.Find("TEXTscore").GetComponent<Text>();
        damagedTX = GameObject.Find("TEXTdamaged").GetComponent<Text>();
        endingPlayer.SetActive(false);
        mutekiYUKA.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!muteki)
        {
            mutekiYUKA.SetActive(false);
        }
        if (ending)
        {
            message.text = "　C o n g r a t u l a t i o n　";
            endingPlayer.SetActive(true);
        }
        else if (muteki)
        {
            message.text = "次は気をつけてください";
            mutekiYUKA.SetActive(true);
        }
        else if (isDameged)
        {
            message.text = "うわああぁぁ";
        }
        else if (isFalled)
        {
            message.text = "あれええぇぇ";
        }
        else if (clear)
        {
            message.text = "やりました、ボスを倒しました";
        }
        else if (boss)
        {
            message.text = "バリケード、そして球体部へ攻撃を";
        }
        else if (missile >= 6)
        {
            message.text = "大型熱源接近！ボス出現です";
        }
        else if (missile >= 5)
        {
            message.text = "側面からも迫ってきています";
        }
        else if (missile >= 4)
        {
            message.text = "曲射弾なら障害物越しに攻撃できます";
        }
        else if (missile >= 3)
        {
            message.text = "曲射弾を発射できるようになりました";
        }
        else if (missile >= 2)
        {
            message.text = "ジャンプして障害物を飛び越えてください";
        }
        else if (missile >= 1)
        {
            message.text = "Zで攻撃、Spaceでジャンプできます";
        }
        scoreTX.text = ""+ score;
        damagedTX.text = ""+ damaged;
    }
}

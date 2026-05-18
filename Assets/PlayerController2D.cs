using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [Header("アイテム設定")]
    public string item1Name = "Item1";
    public string item2Name = "Item2";

    private bool hasItem1 = false;
    private bool hasItem2 = false;

    private bool gameCleared = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameCleared) return;

        // アイテム取得
        if (other.gameObject.name == item1Name)
        {
            hasItem1 = true;
            Destroy(other.gameObject);
            Debug.Log("アイテム1を取得");
        }
        else if (other.gameObject.name == item2Name)
        {
            hasItem2 = true;
            Destroy(other.gameObject);
            Debug.Log("アイテム2を取得");
        }

        // ゴールに触れた
        if (other.CompareTag("Finish"))
        {
            if (hasItem1 && hasItem2)
            {
                gameCleared = true;
                Debug.Log("ゲームクリア！");
            }
            else
            {
                Debug.Log("まだアイテムが揃っていません");
            }
        }
    }
}
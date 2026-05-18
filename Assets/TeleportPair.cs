using UnityEngine;

public class TeleportPair : MonoBehaviour
{
    public Transform target;        // テレポート先
    public Camera targetCamera;     // テレポート先のカメラ
    public float cooldown = 0.2f;   // 連続テレポート防止

    private bool canTeleport = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canTeleport) return;
        if (other.CompareTag("Player"))
        {
            Teleport(other);
        }
    }

    void Teleport(Collider2D player)
    {
        if (target == null || targetCamera == null) return;

        canTeleport = false;

        // プレイヤー移動
        player.transform.position = target.position;

        // カメラ切り替え
        Camera[] allCams = FindObjectsOfType<Camera>();
        foreach (Camera cam in allCams)
            cam.enabled = false;
        targetCamera.enabled = true;

        // 相手テレポートも一時無効化
        TeleportPair targetPair = target.GetComponent<TeleportPair>();
        if (targetPair != null)
        {
            targetPair.canTeleport = false;
            targetPair.Invoke(nameof(targetPair.ResetTeleport), cooldown);
        }

        Invoke(nameof(ResetTeleport), cooldown);
    }

    void ResetTeleport()
    {
        canTeleport = true;
    }

    
}

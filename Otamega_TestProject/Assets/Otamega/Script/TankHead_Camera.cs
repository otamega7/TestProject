using UnityEngine;

/// <summary>
/// 上キャラクター(leader)の位置・回転に一人称で同期するカメラ。
/// カメラ自体は子にしないで追随する。
/// </summary>
[RequireComponent(typeof(Camera))]
public class TankHead_Camera : MonoBehaviour
{
    [Header("連動するオブジェクトの設定")]
    public Transform target;              // 上キャラクター（肩車されている側）
    public Vector3 eyeOffset = new Vector3(0f, 0.15f, 0.05f); // 頭部ローカルの目線オフセット

    [Header("Update Timing")]
    public bool physicsFollow = false;    // 上キャラがFixedUpdateで動くならON

    [Header("Clip & FOV")]
    public float nearClip = 0.03f;
    public float fieldOfView = 60f;

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.nearClipPlane = nearClip;
        cam.fieldOfView = fieldOfView;
    }

    void LateUpdate()
    {
        if (physicsFollow) return;
        FollowNow();
    }

    void FixedUpdate()
    {
        if (!physicsFollow) return;
        FollowNow();
    }

    void FollowNow()
    {
        if (!target) return;

        // 位置：ターゲット位置 + ターゲットローカルでの目線オフセット
        Vector3 worldEye = target.TransformPoint(eyeOffset);
        transform.position = worldEye;

        // 回転：ターゲットの回転に一致（上キャラのI/P/O/L制御をそのまま反映）
        transform.rotation = target.rotation;

        // ロールを無効化したい場合（必要なときだけ有効化）
        // var e = transform.eulerAngles; transform.rotation = Quaternion.Euler(e.x, e.y, 0f);
    }
}

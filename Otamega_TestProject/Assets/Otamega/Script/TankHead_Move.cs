using UnityEngine;

public class TankHead_Move : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform leader;     // 下のオブジェクト
    public float yOffset = 2f;   // 肩車の高さ
    public bool physicsFollow = false;

    [Header("Rotation Control")]
    public float yawSpeed = 90f;   // I/P 用（水平回転）の速度
    public float pitchSpeed = 60f; // O/L 用（上下回転）の速度
    public float minPitch = -14f;  // 下限（下に14度）
    public float maxPitch = 20f;   // 上限（上に20度）

    float currentPitch = 0f; // 現在の上下角度

    void LateUpdate()
    {
        if (physicsFollow) return;
        FollowNow();
        HandleRotation();
    }

    void FixedUpdate()
    {
        if (!physicsFollow) return;
        FollowNow();
        HandleRotation();
    }

    void FollowNow()
    {
        if (!leader) return;

        // X/Zは下と同じ、Yはオフセットを維持
        Vector3 p = leader.position;
        p.y += yOffset;
        transform.position = p;
    }

    void HandleRotation()
    {
        // --- 水平回転（I=右 / P=左） ---
        if (Input.GetKey(KeyCode.I))
            transform.Rotate(Vector3.up, yawSpeed * Time.deltaTime, Space.World);

        if (Input.GetKey(KeyCode.P))
            transform.Rotate(Vector3.up, -yawSpeed * Time.deltaTime, Space.World);

        // --- 上下回転（O=上 / L=下） ---
        float pitchInput = 0f;
        if (Input.GetKey(KeyCode.L)) pitchInput = 1f;
        if (Input.GetKey(KeyCode.O)) pitchInput = -1f;

        if (pitchInput != 0f)
        {
            currentPitch += pitchInput * pitchSpeed * Time.deltaTime;
            currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

            // 水平(Yaw)は transform.rotation に保持、上下(Pitch)は子ローカル回転で実装するのが安定
            // → 今回は簡単に transform.localEulerAngles を直接書き換え
            Vector3 euler = transform.localEulerAngles;
            euler.x = currentPitch;
            transform.localEulerAngles = euler;
        }
    }
}

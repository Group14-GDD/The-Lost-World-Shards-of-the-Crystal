using UnityEngine;

public class AskarCameraFollow : MonoBehaviour
{
    public Transform Target;
    public float Cameraspeed = 6f;
    public Vector2 offset = new Vector2(1.5f, 0.5f);

    [Header("Level Boundaries")]
    public float minX = -5f;
    public float maxX = 25f;
    public float minY = 0f;
    public float maxY = 2f;

    void Start()
    {
        if (Target != null)
        {
            float startX = Mathf.Clamp(Target.position.x + offset.x, minX, maxX);
            float startY = Mathf.Clamp(Target.position.y + offset.y, minY, maxY);
            transform.position = new Vector3(startX, startY, -10f);
        }
    }

    void LateUpdate()
    {
        if (Target == null) return;

        Vector3 desiredPos = new Vector3(Target.position.x + offset.x, Target.position.y + offset.y, -10f);
        Vector3 smoothedPos = Vector3.Lerp(transform.position, desiredPos, Cameraspeed * Time.deltaTime);

        float clampX = Mathf.Clamp(smoothedPos.x, minX, maxX);
        float clampY = Mathf.Clamp(smoothedPos.y, minY, maxY);

        transform.position = new Vector3(clampX, clampY, -10f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, 0f);
        Vector3 size = new Vector3(Mathf.Abs(maxX - minX), Mathf.Abs(maxY - minY), 0f);
        Gizmos.DrawWireCube(center, size);
    }
}
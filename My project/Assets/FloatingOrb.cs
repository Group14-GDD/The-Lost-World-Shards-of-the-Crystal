using UnityEngine;

public class FloatingOrb : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.5f;
    [SerializeField] private float frequency = 1f;

    private float baseY;

    private void Start()
    {
        baseY = transform.position.y;
    }

    private void Update()
    {
        Vector3 position = transform.position;
        position.y = baseY + Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = position;
    }
}

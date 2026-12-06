using System.Collections;
using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [Header("Spike Sprites (0 = Hidden, 1 = Rising, 2 = Full, 3 = Bloody)")]
    public Sprite hiddenSprite;
    public Sprite risingSprite;
    public Sprite extendedSprite;
    public Sprite bloodySprite;

    [Header("Timing")]
    public float riseStepDelay = 0.08f;
    public float resetDelay = 2.5f;

    private SpriteRenderer sr;
    private bool isTriggered = false;
    private bool hasBlood = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (hiddenSprite != null) sr.sprite = hiddenSprite;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Player"))
        {
            if (!isTriggered)
            {
                StartCoroutine(ActivateSpikes(other.gameObject));
            }
            else if (!hasBlood)
            {
                ImpaleTarget(other.gameObject);
            }
        }
    }

    IEnumerator ActivateSpikes(GameObject target)
    {
        isTriggered = true;

        if (risingSprite != null) sr.sprite = risingSprite;
        yield return new WaitForSeconds(riseStepDelay);

        if (extendedSprite != null) sr.sprite = extendedSprite;
        yield return new WaitForSeconds(riseStepDelay);

        if (target != null)
        {
            ImpaleTarget(target);
        }

        yield return new WaitForSeconds(resetDelay);

        // Reset back to hidden clean spikes (remove this block if you want blood to stay permanently)
        hasBlood = false;
        isTriggered = false;
        if (hiddenSprite != null) sr.sprite = hiddenSprite;
    }

    void ImpaleTarget(GameObject target)
    {
        hasBlood = true;
        if (bloodySprite != null) sr.sprite = bloodySprite;

        if (target.CompareTag("Enemy"))
        {
            CrystalGuardAI guard = target.GetComponent<CrystalGuardAI>();
            if (guard != null)
                guard.TakeDamage(999);
            else
                Destroy(target, 0.2f);
        }
        else if (target.CompareTag("Player"))
        {
            Debug.Log("Hunter was impaled by the floor spikes!");
            // Hook up your PlayerHealth script here when ready
        }
    }
}
using UnityEngine;

/// <summary>Червоне миготіння спрайта при отриманні шкоди (для башт і фортець).</summary>
public class HitFlash : MonoBehaviour
{
    [SerializeField] Color flashColor = new Color(1f, 0.35f, 0.35f);
    [SerializeField] float duration = 0.12f;

    SpriteRenderer sr;
    Damageable target;
    float timer;
    float lastHp;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        target = GetComponent<Damageable>();
        if (sr == null || target == null) { enabled = false; return; }

        lastHp = target.CurrentHP;
        target.HealthChanged += OnChanged;
    }

    void OnChanged(Damageable d)
    {
        if (d.CurrentHP < lastHp - 0.01f) timer = duration;
        lastHp = d.CurrentHP;
    }

    void Update()
    {
        if (sr == null) return;
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            sr.color = Color.Lerp(Color.white, flashColor, Mathf.Clamp01(timer / duration));
        }
        else if (sr.color != Color.white)
        {
            sr.color = Color.white;
        }
    }
}

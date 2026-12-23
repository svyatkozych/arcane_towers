using UnityEngine;

/// <summary>Музика й звукові ефекти. Усі поля клипів необов'язкові: порожні просто мовчать.</summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Музика")]
    [SerializeField] AudioClip music;
    [SerializeField, Range(0f, 1f)] float musicVolume = 0.35f;

    [Header("Інтерфейс")]
    [SerializeField] AudioClip click;
    [SerializeField] AudioClip noEnergy;

    [Header("Бій")]
    [SerializeField] AudioClip deploy;
    [SerializeField] AudioClip hitMelee;
    [SerializeField] AudioClip hitRanged;
    [SerializeField] AudioClip fireball;
    [SerializeField] AudioClip heal;
    [SerializeField] AudioClip towerDestroyed;

    [Header("Результат матчу")]
    [SerializeField] AudioClip victory;
    [SerializeField] AudioClip defeat;
    [SerializeField] AudioClip draw;

    [Header("Гучність і обмеження")]
    [SerializeField, Range(0f, 1f)] float sfxVolume = 0.8f;
    [SerializeField] float minHitInterval = 0.06f; // щоб удари не зливалися в шум

    AudioSource musicSource;
    AudioSource sfxSource;
    float lastHitTime = -10f;

    void Awake()
    {
        Instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.clip = music;
        if (music != null) musicSource.Play();

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    void Update()
    {
        // в останню хвилину музика трохи прискорюється (динамічна музика)
        var gm = GameManager.Instance;
        if (gm == null || musicSource == null) return;
        float target = (gm.State == MatchState.Playing && gm.IsDoubleEnergy) ? 1.12f : 1f;
        musicSource.pitch = Mathf.MoveTowards(musicSource.pitch, target, Time.unscaledDeltaTime * 0.25f);
    }

    void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume * volume);
    }

    public void PlayClick() => Play(click);
    public void PlayNoEnergy() => Play(noEnergy);
    public void PlayDeploy() => Play(deploy, 0.8f);
    public void PlayTowerDestroyed() => Play(towerDestroyed);

    public void PlayHit(bool ranged)
    {
        if (Time.unscaledTime - lastHitTime < minHitInterval) return;
        lastHitTime = Time.unscaledTime;
        Play(ranged ? hitRanged : hitMelee, 0.7f);
    }

    public void PlaySpell(SpellEffectType effect)
    {
        Play(effect == SpellEffectType.Damage ? fireball : heal);
    }

    public void PlayResult(string result)
    {
        if (musicSource != null) musicSource.volume = musicVolume * 0.3f; // музика стихає під джингл
        if (result == "Victory") Play(victory);
        else if (result == "Defeat") Play(defeat);
        else Play(draw != null ? draw : click);
    }
}

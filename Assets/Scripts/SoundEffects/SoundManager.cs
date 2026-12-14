using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    // Sonidos
    [SerializeField] private AudioClip shotClip;
    [SerializeField] private AudioClip damageClip;
    [SerializeField] private AudioClip pickupClip;

    // Volumen
    [Range(0f, 1f)][SerializeField] private float shotVolume = 0.4f;
    [Range(0f, 1f)][SerializeField] private float damageVolume = 0.8f;
    [Range(0f, 1f)][SerializeField] private float pickupVolume = 0.7f;

    private AudioSource _source;
    private Health _playerHealth;

    private void Awake()
    {
        Instance = this;
        _source = GetComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.spatialBlend = 0f;
    }

    // Eventos
    private void OnEnable()
    {
        Gun.OnShotFired += PlayShot;
    }

    private void OnDisable()
    {
        Gun.OnShotFired -= PlayShot;
    }

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) _playerHealth = player.GetComponent<Health>();
        if (_playerHealth != null) _playerHealth.OnDamaged.AddListener(OnPlayerDamaged);
    }

    private void OnDestroy()
    {
        if (_playerHealth != null) _playerHealth.OnDamaged.RemoveListener(OnPlayerDamaged);
    }

    private void OnPlayerDamaged(float amount)
    {
        PlayDamage();
    }

    // Funciones publicas
    public void PlayShot() { Play(shotClip, shotVolume); }
    public void PlayDamage() { Play(damageClip, damageVolume); }
    public void PlayPickup() { Play(pickupClip, pickupVolume); }

    private void Play(AudioClip clip, float volume)
    {
        if (clip == null) return;
        _source.PlayOneShot(clip, volume);
    }
}
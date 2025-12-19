using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;   // Âm thanh ngắn (ăn, chặt, nhặt...)
    [SerializeField] private AudioSource loopSource;  // Loop như bước chân
    [SerializeField] private AudioSource backgroundSource;
    private float backgroundTimer = 0f;
    public float backgroundInterval = 20f;

    [Header("Footstep Sounds")]
    public AudioClip[] walkClips;
    public AudioClip[] runClips;

    [Header("Action Sounds")]
    public AudioClip pickUpClip;
    public AudioClip dropClip;
    public AudioClip eatClip;
    public AudioClip craftClip;
    public AudioClip chopClip;
    public AudioClip treeFallingClip;
    public AudioClip strikeStone;
    public AudioClip stoneBreak;
    public AudioClip crossbowShoot;
    public AudioClip crossbowReload;
    public AudioClip playerHurtClip;
    public AudioClip playerDeathClip;


    [Header("UI Sounds")]
    public AudioClip openInventoryClip;
    public AudioClip openCraftMenuClip;
    public AudioClip clickClip;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }


        // --- Auto create audio sources if missing ---
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        if (loopSource == null)
        {
            loopSource = gameObject.AddComponent<AudioSource>();
            loopSource.loop = true;
            loopSource.playOnAwake = false;
        }
    }

    private void Update()
    {
        backgroundTimer += Time.deltaTime;

        if (backgroundTimer >= backgroundInterval)
        {
            backgroundTimer = 0f;
            PlayBackground();
        }
    }

    public void PlayBackground()
    {
        if (backgroundSource == null || backgroundSource.clip == null) return;

        backgroundSource.Play();
    }



    // --- FOOTSTEP SOUNDS ---
    public void PlayWalk()
    {
        if (walkClips.Length == 0) return;
        PlayLoopSound(walkClips[Random.Range(0, walkClips.Length)]);
    }

    public void PlayRun()
    {
        if (runClips.Length == 0) return;
        PlayLoopSound(runClips[Random.Range(0, runClips.Length)]);
    }

    public void StopFootstep()
    {
        loopSource.Stop();
    }

    // --- ACTION SOUNDS ---
    public void PlayPickUp() => PlayOneShot(pickUpClip);
    public void PlayDrop() => PlayOneShot(dropClip);
    public void PlayEat() => PlayOneShot(eatClip);
    public void PlayCraft() => PlayOneShot(craftClip);
    public void PlayChop() => PlayOneShot(chopClip);
    public void PlayTreeFalling() => PlayOneShot(treeFallingClip);
    public void PlayStrikeStone() => PlayOneShot(strikeStone);
    public void PlayStoneBreak() => PlayOneShot(stoneBreak);
    public void PlayCrossbowShoot() => PlayOneShot(crossbowShoot);
    public void PlayCrossbowReload() => PlayOneShot(crossbowReload);

    // --- UI SOUNDS ---
    public void PlayOpenInventory() => PlayOneShot(openInventoryClip);
    public void PlayOpenCraftMenu() => PlayOneShot(openCraftMenuClip);
    public void PlayClick() => PlayOneShot(clickClip);
    // --- PLAYER SOUNDS ---
    public void PlayPlayerHurt() => PlayOneShot(playerHurtClip);
    public void PlayPlayerDeath() => PlayOneShot(playerDeathClip);

    // --- PRIVATE HELPERS ---
    public void PlayOneShot(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    private void PlayLoopSound(AudioClip clip)
    {
        if (clip == null) return;
        if (loopSource.isPlaying && loopSource.clip == clip) return;

        loopSource.clip = clip;
        loopSource.Play();
    }
}

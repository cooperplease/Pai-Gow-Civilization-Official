using UnityEngine;

public class SoundManager : MonoBehaviour
{ 

    [SerializeField] private AudioSource soundEffects;
    [SerializeField] private AudioSource music;
    [SerializeField] private AudioSource footsteps;
    [SerializeField] private AudioSource ambient;

    public static SoundManager Instance { get; private set; }

    //sound effects
    public AudioClip walkGrass;
    public AudioClip walkFloor;
    public AudioClip openDialogue;
    public AudioClip selectCard;
    public AudioClip damageCard;
    public AudioClip wind;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public static void Play(AudioClip clip)
    {
        if (Instance != null && clip != null)
        {
            Instance.soundEffects.pitch = Random.Range(0.95f, 1.05f);
            Instance.soundEffects.PlayOneShot(clip);
        }
    }

    public static void StartFootsteps(AudioClip clip)
    {
        if (Instance == null || Instance.footsteps == null || clip == null) return;

        //to switch between ground material sounds
        if (Instance.footsteps.clip != clip)
        {
            Instance.footsteps.clip = clip;
            Instance.footsteps.Play();
        }
        else if (!Instance.footsteps.isPlaying)
        {
            Instance.footsteps.Play(); 
        }
    }
    
    public static void StopFootsteps()
    {
        if (Instance != null && Instance.footsteps != null && Instance.footsteps.isPlaying)
        {
            Instance.footsteps.Pause();
        }
    }

    public static void PlayAmbient(AudioClip clip)
    {
        if(Instance == null || Instance.ambient == null || clip == null) return;

        if(Instance.ambient.clip != clip)
        {
            Instance.ambient.clip = clip;
            Instance.ambient.Play();
        }
        else if(!Instance.ambient.isPlaying)
        {
            Instance.ambient.Play();
        }
    }
    
    public static void StopAmbient()
    {
        if(Instance != null && Instance.ambient != null && Instance.ambient.isPlaying)
        {
            Instance.ambient.Stop();
        }
    }
}

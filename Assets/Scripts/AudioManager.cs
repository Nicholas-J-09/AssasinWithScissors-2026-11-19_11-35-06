using UnityEngine;

public class AudioManager : MonoBehaviour
{
    //serialize field to show in editor
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    //sound clips
    public AudioClip background;
    public AudioClip enemyDeath;
    public AudioClip collectChi;
    public AudioClip pickPowerup;
    public AudioClip summonScissors;
    public AudioClip grunt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void playSFX(AudioClip audioClip)
    {
        SFXSource.clip = audioClip;
        SFXSource.Play();
    }
}

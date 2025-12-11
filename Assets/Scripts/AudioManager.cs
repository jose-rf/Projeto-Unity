using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton
    public static AudioManager instance;
    
    // Audio Sources
    public AudioSource musicaSource;
    public AudioSource efeitosSource;
    
    // Audio Clips
    public AudioClip musicaFundo;
    public AudioClip somColeta;
    public AudioClip somPulo;
    public AudioClip somDano;
    public AudioClip somCompletarNivel;
    public AudioClip somGameOver;
    
    void Awake()
    {
        // Configurar singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Iniciar música de fundo
        if (musicaSource && musicaFundo)
        {
            musicaSource.clip = musicaFundo;
            musicaSource.loop = true;
            musicaSource.Play();
        }
    }
    
    // Métodos para tocar efeitos sonoros
    public void TocarSomColeta()
    {
        if (efeitosSource && somColeta)
            efeitosSource.PlayOneShot(somColeta);
    }
    
    public void TocarSomPulo()
    {
        if (efeitosSource && somPulo)
            efeitosSource.PlayOneShot(somPulo);
    }
    
    public void TocarSomDano()
    {
        if (efeitosSource && somDano)
            efeitosSource.PlayOneShot(somDano);
    }
    
    public void TocarSomCompletarNivel()
    {
        if (efeitosSource && somCompletarNivel)
            efeitosSource.PlayOneShot(somCompletarNivel);
    }
    
    public void TocarSomGameOver()
    {
        if (efeitosSource && somGameOver)
            efeitosSource.PlayOneShot(somGameOver);
    }
}

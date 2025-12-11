using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int pontuacao = 0;
    public int vidas = 3;
    public Text textoPontuacao;
    public Text textoVidas;
    public GameObject painelGameOver;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            // Adicionado para persistir entre cenas, se necessário. Remova se o GameManager for por cena.
            // DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        AtualizarHUD();
    }

    public void AdicionarPontos(int pontos)
    {
        pontuacao = pontuacao + pontos;
        AtualizarHUD();
    }

    public void PerderVida()
    {
        vidas = vidas - 1;
        AtualizarHUD();
        
        // Tocar som de dano
        if (AudioManager.instance)
            AudioManager.instance.TocarSomDano(); // Assumindo que o dano ocorre ao perder vida

        if (vidas <= 0)
        {
            GameOver();
        }
    }

    void AtualizarHUD()
    {
        if (textoPontuacao != null)
        {
            textoPontuacao.text = "Pontos: " + pontuacao;
        }
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidas;
        }
    }

    public void GameOver()
    {
        // Tocar som de game over
        if (AudioManager.instance)
            AudioManager.instance.TocarSomGameOver();

        if (painelGameOver != null)
        {
            painelGameOver.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void ReiniciarJogo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ====================================================================
    // NOVOS MÉTODOS INTEGRADOS
    // ====================================================================

    // Método para completar o jogo (leva à tela final)
    public void CompletarJogo()
    {
        // Salvar o score final
        PlayerPrefs.SetInt("ScoreFinal", pontuacao); 
        PlayerPrefs.Save();
        
        // Tocar som de completar nível
        if (AudioManager.instance)
            AudioManager.instance.TocarSomCompletarNivel();

        // Carregar a cena da tela final
        Time.timeScale = 1f; // Garante que o tempo volte ao normal antes de carregar a cena
        SceneManager.LoadScene("TelaFinal"); 
    }
    
    // Método para completar um nível intermediário (se houver)
    public void CompletarNivel()
    {
        // Tocar som de completar nível
        if (AudioManager.instance)
            AudioManager.instance.TocarSomCompletarNivel();

        // Lógica para carregar o próximo nível
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}

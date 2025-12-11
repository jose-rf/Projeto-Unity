using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TelaFinal : MonoBehaviour
{
    public Text mensagemTexto;
    public Text scoreTexto;
    public Button jogarNovamenteBtn;
    public Button sairBtn;

    void Start()
    {
        // Obter o score final do PlayerPrefs (salvo pelo GameManager)
        int scoreFinal = PlayerPrefs.GetInt("ScoreFinal", 0);
        
        // Configurar textos
        mensagemTexto.text = "PARABÉNS! VOCÊ COMPLETOU O JOGO!";
        scoreTexto.text = "Score Final: " + scoreFinal;
        
        // Configurar botões
        jogarNovamenteBtn.onClick.AddListener(JogarNovamente);
        sairBtn.onClick.AddListener(SairJogo);
    }

    void JogarNovamente()
    {
        // Carregar o primeiro nível
        SceneManager.LoadScene(1); // Assumindo que a cena 0 é o menu e a 1 é o primeiro nível
    }

    void SairJogo()
    {
        // Sair do jogo (funciona apenas em builds, não no editor)
        Application.Quit();
        
        // Para testes no editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}

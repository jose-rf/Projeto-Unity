using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(ProximoNivel());
        }
    }

    IEnumerator ProximoNivel()
    {
        // Simplesmente espera um pouco e carrega a proxima cena
        yield return new WaitForSeconds(1f);
        
        // Carrega a proxima cena na ordem de build
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}

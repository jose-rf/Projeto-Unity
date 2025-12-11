using UnityEngine;

public class pickup : MonoBehaviour
{
    public int valor = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            GameManager.instance.AdicionarPontos(valor);
            Destroy(gameObject);
        }
    }
}

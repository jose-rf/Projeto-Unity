using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float velocidade = 2f;
    private bool movendoParaDireita = true;
    public Transform checadorDeParede;
    public float distanciaDeChecagem = 0.5f;
    public LayerMask oQueEChao;

    void Update()
    {
        transform.Translate(Vector2.right * velocidade * Time.deltaTime);

        RaycastHit2D hit = Physics2D.Raycast(checadorDeParede.position, Vector2.down, distanciaDeChecagem, oQueEChao);

        if (hit.collider == null)
        {
            if (movendoParaDireita == true)
            {
                transform.eulerAngles = new Vector3(0, -180, 0);
                movendoParaDireita = false;
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
                movendoParaDireita = true;
            }
        }
    }
}

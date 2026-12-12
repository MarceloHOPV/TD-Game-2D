using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float dano = 1f;
    [SerializeField] private float velocidade = 10f;
    [SerializeField] private float tempoDeVida = 3f;

    private Transform alvo;
    private Vector2 direcaoFixa;
    private bool usaDirecaoFixa;

    void Start()
    {
        Destroy(gameObject, tempoDeVida);
    }

    public void DefinirAlvo(Transform alvoBala)
    {
        alvo = alvoBala;
        usaDirecaoFixa = false;
    }

    public void DefinirDirecao(Vector2 direcao)
    {
        direcaoFixa = direcao.normalized;
        usaDirecaoFixa = true;
    }

    void Update()
    {
        if (usaDirecaoFixa)
        {
            transform.position += (Vector3)(direcaoFixa * velocidade * Time.deltaTime);
            return;
        }

        if (alvo == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, alvo.position, velocidade * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy"))
            return;

        Entity inimigo = other.GetComponent<Entity>();
        if (inimigo != null)
        {
            inimigo.TomarDano(dano);
        }

        Destroy(gameObject);
    }
}

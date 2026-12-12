using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [SerializeField] private float Money = 30f;

    [SerializeField] private float velocidadeMovimento = 5f;

    [SerializeField] private Transform corpo;
    [SerializeField] private Transform arma;
    [SerializeField] private Transform pontoDeTiro;
    [SerializeField] private GameObject prefabBala;
    [SerializeField] private float taxaDeTiro = 5f;
    [SerializeField] private float anguloOffsetArma = 0f;

    [SerializeField] private float velocidadeDash = 15f;
    [SerializeField] private float duracaoDash = 0.2f;
    [SerializeField] private float cooldownDash = 1f;
    [SerializeField] private float voltasDash = 2f;

    private Rigidbody2D rb;
    private Vector2 inputMovimento;
    private float tempoUltimoTiro;
    private bool emDash;
    private float tempoProximoDash;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        inputMovimento = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        MirarArma();

        if (Input.GetMouseButton(0) && Time.time >= tempoUltimoTiro + 1f / taxaDeTiro)
        {
            Atirar();
            tempoUltimoTiro = Time.time;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && !emDash && Time.time >= tempoProximoDash)
        {
            StartCoroutine(Dash());
        }
    }

    void FixedUpdate()
    {
        if (!emDash)
        {
            rb.linearVelocity = inputMovimento * velocidadeMovimento;
        }
    }

    private void MirarArma()
    {
        Vector3 posicaoMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        posicaoMouse.z = 0f;
        Vector2 direcao = posicaoMouse - arma.position;
        float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
        arma.rotation = Quaternion.Euler(0f, 0f, angulo + anguloOffsetArma);

        bool olhandoParaEsquerda = Mathf.Abs(angulo) > 90f;

        float escalaXCorpo = Mathf.Abs(corpo.localScale.x);
        corpo.localScale = new Vector3(olhandoParaEsquerda ? -escalaXCorpo : escalaXCorpo, corpo.localScale.y, corpo.localScale.z);

        float escalaYArma = Mathf.Abs(arma.localScale.y);
        arma.localScale = new Vector3(arma.localScale.x, olhandoParaEsquerda ? -escalaYArma : escalaYArma, arma.localScale.z);
    }

    private void Atirar()
    {
        GameObject bala = Instantiate(prefabBala, pontoDeTiro.position, Quaternion.identity);
        bala.GetComponent<Bullet>().DefinirDirecao(arma.right);
    }

    private IEnumerator Dash()
    {
        emDash = true;
        tempoProximoDash = Time.time + cooldownDash;

        Vector2 direcaoDash = inputMovimento != Vector2.zero ? inputMovimento : (Vector2)transform.up;
        float velocidadeGiro = 360f * voltasDash / duracaoDash;
        float tempoRestante = duracaoDash;

        while (tempoRestante > 0f)
        {
            rb.linearVelocity = direcaoDash * velocidadeDash;
            corpo.Rotate(0f, 0f, velocidadeGiro * Time.deltaTime);
            tempoRestante -= Time.deltaTime;
            yield return null;
        }

        corpo.localRotation = Quaternion.identity;
        emDash = false;
    }

    public void AddMoney(float amount)
    {
        Money += amount;
    }

    public float GetMoney()
    {
        return Money;
    }

    public bool SpendMoney(float amount)
    {
        if (Money < amount)
        {
            return false;
        }

        Money -= amount;
        return true;
    }
}

using UnityEngine;

public class Enemy_01 : Entity
{
    private enum EstadoInimigo
    {
        Andar
    }

    [SerializeField] private float recompensa = 5f;
    [SerializeField] private float distanciaParaAtingirObjetivo = 0.3f;
    [SerializeField] private float desvioMaximo = 20f;
    [SerializeField] private float raioConvergencia = 2f;
    [SerializeField] private float velocidadeDeGiro = 240f;

    private Entity objetivo;
    private Player jogador;
    private EstadoInimigo estadoAtual = EstadoInimigo.Andar;
    private float desvioAleatorio;
    private Vector2 direcaoAtual;

    protected override void Awake()
    {
        base.Awake();
        desvioAleatorio = Random.Range(-desvioMaximo, desvioMaximo);
    }

    public void DefinirCaminho(Entity objetivoAtual, Player jogadorAtual)
    {
        objetivo = objetivoAtual;
        jogador = jogadorAtual;
    }


    public override void TomarDano(float dano)
    {
        base.TomarDano(dano);

        if (vidaAtual <= 0f)
        {
            jogador.AddMoney(recompensa);
        }
    }

    void Update()
    {
        switch (estadoAtual)
        {
            case EstadoInimigo.Andar:
                Andar();
                break;
        }
    }

    private void Andar()
    {
        Vector2 direcaoBase = FlowField.Instance.GetDirecao(transform.position);
        float distanciaAoObjetivo = Vector2.Distance(transform.position, objetivo.transform.position);
        float fatorConvergencia = Mathf.Clamp01(distanciaAoObjetivo / raioConvergencia);
        Vector2 direcaoAlvo = Quaternion.Euler(0f, 0f, desvioAleatorio * fatorConvergencia) * direcaoBase;

        if (direcaoAtual == Vector2.zero)
        {
            direcaoAtual = direcaoAlvo;
        }

        direcaoAtual = Vector3.RotateTowards(direcaoAtual, direcaoAlvo, velocidadeDeGiro * Mathf.Deg2Rad * Time.deltaTime, 0f);
        Vector3 novaPosicao = transform.position + (Vector3)(direcaoAtual.normalized * velocidade * Time.deltaTime);
        transform.position = FlowField.Instance.ClampAoMapa(novaPosicao);

        if (distanciaAoObjetivo <= distanciaParaAtingirObjetivo)
        {
            objetivo.TomarDano(dano);
            Morrer();
        }
    }
}

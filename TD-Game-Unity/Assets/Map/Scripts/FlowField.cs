using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlowField : MonoBehaviour
{
    public static FlowField Instance { get; private set; }

    [SerializeField] private float tamanhoCelula = 0.5f;
    [SerializeField] private LayerMask obstaculoLayer;
    [SerializeField] private float margemObstaculo = 0.15f;
    [SerializeField] private float intervaloRecalculoDinamico = 0.25f;
    [SerializeField] private bool mostrarGizmos = true;

    private static readonly Vector2Int[] Vizinhos = new Vector2Int[]
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
        new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };

    private class Celula
    {
        public bool obstaculo;
        public int custo = int.MaxValue;
        public Vector2 direcao;
    }

    private Bounds limitesDoMapa;
    private int largura;
    private int altura;
    private Celula[,] grade;
    private Vector2Int celulaObjetivo;

    void Awake()
    {
        Instance = this;
        limitesDoMapa = GameObject.Find("Map").GetComponent<Collider2D>().bounds;
        largura = Mathf.CeilToInt(limitesDoMapa.size.x / tamanhoCelula);
        altura = Mathf.CeilToInt(limitesDoMapa.size.y / tamanhoCelula);
    }

    void Start()
    {
        celulaObjetivo = MundoParaGrade(GameObject.Find("Objective").transform.position);
        Recalcular();
        StartCoroutine(RecalcularPeriodicamente());
    }

    public void Recalcular()
    {
        ConstruirGrade();
        CalcularCusto();
        CalcularDirecoes();
    }

    private IEnumerator RecalcularPeriodicamente()
    {
        WaitForSeconds espera = new WaitForSeconds(intervaloRecalculoDinamico);

        while (true)
        {
            yield return espera;
            Recalcular();
        }
    }

    private void ConstruirGrade()
    {
        grade = new Celula[largura, altura];
        Vector2 tamanhoChecagem = Vector2.one * (tamanhoCelula + margemObstaculo);

        for (int x = 0; x < largura; x++)
        {
            for (int y = 0; y < altura; y++)
            {
                Vector2 posicaoMundo = GradeParaMundo(new Vector2Int(x, y));
                bool obstaculo = Physics2D.OverlapBox(posicaoMundo, tamanhoChecagem, 0f, obstaculoLayer);
                grade[x, y] = new Celula { obstaculo = obstaculo };
            }
        }
    }

    private void CalcularCusto()
    {
        Queue<Vector2Int> fila = new Queue<Vector2Int>();
        grade[celulaObjetivo.x, celulaObjetivo.y].custo = 0;
        fila.Enqueue(celulaObjetivo);

        while (fila.Count > 0)
        {
            Vector2Int atual = fila.Dequeue();
            int custoAtual = grade[atual.x, atual.y].custo;

            foreach (Vector2Int deslocamento in Vizinhos)
            {
                Vector2Int vizinho = atual + deslocamento;

                if (!DentroDaGrade(vizinho))
                    continue;

                Celula celulaVizinha = grade[vizinho.x, vizinho.y];

                if (celulaVizinha.obstaculo)
                    continue;

                int novoCusto = custoAtual + 1;

                if (novoCusto < celulaVizinha.custo)
                {
                    celulaVizinha.custo = novoCusto;
                    fila.Enqueue(vizinho);
                }
            }
        }
    }

    private void CalcularDirecoes()
    {
        for (int x = 0; x < largura; x++)
        {
            for (int y = 0; y < altura; y++)
            {
                Celula celula = grade[x, y];

                if (celula.obstaculo || celula.custo == int.MaxValue)
                    continue;

                Vector2Int posicaoAtual = new Vector2Int(x, y);
                Vector2Int melhorVizinho = posicaoAtual;
                int menorCusto = celula.custo;

                foreach (Vector2Int deslocamento in Vizinhos)
                {
                    Vector2Int vizinho = posicaoAtual + deslocamento;

                    if (!DentroDaGrade(vizinho))
                        continue;

                    int custoVizinho = grade[vizinho.x, vizinho.y].custo;

                    if (custoVizinho < menorCusto)
                    {
                        menorCusto = custoVizinho;
                        melhorVizinho = vizinho;
                    }
                }

                celula.direcao = melhorVizinho == posicaoAtual
                    ? Vector2.zero
                    : ((Vector2)(melhorVizinho - posicaoAtual)).normalized;
            }
        }
    }

    public Vector2 GetDirecao(Vector3 posicaoMundo)
    {
        Vector2Int indice = MundoParaGrade(posicaoMundo);

        if (!grade[indice.x, indice.y].obstaculo)
            return grade[indice.x, indice.y].direcao;

        Vector2Int? celulaLivre = EncontrarCelulaLivreMaisProxima(indice);

        if (celulaLivre == null)
            return Vector2.zero;

        Vector2 posicaoCelulaLivre = GradeParaMundo(celulaLivre.Value);
        return (posicaoCelulaLivre - (Vector2)posicaoMundo).normalized;
    }

    private Vector2Int? EncontrarCelulaLivreMaisProxima(Vector2Int origem)
    {
        for (int raio = 1; raio <= 5; raio++)
        {
            for (int dx = -raio; dx <= raio; dx++)
            {
                for (int dy = -raio; dy <= raio; dy++)
                {
                    if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != raio)
                        continue;

                    Vector2Int candidato = origem + new Vector2Int(dx, dy);

                    if (!DentroDaGrade(candidato) || grade[candidato.x, candidato.y].obstaculo)
                        continue;

                    return candidato;
                }
            }
        }

        return null;
    }

    public Vector3 ClampAoMapa(Vector3 posicaoMundo)
    {
        float x = Mathf.Clamp(posicaoMundo.x, limitesDoMapa.min.x, limitesDoMapa.max.x);
        float y = Mathf.Clamp(posicaoMundo.y, limitesDoMapa.min.y, limitesDoMapa.max.y);
        return new Vector3(x, y, posicaoMundo.z);
    }

    private bool DentroDaGrade(Vector2Int indice)
    {
        return indice.x >= 0 && indice.x < largura && indice.y >= 0 && indice.y < altura;
    }

    private Vector2Int MundoParaGrade(Vector3 posicaoMundo)
    {
        int x = Mathf.FloorToInt((posicaoMundo.x - limitesDoMapa.min.x) / tamanhoCelula);
        int y = Mathf.FloorToInt((posicaoMundo.y - limitesDoMapa.min.y) / tamanhoCelula);
        return new Vector2Int(Mathf.Clamp(x, 0, largura - 1), Mathf.Clamp(y, 0, altura - 1));
    }

    private Vector2 GradeParaMundo(Vector2Int indiceGrade)
    {
        float x = limitesDoMapa.min.x + (indiceGrade.x + 0.5f) * tamanhoCelula;
        float y = limitesDoMapa.min.y + (indiceGrade.y + 0.5f) * tamanhoCelula;
        return new Vector2(x, y);
    }

    void OnDrawGizmosSelected()
    {
        if (!mostrarGizmos || grade == null)
            return;

        for (int x = 0; x < largura; x++)
        {
            for (int y = 0; y < altura; y++)
            {
                Celula celula = grade[x, y];
                Vector2 posicao = GradeParaMundo(new Vector2Int(x, y));

                if (celula.obstaculo)
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireCube(posicao, Vector3.one * tamanhoCelula * 0.9f);
                }
                else if (celula.direcao != Vector2.zero)
                {
                    Gizmos.color = Color.cyan;
                    Gizmos.DrawLine(posicao, posicao + celula.direcao * tamanhoCelula * 0.4f);
                }
            }
        }
    }
}

using UnityEngine;

// Troca o sprite do jogador conforme a direção e anima a caminhada.
// Os sprites ficam em Assets/Resources/Sprites/Jogador.
public class AnimacaoJogador : MonoBehaviour
{
    public float quadrosPorSegundo = 8f;

    private SpriteRenderer sr;
    private Rigidbody2D rb;

    // [0] parado, [1] andando1, [2] andando2
    private Sprite[] frente, costas, lado;
    private Sprite[] atual;
    private float tempo;

    // Ordem da caminhada: passo 1, parado, passo 2, parado
    private static readonly int[] ciclo = { 1, 0, 2, 0 };

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        frente = Carregar("frente");
        costas = Carregar("costas");
        lado = Carregar("lado");

        // Sem os sprites, mantém o quadrado antigo
        if (frente[0] == null) { enabled = false; return; }

        sr.color = Color.white; // tira a cor do placeholder

        // O sprite tem 2 de altura: a colisão fica só nos pés, como numa visão de cima
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            col.size = new Vector2(0.6f, 0.4f);
            col.offset = new Vector2(0f, -0.75f);
        }

        // Segunda colisão, no corpo todo: só detecta (trigger), para coletar páginas e pilhas
        // e entregar nos pilares com qualquer parte do jogador
        GameObject corpo = new GameObject("Corpo");
        corpo.tag = "Player";
        corpo.transform.SetParent(transform, false);
        BoxCollider2D areaCorpo = corpo.AddComponent<BoxCollider2D>();
        areaCorpo.isTrigger = true;
        areaCorpo.size = new Vector2(0.8f, 1.9f);

        // Fica na frente ou atrás das árvores conforme a altura dos pés
        OrdenarPorY ordem = gameObject.AddComponent<OrdenarPorY>();
        ordem.pes = -0.95f;
        atual = frente;
        sr.sprite = frente[0];
    }

    Sprite[] Carregar(string nome)
    {
        string pasta = "Sprites/Jogador/";
        return new Sprite[]
        {
            Resources.Load<Sprite>(pasta + nome),
            Resources.Load<Sprite>(pasta + nome + "_andando1"),
            Resources.Load<Sprite>(pasta + nome + "_andando2"),
        };
    }

    void Update()
    {
        Vector2 vel = rb != null ? rb.linearVelocity : Vector2.zero;
        bool andando = vel.sqrMagnitude > 0.01f;

        if (andando)
        {
            // A direção que mais pesa decide o sprite
            if (Mathf.Abs(vel.x) > Mathf.Abs(vel.y))
            {
                atual = lado;
                sr.flipX = vel.x < 0f; // o sprite de lado olha para a direita
            }
            else
            {
                atual = vel.y > 0f ? costas : frente;
                sr.flipX = false;
            }

            tempo += Time.deltaTime;
            int quadro = ciclo[(int)(tempo * quadrosPorSegundo) % ciclo.Length];
            sr.sprite = atual[quadro] != null ? atual[quadro] : atual[0];
        }
        else
        {
            tempo = 0f;
            sr.sprite = atual[0];
        }
    }
}

using UnityEngine;

public class Pilar : MonoBehaviour
{
    [Header("Configurações do Pilar")]
    public int numeroDoPilar; // Define qual página este pilar aceita (1 a 8)
    public bool pilarConcluido = false;

    [Header("Aparência")]
    public float escala = 1.8f; // fica com cerca de 1,5x a altura do jogador (o valor da cena é que vale)

    private bool jogadorProximo = false;
    private ColetorDePaginas coletorDoJogador;

    private void Awake()
    {
        // O pilar não deve se mover. Alguns pilares estavam com Rigidbody2D
        // dinâmico e gravidade 1, e caíam para fora do mapa ao dar Play.
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }

        UsarSprite();
        CriarRotulo();
    }

    // Sprite do pilar (Assets/Resources/Sprites/Pilar/pilar.png) e colisões
    void UsarSprite()
    {
        Sprite sprite = Resources.Load<Sprite>("Sprites/Pilar/pilar");
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sprite == null || sr == null) return;

        sr.sprite = sprite;
        sr.color = Color.white;
        transform.localScale = Vector3.one * escala;

        float base_ = -sprite.bounds.extents.y + 0.3f; // a pedra começa um pouco acima da borda da imagem

        // Área para entregar a página: em volta da base (é o trigger que já existia)
        BoxCollider2D area = GetComponent<BoxCollider2D>();
        if (area != null)
        {
            area.isTrigger = true;
            area.size = new Vector2(1.8f, 1.4f);
            area.offset = new Vector2(0f, base_ + 0.3f);
        }

        // Colisão sólida só na base, para o jogador não atravessar o pilar
        BoxCollider2D solido = gameObject.AddComponent<BoxCollider2D>();
        solido.size = new Vector2(0.8f, 0.35f);
        solido.offset = new Vector2(0f, base_ + 0.15f);

        sr.sortingOrder = OrdenarPorY.Ordem(transform.position.y + base_ * escala);

        Sombra.Adicionar(gameObject, sprite, 1f, false); // só a mancha oval embaixo

    }

    // Número em cima do pilar, para o jogador saber qual página entregar nele
    void CriarRotulo()
    {
        GameObject go = new GameObject("Numero");
        go.transform.SetParent(transform, false);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float topo = sr != null ? sr.bounds.max.y : transform.position.y + 0.5f;
        go.transform.position = new Vector3(transform.position.x, topo + 0.35f, 0f);

        TextMesh texto = go.AddComponent<TextMesh>();
        texto.text = numeroDoPilar.ToString();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = 64;
        texto.characterSize = 0.08f;
        texto.anchor = TextAnchor.MiddleCenter;
        texto.alignment = TextAlignment.Center;
        texto.color = new Color(1f, 0.85f, 0.25f, 1f);

        MeshRenderer mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = texto.font.material;
        mr.sortingOrder = GetComponent<SpriteRenderer>().sortingOrder + 1;

        // Compensa a escala do pilar para o número não ficar esticado
        Vector3 e = transform.lossyScale;
        go.transform.localScale = new Vector3(1f / Mathf.Max(0.01f, Mathf.Abs(e.x)), 1f / Mathf.Max(0.01f, Mathf.Abs(e.y)), 1f);
    }

    // Só conta o corpo do jogador (trigger); a colisão dos pés é ignorada aqui
    private void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.isTrigger && colisao.CompareTag("Player"))
        {
            jogadorProximo = true;
            // GetComponentInParent também funciona se o collider estiver num filho do Player
            coletorDoJogador = colisao.GetComponentInParent<ColetorDePaginas>();
        }
    }

    private void OnTriggerExit2D(Collider2D colisao)
    {
        if (colisao.isTrigger && colisao.CompareTag("Player"))
        {
            jogadorProximo = false;
            coletorDoJogador = null;
        }
    }

    private void Update()
    {
        // Pressione a tecla 'E' perto do pilar para tentar entregar
        if (jogadorProximo && Input.GetKeyDown(KeyCode.E) && !pilarConcluido && coletorDoJogador != null)
        {
            TentarEntregarPagina();
        }
    }

    void TentarEntregarPagina()
    {
        PilhaPaginas pilha = coletorDoJogador.pilhaDePaginas;

        // 1. Verifica se o jogador tem alguma página na pilha
        if (pilha.EstaVazia())
        {
            Debug.Log("Você não tem nenhuma página na sua pilha!");
            HudPilha.Aviso("Pilha vazia! Colete páginas", new Color(1f, 0.75f, 0.3f, 1f));
            Sons.Erro();
            return;
        }

        // 2. Peek() olha qual página está no TOPO da pilha sem removê-la
        int paginaNoTopo = pilha.Peek();

        // 3. Se a página do topo for a correta para este pilar
        if (paginaNoTopo == numeroDoPilar)
        {
            // Pop() remove a página do topo da pilha
            pilha.Pop();
            pilarConcluido = true;

            Debug.Log($"[SUCESSO] Página {numeroDoPilar} entregue ao Pilar {numeroDoPilar}! Pilha agora: {pilha}");

            // Cada página entregue vale 1 ponto para a árvore de habilidades
            ArvoreHabilidades.GanharPonto();
            Sons.Entrega();

            // Feedback visual: muda a cor do pilar para verde
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = Color.green;

            Transform numero = transform.Find("Numero");
            if (numero != null) numero.GetComponent<TextMesh>().color = Color.green;

            VerificarVitoria();
        }
        else
        {
            Debug.Log($"[RECUSADO] O Pilar {numeroDoPilar} exige a página {numeroDoPilar}, mas no topo da sua pilha está a página {paginaNoTopo}!");
            HudPilha.Aviso($"Pilar {numeroDoPilar} quer a página {numeroDoPilar}, o topo é {paginaNoTopo}", new Color(1f, 0.45f, 0.45f, 1f));
            Sons.Erro();
        }
    }

    // Quando todos os pilares da cena estiverem concluídos, o jogador venceu
    void VerificarVitoria()
    {
        Pilar[] pilares = FindObjectsByType<Pilar>();
        foreach (Pilar p in pilares)
        {
            if (!p.pilarConcluido) return;
        }

        Debug.Log($"[VITÓRIA] Todos os {pilares.Length} pilares receberam suas páginas!");
        if (MenuPrincipal.Instancia != null)
        {
            MenuPrincipal.Instancia.MostrarFimDeJogo(true, $"Você entregou as {pilares.Length} páginas!");
        }
    }
}

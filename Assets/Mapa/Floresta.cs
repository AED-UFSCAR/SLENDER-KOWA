using System.Collections.Generic;
using UnityEngine;

// Espalha as árvores pelo mapa (Assets/Resources/Sprites/Mapa: arvore1 e arvore_morta),
// e também pedras e troncos caídos (pedra e tronco_caido).
// Usa uma semente fixa, então a floresta é sempre a mesma.
// Cada árvore tem colisão só no tronco, para o jogador poder passar "atrás" da copa.
public static class Floresta
{
    const float escalaMin = 2.6f;       // os sprites têm 32x48 px; aqui ficam bem maiores que o jogador
    const float escalaMax = 4.4f;
    const float distanciaEntreArvores = 4f;

    public static void Gerar(float raioMapa)
    {
        Sprite viva = Resources.Load<Sprite>("Sprites/Mapa/arvore1");
        Sprite morta = Resources.Load<Sprite>("Sprites/Mapa/arvore_morta");
        if (viva == null || morta == null) return;

        // Desliga as árvores antigas do Tilemap
        GameObject antigas = GameObject.Find("Arvores");
        if (antigas != null) antigas.SetActive(false);

        // Lugares que precisam ficar livres: o início do jogador e os pilares
        List<Vector2> livres = new List<Vector2> { Vector2.zero };
        foreach (Pilar p in Object.FindObjectsByType<Pilar>()) livres.Add(p.transform.position);

        List<Vector2> arvores = new List<Vector2>();
        System.Random sorteio = new System.Random(1234);
        Transform pai = new GameObject("Floresta").transform;

        // Dentro do mapa: árvores espalhadas
        int quantidade = Mathf.RoundToInt(Mathf.PI * raioMapa * raioMapa / 75f);
        for (int tentativa = 0; tentativa < quantidade * 20 && arvores.Count < quantidade; tentativa++)
        {
            float ang = (float)sorteio.NextDouble() * Mathf.PI * 2f;
            float dist = Mathf.Sqrt((float)sorteio.NextDouble()) * (raioMapa - 1.5f);
            Vector2 pos = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * dist;

            if (PertoDeAlgum(pos, livres, 5f) || PertoDeAlgum(pos, arvores, distanciaEntreArvores)) continue;

            arvores.Add(pos);
            Criar(pos, sorteio.NextDouble() < 0.3 ? morta : viva, pai, sorteio);
        }

        // Fora da borda: uma "parede" de árvores, para o mapa não terminar no vazio
        for (float anel = raioMapa + 2f; anel <= raioMapa + 10f; anel += 3f)
        {
            int n = Mathf.RoundToInt(2f * Mathf.PI * anel / 3f);
            for (int i = 0; i < n; i++)
            {
                float ang = (i + (float)sorteio.NextDouble() * 0.6f) / n * Mathf.PI * 2f;
                Vector2 pos = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (anel + (float)sorteio.NextDouble());
                Criar(pos, sorteio.NextDouble() < 0.3 ? morta : viva, pai, sorteio);
            }
        }

        // Pedras e troncos caídos entre as árvores
        Sprite pedra = Resources.Load<Sprite>("Sprites/Mapa/pedra");
        Sprite pedra2 = Resources.Load<Sprite>("Sprites/Mapa/pedra2");
        if (pedra2 == null) pedra2 = pedra;
        Sprite tronco = Resources.Load<Sprite>("Sprites/Mapa/tronco_caido");
        List<Vector2> objetos = new List<Vector2>();
        int quantidadeObjetos = Mathf.RoundToInt(Mathf.PI * raioMapa * raioMapa / 140f);
        for (int tentativa = 0; tentativa < quantidadeObjetos * 20 && objetos.Count < quantidadeObjetos; tentativa++)
        {
            float ang = (float)sorteio.NextDouble() * Mathf.PI * 2f;
            float dist = Mathf.Sqrt((float)sorteio.NextDouble()) * (raioMapa - 2f);
            Vector2 pos = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * dist;
            if (PertoDeAlgum(pos, livres, 4f) || PertoDeAlgum(pos, arvores, 2.5f) || PertoDeAlgum(pos, objetos, 3f)) continue;

            objetos.Add(pos);
            if (sorteio.NextDouble() < 0.65)
            {
                // Pedra: faz parte do chão (sem colisão nem sombra); sorteia entre os dois desenhos
                Sprite qual = sorteio.NextDouble() < 0.5 ? pedra : pedra2;
                if (qual != null) CriarPedra(pos, qual, pai, sorteio);
            }
            else
            {
                // Tronco caído: 64x32 px, colisão ao longo do tronco
                if (tronco != null) CriarObjeto("Tronco", pos, tronco, 1.1f, 1.6f, new Vector2(1.6f, 0.35f), -0.2f, -0.41f, pai, sorteio);
            }
        }

        // A neblina fica por cima das árvores
        GameObject neblina = GameObject.Find("Neblina");
        if (neblina != null && neblina.TryGetComponent(out ParticleSystemRenderer r)) r.sortingOrder = 5000;
    }

    static bool PertoDeAlgum(Vector2 pos, List<Vector2> lista, float distancia)
    {
        foreach (Vector2 p in lista)
        {
            if ((p - pos).sqrMagnitude < distancia * distancia) return true;
        }
        return false;
    }

    // Pedra no chão: só o desenho, atrás das sombras e de tudo que fica em pé
    static void CriarPedra(Vector2 pos, Sprite sprite, Transform pai, System.Random sorteio)
    {
        GameObject go = new GameObject("Pedra");
        go.transform.SetParent(pai, false);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * (1.4f + (float)sorteio.NextDouble());

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.flipX = sorteio.NextDouble() < 0.5;
        sr.sortingOrder = -17000; // acima da grama (-20000), abaixo das sombras (-15000)
    }

    // Objeto baixo do chão (tronco caído): colisão na parte de baixo e só a mancha oval embaixo
    // "colisao", "alturaColisao" e "base_" estão em unidades do sprite, antes da escala
    static void CriarObjeto(string nome, Vector2 pos, Sprite sprite, float escalaMinima, float escalaMaxima,
                            Vector2 colisao, float alturaColisao, float base_,
                            Transform pai, System.Random sorteio)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        go.transform.position = pos;
        float escala = escalaMinima + (float)sorteio.NextDouble() * (escalaMaxima - escalaMinima);
        go.transform.localScale = Vector3.one * escala;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.flipX = sorteio.NextDouble() < 0.5;
        sr.sortingOrder = OrdenarPorY.Ordem(pos.y + base_ * escala);

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = colisao;
        col.offset = new Vector2(0f, alturaColisao);

        Sombra.Adicionar(go, sprite, 1f, false); // só a mancha oval embaixo
    }

    static void Criar(Vector2 pos, Sprite sprite, Transform pai, System.Random sorteio)
    {
        GameObject go = new GameObject("Arvore");
        go.transform.SetParent(pai, false);
        go.transform.position = pos;
        // Cada árvore com um tamanho e um tom um pouco diferentes
        float escala = escalaMin + (float)sorteio.NextDouble() * (escalaMax - escalaMin);
        go.transform.localScale = Vector3.one * escala;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.flipX = sorteio.NextDouble() < 0.5; // espelha algumas árvores para variar
        float tom = 0.75f + (float)sorteio.NextDouble() * 0.25f;
        sr.color = new Color(tom, tom, tom, 1f);

        // Tronco: base do sprite (o pivô fica no centro)
        float base_ = -sprite.bounds.extents.y;
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.22f, 0.15f);
        col.offset = new Vector2(0f, base_ + 0.1f);

        sr.sortingOrder = OrdenarPorY.Ordem(pos.y + base_ * escala);

        Sombra.Adicionar(go, sprite, 1f); // árvore alta: sombra longa
    }
}

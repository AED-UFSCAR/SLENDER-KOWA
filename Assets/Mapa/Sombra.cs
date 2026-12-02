using UnityEngine;

// Sombra projetada pela lanterna, desenhada à mão (a sombra 2D da URP sempre vai até o fim da luz).
// É uma cópia escura da malha do sprite "deitada" no chão: a linha da base fica presa no
// pé do objeto e cada ponto acima dela é empurrado para longe da lanterna, proporcional à
// sua altura. Assim a sombra se inclina/estica conforme o ângulo, em vez de girar.
// Objetos baixos (pedra, tronco caído) usam um comprimento menor.
public class Sombra : MonoBehaviour
{
    public float comprimento = 1f;   // 1 = cada unidade de altura vira 1 unidade de sombra
    public float opacidade = 0.7f;
    public bool projetada = true;    // false = só a mancha oval embaixo, sem a sombra inclinada

    private SpriteRenderer dono;
    private Sprite sprite;
    private float base_;             // altura local da base do desenho
    private Vector2[] original;      // vértices do sprite (locais)
    private Vector3[] deformados;
    private Color32[] cores;
    private Mesh malha;
    private MeshRenderer render;
    private Material material;
    private SpriteRenderer contato;  // mancha escura logo abaixo do pé, para a sombra não "descolar"
    private static ControleLanterna lanterna;
    private static Sprite elipse;

    const float achatamento = 0.6f;  // visão de cima em 3/4: o chão aparece achatado na vertical

    public static Sombra Adicionar(GameObject go, Sprite sprite, float comprimento = 1f, bool projetada = true)
    {
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null || sprite == null) return null;

        Sombra s = go.AddComponent<Sombra>();
        s.comprimento = comprimento;
        s.projetada = projetada;
        s.dono = sr;
        s.sprite = sprite;
        s.base_ = BaseDoDesenho(sprite, out float larguraBase);
        s.Montar(larguraBase);
        return s;
    }

    void Montar(float larguraBase)
    {
        GameObject go = new GameObject("Sombra");
        go.transform.SetParent(transform, false);

        original = sprite.vertices;
        deformados = new Vector3[original.Length];
        int[] tris = new int[sprite.triangles.Length];
        for (int i = 0; i < tris.Length; i++) tris[i] = sprite.triangles[i];

        malha = new Mesh();
        malha.vertices = deformados;
        malha.uv = sprite.uv;
        malha.triangles = tris;
        go.AddComponent<MeshFilter>().sharedMesh = malha;

        cores = new Color32[original.Length];
        malha.colors32 = cores;

        // Mesmo material dos sprites da cena (a cor preta vem das cores dos vértices)
        material = new Material(dono.sharedMaterial);
        material.mainTexture = sprite.texture;
        render = go.AddComponent<MeshRenderer>();
        render.sharedMaterial = material;
        render.sortingOrder = -15000; // no chão: acima da grama, abaixo das páginas e de tudo em pé
        render.enabled = false;

        // Sombra de contato: elipse do tamanho da base do desenho
        GameObject c = new GameObject("Contato");
        c.transform.SetParent(transform, false);
        c.transform.localPosition = new Vector3(0f, base_ + larguraBase * 0.08f, 0f); // um pouco por baixo do pé
        c.transform.localScale = new Vector3(larguraBase * 1.4f, larguraBase * 0.5f, 1f);
        contato = c.AddComponent<SpriteRenderer>();
        contato.sprite = Elipse();
        contato.sortingOrder = -14999;
        contato.color = Color.clear;
    }

    // Elipse com borda suave, 1x1 unidade, gerada uma vez só
    static Sprite Elipse()
    {
        if (elipse != null) return elipse;
        const int n = 32;
        Texture2D tex = new Texture2D(n, n);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                float a = Mathf.Clamp01((1f - Mathf.Sqrt(dx * dx + dy * dy)) * 5f); // borda suave, miolo cheio
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        elipse = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return elipse;
    }

    void LateUpdate()
    {
        if (lanterna == null) lanterna = FindAnyObjectByType<ControleLanterna>();
        if (lanterna == null || !lanterna.TemLuz) { Esconder(); return; }

        Vector2 luz = lanterna.transform.position;
        Vector2 pe = transform.TransformPoint(new Vector3(0f, base_, 0f));
        Vector2 paraObjeto = pe - luz;
        float distancia = paraObjeto.magnitude;
        float raio = lanterna.RaioAtual;
        if (distancia > raio + 1f || distancia < 0.01f) { Esconder(); return; }

        // Força da sombra: aparece e some aos poucos perto do fim da luz e na borda do cone
        float porDistancia = Mathf.Clamp01((raio + 1f - distancia) / 2.5f);
        float meioAngulo = lanterna.AnguloAtual * 0.5f;
        float angulo = Vector2.Angle(lanterna.DirecaoDaLuz(), paraObjeto);
        float porAngulo = meioAngulo >= 179f ? 1f : Mathf.Clamp01((meioAngulo + 20f - angulo) / 25f);
        float forca = porDistancia * porAngulo;
        if (forca <= 0f) { Esconder(); return; }

        contato.color = new Color(0f, 0f, 0f, 0.85f * forca);
        render.enabled = projetada;
        if (!projetada) return;

        Color32 preto = new Color32(0, 0, 0, (byte)(255f * opacidade * forca));
        for (int i = 0; i < cores.Length; i++) cores[i] = preto;
        malha.colors32 = cores;

        // Direção da sombra em coordenadas locais (o objeto não gira, só tem escala)
        Vector2 direcao = paraObjeto / distancia;
        float estica = comprimento * (0.5f + 0.7f * Mathf.Clamp01(distancia / raio));
        Vector2 empurrao = direcao * estica; // quanto cada unidade de altura anda no chão
        empurrao.y *= achatamento;

        float espelho = dono.flipX ? -1f : 1f;
        for (int i = 0; i < original.Length; i++)
        {
            float x = original[i].x * espelho;
            float altura = Mathf.Max(0f, original[i].y - base_);
            Vector2 p = new Vector2(x, base_) + empurrao * altura;
            deformados[i] = new Vector3(p.x, p.y, 0f);
        }
        malha.vertices = deformados;
        malha.RecalculateBounds();
    }

    void Esconder()
    {
        render.enabled = false;
        contato.color = Color.clear;
    }

    void OnDestroy()
    {
        if (material != null) Destroy(material);
        if (malha != null) Destroy(malha);
    }

    // Altura (local) da primeira linha visível do sprite e a largura do desenho perto dela.
    // Sem acesso aos pixels, usa a borda de baixo e metade da largura.
    static float BaseDoDesenho(Sprite sprite, out float largura)
    {
        float ppu = sprite.pixelsPerUnit;
        float borda = -sprite.pivot.y / ppu;
        largura = sprite.rect.width / ppu * 0.5f;
        if (!sprite.texture.isReadable) return borda;

        Rect r = sprite.rect;
        int w = (int)r.width, h = (int)r.height;
        Color32[] px = sprite.texture.GetPixels32();
        int larguraTex = sprite.texture.width;
        bool Visivel(int x, int y) => px[((int)r.y + y) * larguraTex + (int)r.x + x].a >= 128;

        int baseY = -1;
        for (int y = 0; y < h && baseY < 0; y++)
            for (int x = 0; x < w; x++)
                if (Visivel(x, y)) { baseY = y; break; }
        if (baseY < 0) return borda;

        // Largura nas linhas de baixo (uns 10% da altura)
        int esq = w, dir = -1;
        for (int y = baseY; y < Mathf.Min(h, baseY + Mathf.Max(2, h / 10)); y++)
            for (int x = 0; x < w; x++)
                if (Visivel(x, y)) { esq = Mathf.Min(esq, x); dir = Mathf.Max(dir, x); }
        if (dir >= esq) largura = (dir - esq + 1) / ppu;

        return borda + baseY / ppu;
    }
}

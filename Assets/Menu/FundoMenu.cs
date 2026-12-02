using UnityEngine;
using UnityEngine.UI;

// Fundo animado dos menus: chiado de TV, vinheta escura e o rosto do Kowa
// aparecendo de vez em quando. Usa tempo "unscaled" porque o menu pausa o jogo.
public class FundoMenu : MonoBehaviour
{
    private RawImage chiado;
    private Texture2D texChiado;
    private Image rosto;
    private float proximoChiado;
    private float proximaAparicao;
    private float fimAparicao;

    public static FundoMenu Criar(Transform painel, bool mostrarKowa)
    {
        FundoMenu f = painel.gameObject.AddComponent<FundoMenu>();

        // Rosto do Kowa bem apagado, atrás de tudo
        Sprite spriteKowa = mostrarKowa ? Resources.Load<Sprite>("Sprites/Kowa/kowa") : null;
        if (spriteKowa != null)
        {
            f.rosto = UIFabrica.CriarImagem("Kowa", painel, new Color(1f, 1f, 1f, 0.05f));
            f.rosto.sprite = spriteKowa;
            f.rosto.preserveAspect = true;
            f.rosto.raycastTarget = false;
            UIFabrica.Posicionar(f.rosto.rectTransform, new Vector2(0f, 20f), new Vector2(1100f, 800f));
            f.rosto.transform.SetAsFirstSibling();
        }

        // Chiado: textura pequena de ruído esticada na tela
        f.texChiado = new Texture2D(160, 90);
        f.texChiado.filterMode = FilterMode.Point;
        f.chiado = UIFabrica.CriarRect("Chiado", painel).gameObject.AddComponent<RawImage>();
        f.chiado.texture = f.texChiado;
        f.chiado.color = new Color(1f, 1f, 1f, 0.035f);
        f.chiado.raycastTarget = false;
        UIFabrica.Preencher(f.chiado.rectTransform);
        f.chiado.transform.SetSiblingIndex(spriteKowa != null ? 1 : 0);
        f.GerarChiado();

        // Vinheta: escurece as bordas
        RawImage vinheta = UIFabrica.CriarRect("Vinheta", painel).gameObject.AddComponent<RawImage>();
        vinheta.texture = GerarVinheta();
        vinheta.raycastTarget = false;
        UIFabrica.Preencher(vinheta.rectTransform);
        vinheta.transform.SetSiblingIndex(f.chiado.transform.GetSiblingIndex() + 1);

        f.proximaAparicao = Time.unscaledTime + Random.Range(2f, 5f);
        return f;
    }

    void Update()
    {
        float agora = Time.unscaledTime;

        if (agora >= proximoChiado)
        {
            proximoChiado = agora + 0.06f;
            GerarChiado();
        }

        if (rosto == null) return;

        // De tempos em tempos o rosto "pisca" mais forte, tremendo um pouco
        if (agora >= proximaAparicao)
        {
            fimAparicao = agora + Random.Range(0.12f, 0.35f);
            proximaAparicao = agora + Random.Range(4f, 9f);
        }

        bool aparecendo = agora < fimAparicao;
        rosto.color = new Color(1f, 1f, 1f, aparecendo ? Random.Range(0.18f, 0.35f) : 0.05f);
        rosto.rectTransform.anchoredPosition = aparecendo
            ? new Vector2(Random.Range(-12f, 12f), 20f + Random.Range(-6f, 6f))
            : new Vector2(0f, 20f);
    }

    void GerarChiado()
    {
        Color32[] px = new Color32[texChiado.width * texChiado.height];
        for (int i = 0; i < px.Length; i++)
        {
            byte v = (byte)Random.Range(0, 256);
            px[i] = new Color32(v, v, v, 255);
        }
        texChiado.SetPixels32(px);
        texChiado.Apply();
    }

    static Texture2D GerarVinheta()
    {
        const int n = 128;
        Texture2D tex = new Texture2D(n, n);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                float dx = (x - n / 2f) / (n / 2f);
                float dy = (y - n / 2f) / (n / 2f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01((d - 0.45f) / 0.75f);
                tex.SetPixel(x, y, new Color(0f, 0f, 0f, a * 0.9f));
            }
        }
        tex.Apply();
        return tex;
    }
}

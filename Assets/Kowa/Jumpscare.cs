using UnityEngine;
using UnityEngine.UI;

// Tela de susto quando o Kowa pega o jogador sem páginas:
// o rosto dele cresce na tela tremendo, com flash vermelho e um grito de estática.
// Quando termina, chama a tela de derrota.
public class Jumpscare : MonoBehaviour
{
    public float duracao = 1.4f;

    private System.Action aoTerminar;
    private float inicio;
    private RectTransform rosto;
    private Image imgRosto;
    private Image flash;
    private RawImage chiado;
    private Texture2D texChiado;

    public static void Tocar(System.Action aoTerminar)
    {
        Sprite sprite = Resources.Load<Sprite>("Sprites/Kowa/kowa");
        if (sprite == null) { aoTerminar?.Invoke(); return; } // sem sprite, vai direto pra derrota

        GameObject go = new GameObject("Jumpscare");
        Jumpscare j = go.AddComponent<Jumpscare>();
        j.aoTerminar = aoTerminar;
        j.Montar(sprite);
    }

    void Montar(Sprite sprite)
    {
        Time.timeScale = 0f; // congela o jogo durante o susto
        inicio = Time.unscaledTime;

        Canvas canvas = UIFabrica.CriarCanvas("Canvas Jumpscare", transform, 500, new Vector2(1600f, 900f));

        Image fundo = UIFabrica.CriarImagem("Fundo", canvas.transform, Color.black);
        UIFabrica.Preencher(fundo.rectTransform);

        imgRosto = UIFabrica.CriarImagem("Kowa", canvas.transform, Color.white);
        imgRosto.sprite = sprite;
        imgRosto.preserveAspect = true;
        rosto = imgRosto.rectTransform;
        UIFabrica.Posicionar(rosto, Vector2.zero, new Vector2(1600f, 1160f));

        texChiado = new Texture2D(160, 90);
        texChiado.filterMode = FilterMode.Point;
        chiado = UIFabrica.CriarRect("Chiado", canvas.transform).gameObject.AddComponent<RawImage>();
        chiado.texture = texChiado;
        chiado.color = new Color(1f, 1f, 1f, 0.15f);
        UIFabrica.Preencher(chiado.rectTransform);

        flash = UIFabrica.CriarImagem("Flash", canvas.transform, new Color(0.8f, 0f, 0f, 0.6f));
        UIFabrica.Preencher(flash.rectTransform);

        // Grito: ruído alto misturado com um tom grave que desce
        AudioSource som = gameObject.AddComponent<AudioSource>();
        som.clip = GerarGrito(duracao);
        som.volume = 1f;
        som.ignoreListenerPause = true;
        som.Play();
    }

    void Update()
    {
        float t = (Time.unscaledTime - inicio) / duracao;

        // O rosto avança rápido no começo e treme o tempo todo
        float escala = Mathf.Lerp(0.15f, 0.85f, 1f - Mathf.Pow(1f - Mathf.Clamp01(t * 2.5f), 3f));
        float tremor = 30f * (1f - t * 0.5f);
        rosto.localScale = Vector3.one * escala;
        rosto.anchoredPosition = new Vector2(Random.Range(-tremor, tremor), Random.Range(-tremor, tremor));

        // Alterna o rosto normal com tons avermelhados, como um sinal falhando
        imgRosto.color = Random.value < 0.25f ? new Color(1f, 0.4f, 0.4f, 1f) : Color.white;
        flash.color = new Color(0.8f, 0f, 0f, Random.value < 0.3f ? 0.45f : 0.08f);

        Color32[] px = new Color32[texChiado.width * texChiado.height];
        for (int i = 0; i < px.Length; i++)
        {
            byte v = (byte)Random.Range(0, 256);
            px[i] = new Color32(v, v, v, 255);
        }
        texChiado.SetPixels32(px);
        texChiado.Apply();

        if (t >= 1f)
        {
            aoTerminar?.Invoke();
            Destroy(gameObject);
        }
    }

    static AudioClip GerarGrito(float duracao)
    {
        int taxa = 44100;
        int n = (int)(taxa * duracao);
        float[] dados = new float[n];
        float fase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float freq = Mathf.Lerp(320f, 90f, t);              // tom que desce
            fase += 2f * Mathf.PI * freq / taxa;
            float tom = Mathf.Sign(Mathf.Sin(fase)) * 0.35f;    // onda quadrada, mais áspera
            float ruido = Random.Range(-1f, 1f) * 0.6f;
            float envelope = Mathf.Min(1f, t * 40f) * (1f - t * 0.6f);
            dados[i] = Mathf.Clamp((tom + ruido) * envelope, -1f, 1f);
        }
        AudioClip clip = AudioClip.Create("Grito", n, 1, taxa, false);
        clip.SetData(dados, 0);
        return clip;
    }
}

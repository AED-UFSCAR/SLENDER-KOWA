using UnityEngine;

// Efeitos sonoros das interações. Os sons são gerados por código na primeira vez
// que tocam (não precisa de arquivo de áudio) e saem por uma fonte de som 2D.
public static class Sons
{
    const int taxa = 44100;

    static AudioSource fonte;
    static AudioClip pagina, entrega, erro, atordoar, pilha;

    public static void Pagina()   { Tocar(pagina ??= GerarPapel(), 0.8f); }
    public static void Entrega()  { Tocar(entrega ??= GerarSino(), 0.9f); }
    public static void Erro()     { Tocar(erro ??= GerarErro(), 0.6f); }
    public static void Atordoar() { Tocar(atordoar ??= GerarChoque(), 0.8f); }
    public static void Pilha()    { Tocar(pilha ??= GerarClique(), 0.7f); }

    static void Tocar(AudioClip clip, float volume)
    {
        // A fonte some quando a cena recarrega; aí cria outra
        if (fonte == null)
        {
            GameObject go = new GameObject("Sons");
            fonte = go.AddComponent<AudioSource>();
            fonte.spatialBlend = 0f;
        }
        fonte.PlayOneShot(clip, volume);
    }

    // Papel sendo pego: ruído curto e "amassado", com alguns estalos
    static AudioClip GerarPapel()
    {
        float[] d = Amostras(0.3f);
        float anterior = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / d.Length;
            float ruido = Random.Range(-1f, 1f);
            anterior = Mathf.Lerp(anterior, ruido, 0.35f);          // tira o chiado mais agudo
            float estalo = Random.value < 0.004f ? Random.Range(-1f, 1f) : 0f;
            float env = Mathf.Min(1f, t * 30f) * (1f - t) * (0.6f + 0.4f * Mathf.Sin(t * 40f));
            d[i] = (anterior * 0.8f + estalo) * env;
        }
        return Criar("Pagina", d);
    }

    // Entrega no pilar: sino grave e sombrio que vai sumindo
    static AudioClip GerarSino()
    {
        float[] d = Amostras(1.6f);
        float[] freqs = { 220f, 330f, 466f, 659f };
        float[] pesos = { 0.5f, 0.3f, 0.2f, 0.1f };
        for (int i = 0; i < d.Length; i++)
        {
            float s = (float)i / taxa;
            float v = 0f;
            for (int k = 0; k < freqs.Length; k++) v += Mathf.Sin(2f * Mathf.PI * freqs[k] * s) * pesos[k] * Mathf.Exp(-s * (2f + k));
            d[i] = v * Mathf.Min(1f, s * 200f);
        }
        return Criar("Entrega", d);
    }

    // Página errada / pilha vazia: zumbido grave e curto
    static AudioClip GerarErro()
    {
        float[] d = Amostras(0.25f);
        for (int i = 0; i < d.Length; i++)
        {
            float s = (float)i / taxa;
            float t = (float)i / d.Length;
            d[i] = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 90f * s)) * 0.4f * (1f - t);
        }
        return Criar("Erro", d);
    }

    // Flash atordoando o Kowa: choque elétrico que desce de tom
    static AudioClip GerarChoque()
    {
        float[] d = Amostras(0.45f);
        float fase = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / d.Length;
            fase += 2f * Mathf.PI * Mathf.Lerp(1400f, 150f, t) / taxa;
            float onda = Mathf.Sign(Mathf.Sin(fase)) * 0.5f + Random.Range(-1f, 1f) * 0.4f;
            d[i] = onda * (1f - t) * Mathf.Min(1f, t * 80f);
        }
        return Criar("Atordoar", d);
    }

    // Pilha coletada: dois bipes curtos subindo
    static AudioClip GerarClique()
    {
        float[] d = Amostras(0.22f);
        for (int i = 0; i < d.Length; i++)
        {
            float s = (float)i / taxa;
            float t = (float)i / d.Length;
            float f = t < 0.5f ? 660f : 990f;
            d[i] = Mathf.Sin(2f * Mathf.PI * f * s) * 0.5f * (1f - (t % 0.5f) * 2f);
        }
        return Criar("Pilha", d);
    }

    static float[] Amostras(float segundos)
    {
        return new float[(int)(taxa * segundos)];
    }

    static AudioClip Criar(string nome, float[] dados)
    {
        AudioClip clip = AudioClip.Create(nome, dados.Length, 1, taxa, false);
        clip.SetData(dados, 0);
        return clip;
    }
}

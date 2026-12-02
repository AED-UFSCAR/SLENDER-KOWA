using UnityEngine;

// Faz o título falhar de vez em quando, como uma TV com mau contato.
// A sombra vermelha fica atrás e se desloca durante a falha.
public class TituloTremido : MonoBehaviour
{
    public TextoUI titulo;
    public TextoUI sombra;

    private Vector2 posTitulo, posSombra;
    private Color corTitulo;
    private float proximaFalha;
    private float fimFalha;

    void Start()
    {
        posTitulo = titulo.rectTransform.anchoredPosition;
        posSombra = sombra.rectTransform.anchoredPosition;
        corTitulo = titulo.Cor;
        proximaFalha = Time.unscaledTime + Random.Range(1.5f, 4f);
    }

    void Update()
    {
        float agora = Time.unscaledTime;
        if (agora >= proximaFalha)
        {
            fimFalha = agora + Random.Range(0.08f, 0.25f);
            proximaFalha = agora + Random.Range(2f, 6f);
        }

        if (agora < fimFalha)
        {
            titulo.rectTransform.anchoredPosition = posTitulo + new Vector2(Random.Range(-6f, 6f), 0f);
            sombra.rectTransform.anchoredPosition = posSombra + new Vector2(Random.Range(-14f, 14f), Random.Range(-4f, 4f));
            titulo.Cor = new Color(corTitulo.r, corTitulo.g, corTitulo.b, Random.Range(0.4f, 1f));
        }
        else
        {
            titulo.rectTransform.anchoredPosition = posTitulo;
            sombra.rectTransform.anchoredPosition = posSombra;
            titulo.Cor = corTitulo;
        }
    }
}

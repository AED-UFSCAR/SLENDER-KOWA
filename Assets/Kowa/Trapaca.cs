using UnityEngine;

// Código secreto, estilo GTA: digitar 0413 durante o jogo congela ou solta o Kowa.
// Útil para testar o mapa e tirar prints sem ser perseguido.
public class Trapaca : MonoBehaviour
{
    const string codigo = "0413";

    public static bool KowaCongelado { get; private set; }

    private string digitado = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Criar()
    {
        if (FindAnyObjectByType<Trapaca>() != null) return;
        GameObject go = new GameObject("Trapaca");
        DontDestroyOnLoad(go);
        go.AddComponent<Trapaca>();
    }

    void Update()
    {
        foreach (char c in Input.inputString)
        {
            if (!char.IsDigit(c)) continue;

            // Guarda só os últimos dígitos, do tamanho do código
            digitado += c;
            if (digitado.Length > codigo.Length) digitado = digitado.Substring(digitado.Length - codigo.Length);

            if (digitado == codigo)
            {
                digitado = "";
                KowaCongelado = !KowaCongelado;
                HudPilha.Aviso(KowaCongelado ? "TRAPAÇA: Kowa congelado" : "TRAPAÇA: Kowa solto",
                               new Color(0.6f, 0.8f, 1f, 1f));
            }
        }
    }
}

using UnityEngine;

// Quem está mais embaixo na tela é desenhado na frente (visão de cima, estilo 3/4).
// "pes" é a distância do centro do sprite até os pés.
public class OrdenarPorY : MonoBehaviour
{
    public float pes = 0f;
    public bool estatico = false; // árvores e pilares não se mexem: calcula uma vez só

    private SpriteRenderer sr;

    public static int Ordem(float yDosPes)
    {
        return Mathf.RoundToInt(-yDosPes * 10f);
    }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        Atualizar();
        if (estatico) enabled = false;
    }

    void LateUpdate()
    {
        Atualizar();
    }

    void Atualizar()
    {
        if (sr != null) sr.sortingOrder = Ordem(transform.position.y + pes);
    }
}

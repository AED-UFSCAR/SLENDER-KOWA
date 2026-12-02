using UnityEngine;
using UnityEngine.Tilemaps;

// Monta o chão do mapa (o Tilemap "Tilemap") com os sprites de grama,
// sorteando uma das variações em cada célula para não ficar repetitivo.
// Os sprites ficam em Assets/Resources/Sprites/Mapa (grama1, grama2, grama3).
public static class ChaoGrama
{
    public static void Aplicar(float raioMapa)
    {
        GameObject go = GameObject.Find("Tilemap");
        Tilemap chao = go != null ? go.GetComponent<Tilemap>() : null;
        if (chao == null) return;

        Tile[] gramas = CarregarTiles("grama1", "grama2", "grama3");
        if (gramas.Length == 0) return;

        chao.color = Color.white;
        chao.ClearAllTiles();

        // Preenche um círculo um pouco maior que o mapa, para a borda não ficar vazia
        int r = Mathf.CeilToInt(raioMapa + 12f);
        for (int x = -r; x <= r; x++)
        {
            for (int y = -r; y <= r; y++)
            {
                if (x * x + y * y > r * r) continue;

                // Sorteio fixo pela posição: o mapa fica igual sempre que o jogo abre
                int indice = Mathf.Abs(x * 73856093 ^ y * 19349663) % gramas.Length;
                chao.SetTile(new Vector3Int(x, y, 0), gramas[indice]);
            }
        }

        // O chão fica atrás de tudo
        TilemapRenderer tr = go.GetComponent<TilemapRenderer>();
        if (tr != null) tr.sortingOrder = -20000;
    }

    static Tile[] CarregarTiles(params string[] nomes)
    {
        System.Collections.Generic.List<Tile> tiles = new System.Collections.Generic.List<Tile>();
        foreach (string nome in nomes)
        {
            Sprite s = Resources.Load<Sprite>("Sprites/Mapa/" + nome);
            if (s == null) continue;

            Tile t = ScriptableObject.CreateInstance<Tile>();
            t.sprite = s;
            t.color = Color.white;
            tiles.Add(t);
        }
        return tiles.ToArray();
    }
}

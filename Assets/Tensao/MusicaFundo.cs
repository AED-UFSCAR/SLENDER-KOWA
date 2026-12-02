using UnityEngine;

// Música de fundo em loop (Assets/Resources/Audio/musica_fundo.mp3).
// Criada uma vez só e mantida entre recargas da cena, para não recomeçar
// toda vez que o jogador volta ao menu.
public class MusicaFundo : MonoBehaviour
{
    public static float volume = 0.35f;

    static MusicaFundo instancia;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        if (instancia != null) return;

        AudioClip musica = Resources.Load<AudioClip>("Audio/musica_fundo");
        if (musica == null) return;

        GameObject go = new GameObject("Musica de Fundo");
        DontDestroyOnLoad(go);
        instancia = go.AddComponent<MusicaFundo>();

        AudioSource fonte = go.AddComponent<AudioSource>();
        fonte.clip = musica;
        fonte.loop = true;
        fonte.volume = volume;
        fonte.spatialBlend = 0f;
        fonte.Play();
    }
}

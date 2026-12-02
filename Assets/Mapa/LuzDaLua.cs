using UnityEngine;
using UnityEngine.Rendering.Universal;

// Ajusta a luz global da cena para parecer luar: azul e bem fraca,
// só para ver o contorno das coisas sem tirar o clima escuro nem o papel da lanterna.
public static class LuzDaLua
{
    public static Color cor = new Color(0.45f, 0.5f, 0.95f, 1f);
    public static float intensidade = 0.4f;

    public static void Aplicar()
    {
        foreach (Light2D luz in Object.FindObjectsByType<Light2D>())
        {
            if (luz.lightType != Light2D.LightType.Global) continue;
            luz.color = cor;
            luz.intensity = intensidade;
        }
    }
}

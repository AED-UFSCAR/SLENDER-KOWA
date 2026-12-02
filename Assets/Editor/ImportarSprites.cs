using UnityEditor;

// Toda imagem colocada em Assets/Resources/Sprites já entra configurada como pixel art
public class ImportarSprites : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.Replace('\\', '/').Contains("Assets/Resources/Sprites/")) return;

        TextureImporter imp = (TextureImporter)assetImporter;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 32;
        imp.filterMode = UnityEngine.FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true;
        imp.isReadable = true; // a Sombra lê os pixels para montar o contorno exato
    }
}

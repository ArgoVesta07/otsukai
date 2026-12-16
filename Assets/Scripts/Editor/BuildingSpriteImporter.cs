using UnityEditor;
using UnityEngine;

// Import settings for the blockout sprites in Assets/Art/Buildings and Assets/Art/Interior (Design/sprites/buildings.js)
// the temporary characters / props in Assets/Art/TempSprites (Design/sprites/placeholders.js) and the ground tiles in
// Assets/Art/Terrain (Design/sprites/terrain.js), the item icons in Assets/Art/Items (Design/art, Gemini + pixelize) and
// the railway art in Assets/Art/Railway (Design/sprites/crossing.js):
// pixel-art sprites at 32 pixels per unit (1 tile = 1 unit = 32 px), point filter, no compression, centre pivot (Visual sits at half height).
public class BuildingSpriteImporter : AssetPostprocessor
{
    static readonly string[] Folders = { "Assets/Art/Buildings/", "Assets/Art/Interior/", "Assets/Art/TempSprites/", "Assets/Art/Terrain/",
                                              "Assets/Art/Items/", "Assets/Art/Railway/" };
    const float PixelsPerUnit = 32f;

    // Bump when the settings change, so Unity reimports every texture in these folders.
    public override uint GetVersion() => 2;

    void OnPreprocessTexture()
    {
        bool ours = false;
        foreach (string f in Folders) ours |= assetPath.StartsWith(f);
        if (!ours) return;

        TextureImporter ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = PixelsPerUnit;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
    }
}

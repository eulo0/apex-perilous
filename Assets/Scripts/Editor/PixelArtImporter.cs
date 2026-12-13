using UnityEditor;
using UnityEngine;

namespace EliteClone.Editor
{
    /// <summary>
    /// Enforces the project's pixel-art import rules on every texture under Assets/Art:
    /// Sprite, Point filter, no compression, no mipmaps, 32 pixels per unit.
    /// </summary>
    public class PixelArtImporter : AssetPostprocessor
    {
        private const string ArtRoot = "Assets/Art/";
        private const int PixelsPerUnit = 32;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtRoot)) return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;

            // Full Rect meshes so sprites can be drawn Tiled (starfield) without warnings.
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }
    }
}

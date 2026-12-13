using UnityEditor;
using UnityEngine;

namespace EliteClone.Editor
{
    /// <summary>
    /// Keeps the web build small: every clip under Assets/Audio is Vorbis-compressed and mono.
    /// Short SFX decompress on load (no hitch when played); anything under Audio/Music streams.
    /// </summary>
    public class AudioImporterRules : AssetPostprocessor
    {
        private const string AudioRoot = "Assets/Audio/";

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(AudioRoot)) return;

            var importer = (AudioImporter)assetImporter;
            bool isMusic = assetPath.StartsWith(AudioRoot + "Music/");
            importer.forceToMono = !isMusic;
            importer.loadInBackground = isMusic;

            var settings = importer.defaultSampleSettings;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = isMusic ? 0.5f : 0.6f;
            settings.loadType = isMusic ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            settings.sampleRateSetting = AudioSampleRateSetting.OptimizeSampleRate;
            importer.defaultSampleSettings = settings;
        }
    }
}

using System.IO;
using System.Linq;
using CarrierGame.Demo;
using CarrierGame.Voice;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Carrier.EditorTools
{
    /// <summary>The licences of what the game ships from others, put beside the players:
    ///   - CMU Flite's (the live voice, Plugins/x86_64), whose licence asks for its notice to go
    ///     with the library, with the CMU ARCTIC voices' (the bridge officers' .flitevox files):
    ///     THIRD_PARTY_FLITE.txt. The voices go beside the players too (flite-voices, 26 MB):
    ///     they're kept in Tools/Voice/flite/voices, not in the project's assets, so the web build
    ///     never has them.
    ///   - Vosk's (the offline voice commands: its library in Plugins/x86_64 with the MinGW
    ///     runtime, and its model): THIRD_PARTY_VOSK.txt, and the model (vosk-model, 40 MB), kept
    ///     in Tools/Voice for the same reason.
    ///   - The Piper voices' (the stock clips in Resources, in every build, the web's too):
    ///     THIRD_PARTY_PIPER.txt.
    /// Flite and Vosk go beside the Windows and Linux players only (the web build has neither).</summary>
    public class ThirdPartyNotices : IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;
        const string Flite = "Assets/Carrier/Plugins/x86_64/FLITE_LICENSE.txt";
        const string FliteVoices = "Tools/Voice/flite/voices";
        const string Vosk = "Tools/Voice/VOSK_LICENSE.txt";
        const string Piper = "Tools/Voice/THIRD_PARTY_PIPER.txt";
        const string VoskModel = "Tools/Voice/" + VoskRecognizer.ModelFolder;

        public void OnPostprocessBuild(BuildReport report)
        {
            var t = report.summary.platform;
            bool desktop = t == BuildTarget.StandaloneWindows64 || t == BuildTarget.StandaloneLinux64;
            if (!desktop && t != BuildTarget.WebGL) return;
            // (a desktop build's path is its executable; the web build's is its folder)
            string dir = desktop ? Path.GetDirectoryName(report.summary.outputPath) : report.summary.outputPath;
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            if (File.Exists(Piper)) File.Copy(Piper, Path.Combine(dir, "THIRD_PARTY_PIPER.txt"), true);
            if (!desktop) return;
            if (File.Exists(Flite))
            {
                // (Flite's licence, then the voices')
                string text = File.ReadAllText(Flite);
                string voices = Path.Combine(FliteVoices, "LICENSE.txt");
                if (File.Exists(voices)) text += "\n\n" + File.ReadAllText(voices);
                File.WriteAllText(Path.Combine(dir, "THIRD_PARTY_FLITE.txt"), text);
                Debug.Log($"[Build] Flite's licence put beside the player ({dir})");
            }
            CopyVoices(dir);
            if (File.Exists(Vosk)) File.Copy(Vosk, Path.Combine(dir, "THIRD_PARTY_VOSK.txt"), true);
            CopyModel(dir);
        }

        /// <summary>The officers' .flitevox voices beside the player, as the game looks for them
        /// (Speakers.FindVoices). Without them the officers share slt, each at her own pitch and pace.</summary>
        static void CopyVoices(string dir)
        {
            var files = Directory.Exists(FliteVoices) ? Directory.GetFiles(FliteVoices, "*.flitevox").Where(Speakers.IsVoiceFile).ToArray() : new string[0];
            if (files.Length == 0)
            {
                Debug.LogWarning($"[Build] no .flitevox voices in {FliteVoices} (or only Git LFS's pointers to them: git lfs pull): " +
                                 "the bridge officers' live voices are all slt");
                return;
            }
            string to = Path.Combine(dir, Speakers.VoicesFolder);
            if (Directory.Exists(to)) Directory.Delete(to, true);
            Directory.CreateDirectory(to);
            long bytes = 0;
            foreach (var f in files)
            {
                File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
                bytes += new FileInfo(f).Length;
            }
            string licence = Path.Combine(FliteVoices, "LICENSE.txt");
            if (File.Exists(licence)) File.Copy(licence, Path.Combine(to, "LICENSE.txt"), true);
            Debug.Log($"[Build] the officers' voices ({files.Length} files, {bytes / (1024 * 1024)} MB) put beside the player ({dir})");
        }

        /// <summary>Vosk's model beside the player, as the game looks for it (VoskRecognizer.FindModel).</summary>
        static void CopyModel(string dir)
        {
            string to = Path.Combine(dir, VoskRecognizer.ModelFolder);
            var mdl = new FileInfo(Path.Combine(VoskModel, "am", "final.mdl"));
            if (!mdl.Exists || mdl.Length < 100000)
            {
                Debug.LogWarning($"[Build] no Vosk model in {VoskModel} (or only Git LFS's pointers to it: git lfs pull): " +
                                 "the player's voice commands have only Windows' own recognition (none on Linux)");
                return;
            }
            if (Directory.Exists(to)) Directory.Delete(to, true);
            long bytes = 0;
            int files = 0;
            foreach (var f in Directory.GetFiles(VoskModel, "*", SearchOption.AllDirectories))
            {
                string rel = f.Substring(VoskModel.Length).TrimStart('/', '\\');
                string dst = Path.Combine(to, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(dst));
                File.Copy(f, dst, true);
                bytes += new FileInfo(f).Length;
                files++;
            }
            Debug.Log($"[Build] Vosk's licence and model ({files} files, {bytes / (1024 * 1024)} MB) put beside the player ({dir})");
        }
    }
}

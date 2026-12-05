using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

namespace ActionCombat.Editor
{
    /// <summary>
    /// Automates Mixamo FBX import configuration for the Action Combat Framework.
    /// Two-pass import: character models first (to create avatars), then animations.
    /// All Mixamo FBX files contain a skeleton, so all use CreateFromThisModel.
    ///
    /// Usage: Drop Mixamo FBX files into Assets/Project/Art/Mixamo/
    ///        Then run ActionCombat > Import Mixamo Assets
    /// </summary>
    public static class MixamoImporter
    {
        private const string MixamoPath = "Assets/Project/Art/Mixamo";

        private static readonly string[] CharacterKeywords =
        {
            "y bot", "ybot",
            "mutant",
            "vampire a lusth", "vampire",
            "paladin j nordstrom", "paladin"
        };

        [MenuItem("ActionCombat/Import Mixamo Assets")]
        public static void ImportAll()
        {
            if (!AssetDatabase.IsValidFolder(MixamoPath))
            {
                EnsureFolder("Assets/Project/Art");
                AssetDatabase.CreateFolder("Assets/Project/Art", "Mixamo");
                UnityEngine.Debug.Log("[MixamoImporter] Created Mixamo folder. Drop FBX files there and run again.");
                return;
            }

            string[] fbxGuids = AssetDatabase.FindAssets("t:Model", new[] { MixamoPath });
            if (fbxGuids.Length == 0)
            {
                UnityEngine.Debug.LogWarning("[MixamoImporter] No models found in " + MixamoPath);
                return;
            }

            var characterPaths = new List<string>();
            var animationPaths = new List<string>();

            foreach (string guid in fbxGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string fileName = Path.GetFileNameWithoutExtension(path);

                if (IsCharacterModel(fileName))
                    characterPaths.Add(path);
                else
                    animationPaths.Add(path);
            }

            // Pass 1: character models
            foreach (string path in characterPaths)
                ConfigureModel(path, true);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            UnityEngine.Debug.Log($"[MixamoImporter] Pass 1: {characterPaths.Count} character models imported.");

            // Pass 2: animation-only files
            foreach (string path in animationPaths)
                ConfigureModel(path, false);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            UnityEngine.Debug.Log($"[MixamoImporter] Pass 2: {animationPaths.Count} animations imported.");
            UnityEngine.Debug.Log($"[MixamoImporter] Done. Total: {characterPaths.Count} characters, {animationPaths.Count} animations.");
        }

        private static void ConfigureModel(string path, bool isCharacter)
        {
            string fileName = Path.GetFileNameWithoutExtension(path);
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) return;

            // Mutant model has non-standard bone names (LeftHand missing).
            // Use Generic for Mutant files — its dedicated anims share the same skeleton.
            bool isMutant = fileName.ToLower().Contains("mutant");
            if (isMutant)
            {
                importer.animationType = ModelImporterAnimationType.Generic;
            }
            else
            {
                importer.animationType = ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            }

            importer.importBlendShapes = false;
            importer.importVisibility = false;
            importer.importCameras = false;
            importer.importLights = false;

            if (isCharacter)
            {
                importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
                importer.materialLocation = ModelImporterMaterialLocation.InPrefab;
            }

            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips.Length > 0)
            {
                for (int i = 0; i < clips.Length; i++)
                {
                    clips[i].name = SanitizeAnimName(fileName);
                    clips[i].loopTime = IsLoopingAnim(fileName);
                    clips[i].lockRootRotation = true;
                    clips[i].lockRootHeightY = true;
                    clips[i].lockRootPositionXZ = true;
                    clips[i].keepOriginalOrientation = true;
                    clips[i].keepOriginalPositionXZ = true;
                    clips[i].keepOriginalPositionY = true;
                }
                importer.clipAnimations = clips;
            }

            importer.SaveAndReimport();
            UnityEngine.Debug.Log($"[MixamoImporter] Configured: {fileName} ({(isCharacter ? "character" : "animation")})");
        }

        private static bool IsCharacterModel(string fileName)
        {
            string lower = fileName.ToLower().Replace("_", " ").Replace("-", " ");
            foreach (string keyword in CharacterKeywords)
            {
                if (lower.Contains(keyword)) return true;
            }
            return false;
        }

        private static string SanitizeAnimName(string fileName)
        {
            return fileName.Replace(" ", "").Replace("_", "").Replace("-", "");
        }

        private static bool IsLoopingAnim(string fileName)
        {
            string lower = fileName.ToLower();
            if (lower.Contains("idle")) return true;
            if (lower.Contains("run")) return true;
            if (lower.Contains("walk")) return true;
            if (lower.Contains("block")) return true;
            return false;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string folderName = Path.GetFileName(path);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}

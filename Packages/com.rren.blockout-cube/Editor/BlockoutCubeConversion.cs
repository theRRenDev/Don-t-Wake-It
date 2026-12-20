using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RRen.BlockoutCube.Editor
{
    // Converts the original wrapper layout only when its generated child can be safely replaced.
    internal static class BlockoutCubeConversion
    {
        private const string Action = "Convert Blockout Cube to Single Object";
        private const string BuiltInAssetGuid = "0000000000000000e000000000000000";
        private const long BuiltInCubeId = 10202;

        internal static bool TryConvert(BlockoutCube cube, out string reason)
        {
            reason = GetBlocker(cube);
            if (reason != null) return false;

            Transform visual = cube.Visual;
            Mesh source = visual.GetComponent<MeshFilter>().sharedMesh;
            MeshRenderer visualRenderer = visual.GetComponent<MeshRenderer>();
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(Action);
            bool hasOnlyGeneratedComponents = cube.GetComponents<Component>().Length == 3;
            MeshFilter rootFilter = Undo.AddComponent<MeshFilter>(cube.gameObject);
            MeshRenderer rootRenderer = Undo.AddComponent<MeshRenderer>(cube.gameObject);
            if (hasOnlyGeneratedComponents)
            {
                ComponentUtility.MoveComponentDown(cube);
                ComponentUtility.MoveComponentDown(cube);
            }
            Undo.RecordObject(rootRenderer, Action);
            EditorUtility.CopySerialized(visualRenderer, rootRenderer);
            BlockoutCubeEditing.ConfigureRootMesh(cube, cube.Bounds, rootFilter, source, true);
            Undo.DestroyObjectImmediate(visual.gameObject);
            Undo.SetCurrentGroupName(Action);
            Undo.CollapseUndoOperations(group);
            return true;
        }

        private static string GetBlocker(BlockoutCube cube)
        {
            if (!BlockoutCubeEditing.IsEditable(cube) || cube.HasRootMesh || cube.Visual == null)
            {
                return "Select a legacy Blockout Cube in Edit Mode.";
            }

            if (PrefabUtility.IsPartOfPrefabInstance(cube))
            {
                return "Open the source prefab in Prefab Mode to convert its generated Visual child.";
            }

            Transform visual = cube.Visual;
            if (visual.name != "Visual" || visual.childCount != 0 || visual.GetComponents<Component>().Length != 3 ||
                !visual.gameObject.activeSelf || visual.gameObject.layer != cube.gameObject.layer ||
                visual.gameObject.tag != cube.gameObject.tag || visual.gameObject.hideFlags != HideFlags.None ||
                GameObjectUtility.GetStaticEditorFlags(visual.gameObject) !=
                GameObjectUtility.GetStaticEditorFlags(cube.gameObject) ||
                visual.localRotation != Quaternion.identity || visual.localPosition != cube.Bounds.center ||
                visual.localScale != cube.Bounds.size)
            {
                return "The Visual child has changes beyond the generated cube layout.";
            }

            if (cube.GetComponent<MeshFilter>() != null || cube.GetComponent<Renderer>() != null)
            {
                return "The root already has rendering components.";
            }

            MeshFilter filter = visual.GetComponent<MeshFilter>();
            MeshRenderer renderer = visual.GetComponent<MeshRenderer>();
            if (filter == null || renderer == null || filter.sharedMesh == null ||
                !AssetDatabase.TryGetGUIDAndLocalFileIdentifier(filter.sharedMesh, out string guid, out long id) ||
                guid != BuiltInAssetGuid || id != BuiltInCubeId || renderer.additionalVertexStreams != null ||
                renderer.HasPropertyBlock())
            {
                return "The Visual child must use the original cube mesh without extra vertex data or a material property block.";
            }

            PrefabStage stage = PrefabStageUtility.GetPrefabStage(cube.gameObject);
            if (stage != null)
            {
                foreach (string path in AssetDatabase.GetAllAssetPaths())
                {
                    if (path == stage.assetPath || !path.StartsWith("Assets/", System.StringComparison.Ordinal) ||
                        (!path.EndsWith(".prefab", System.StringComparison.OrdinalIgnoreCase) &&
                         !path.EndsWith(".unity", System.StringComparison.OrdinalIgnoreCase)))
                    {
                        continue;
                    }

                    if (System.Array.IndexOf(AssetDatabase.GetDependencies(path), stage.assetPath) >= 0)
                    {
                        return $"The prefab is used by {path}. Converting it could discard Visual overrides.";
                    }
                }
            }

            string reference = FindReference(cube, visual, filter, renderer);
            return reference == null ? null : $"The Visual child is referenced by {reference}.";
        }

        private static string FindReference(BlockoutCube cube, Transform visual, MeshFilter filter, MeshRenderer renderer)
        {
            for (int index = 0; index < SceneManager.sceneCount; index++)
            {
                Scene scene = SceneManager.GetSceneAt(index);
                if (!scene.isLoaded || scene == cube.gameObject.scene) continue;

                string reference = FindSceneReference(scene, cube, visual, filter, renderer);
                if (reference != null) return reference;
            }

            return FindSceneReference(cube.gameObject.scene, cube, visual, filter, renderer);
        }

        private static string FindSceneReference(Scene scene, BlockoutCube cube, Transform visual,
            MeshFilter filter, MeshRenderer renderer)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Component component in root.GetComponentsInChildren<Component>(true))
                {
                    if (component == null || component is Transform || component == filter) continue;

                    using (SerializedObject serialized = new SerializedObject(component))
                    {
                        SerializedProperty property = serialized.GetIterator();
                        HashSet<long> visitedReferences = new HashSet<long>();
                        bool includeChildren = true;
                        while (property.Next(includeChildren))
                        {
                            includeChildren = property.propertyType != SerializedPropertyType.ManagedReference ||
                                              visitedReferences.Add(property.managedReferenceId);
                            if (property.propertyType != SerializedPropertyType.ObjectReference ||
                                (component == cube && property.propertyPath == "visual") ||
                                (component == renderer && property.propertyPath == "m_GameObject"))
                            {
                                continue;
                            }

                            Object reference = property.objectReferenceValue;
                            if (reference == visual.gameObject || reference == visual ||
                                reference == filter || reference == renderer)
                            {
                                return $"{component.gameObject.name} ({component.GetType().Name}.{property.propertyPath})";
                            }
                        }
                    }
                }
            }

            return null;
        }
    }
}

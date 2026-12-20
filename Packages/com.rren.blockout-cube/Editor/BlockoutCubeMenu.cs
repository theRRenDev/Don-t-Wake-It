using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace RRen.BlockoutCube.Editor
{
    // Creates a blockout cube with a shared primitive mesh and a root collider.
    internal static class BlockoutCubeMenu
    {
        private const string PrototypeGridMaterialPath =
            "Packages/com.rren.prototype-grid/Runtime/mat_prototype-grid-blue.mat";

        [MenuItem("GameObject/3D Object/Blockout Cube", false, 12)]
        internal static void Create(MenuCommand command)
        {
            GameObject parent = command.context as GameObject;
            PrefabStage prefabStage = PrefabStageUtility.GetCurrentPrefabStage();
            if (prefabStage != null && (parent == null || !prefabStage.IsPartOfPrefabContents(parent)))
            {
                parent = prefabStage.prefabContentsRoot;
            }

            GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Mesh source = primitive.GetComponent<MeshFilter>().sharedMesh;
            Material defaultMaterial = primitive.GetComponent<MeshRenderer>().sharedMaterial;
            Object.DestroyImmediate(primitive);

            GameObject root = new GameObject("BlockoutCube", typeof(BoxCollider), typeof(MeshFilter), typeof(MeshRenderer));
            StageUtility.PlaceGameObjectInCurrentStage(root);
            GameObjectUtility.SetParentAndAlign(root, parent);
            SetUniqueName(root);

            MeshFilter filter = root.GetComponent<MeshFilter>();
            MeshRenderer renderer = root.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = defaultMaterial;
            SetDefaultMaterial(renderer);
            BlockoutCube cube = root.AddComponent<BlockoutCube>();
            BlockoutCubeEditing.ConfigureRootMesh(cube, root.GetComponent<BoxCollider>(), filter, source, false);
            Undo.RegisterCreatedObjectUndo(root, "Create Blockout Cube");
            Selection.activeGameObject = root;
        }

        private static void SetDefaultMaterial(MeshRenderer renderer)
        {
            RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
            if (pipeline == null) return;

            Material material = null;
            if (pipeline.renderPipelineShaderTag == "UniversalPipeline")
            {
                material = AssetDatabase.LoadAssetAtPath<Material>(PrototypeGridMaterialPath);
            }

            if (material == null) material = pipeline.defaultMaterial;
            if (material != null) renderer.sharedMaterial = material;
        }

        private static void SetUniqueName(GameObject root)
        {
            Transform parent = root.transform.parent;
            int suffix = 0;
            while (HasSiblingWithName(root, parent))
            {
                suffix++;
                root.name = $"BlockoutCube_{suffix:D2}";
            }
        }

        private static bool HasSiblingWithName(GameObject root, Transform parent)
        {
            if (parent != null)
            {
                foreach (Transform child in parent)
                {
                    if (child.gameObject != root && child.name == root.name) return true;
                }

                return false;
            }

            foreach (GameObject sibling in root.scene.GetRootGameObjects())
            {
                if (sibling != root && sibling.name == root.name) return true;
            }

            return false;
        }
    }
}

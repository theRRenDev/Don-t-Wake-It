using UnityEditor;
using UnityEngine;

namespace RRen.BlockoutCube.Editor
{
    // Applies serialized bounds and pivot edits with Undo and prefab overrides.
    internal static class BlockoutCubeEditing
    {
        internal const string ResizeAction = "Resize Blockout Cube";
        internal const string PivotAction = "Move Blockout Cube Pivot";
        private const float MinimumSize = 0.01f;

        internal static bool IsEditable(BlockoutCube cube)
        {
            if (cube == null || cube.Bounds == null || EditorUtility.IsPersistent(cube) ||
                EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return false;
            }

            if (!cube.HasRootMesh && (cube.Visual == null || cube.Visual.parent != cube.transform)) return false;

            float determinant = cube.transform.localToWorldMatrix.determinant;
            return float.IsFinite(determinant) && Mathf.Abs(determinant) > Mathf.Epsilon;
        }

        internal static void ResizeFace(BlockoutCube cube, int axis, int direction, float coordinate)
        {
            if (!IsEditable(cube) || !float.IsFinite(coordinate)) return;

            Vector3 center = cube.Bounds.center;
            Vector3 size = cube.Bounds.size;
            float opposite = center[axis] - direction * size[axis] * 0.5f;
            float length = Mathf.Max(MinimumSize, direction * (coordinate - opposite));
            if (size[axis] == length) return;

            size[axis] = length;
            center[axis] = opposite + direction * length * 0.5f;

            Undo.RecordObject(cube.Bounds, ResizeAction);
            cube.Bounds.size = size;
            cube.Bounds.center = center;
            PrefabUtility.RecordPrefabInstancePropertyModifications(cube.Bounds);

            if (cube.HasRootMesh)
            {
                cube.RefreshMesh();
                return;
            }

            Undo.RecordObject(cube.Visual, ResizeAction);
            cube.Visual.localScale = size;
            cube.Visual.localPosition = center;
            PrefabUtility.RecordPrefabInstancePropertyModifications(cube.Visual);
        }

        internal static void MovePivot(BlockoutCube cube, Vector3 localDelta)
        {
            if (!IsEditable(cube) || localDelta == Vector3.zero) return;
            if (!float.IsFinite(localDelta.x) || !float.IsFinite(localDelta.y) || !float.IsFinite(localDelta.z))
            {
                return;
            }

            Transform root = cube.transform;
            Vector3 worldPivot = root.TransformPoint(localDelta);
            Undo.RecordObjects(new Object[] { root, cube.Bounds }, PivotAction);
            root.position = worldPivot;
            cube.Bounds.center -= localDelta;

            foreach (Transform child in root)
            {
                Undo.RecordObject(child, PivotAction);
                child.localPosition -= localDelta;
                PrefabUtility.RecordPrefabInstancePropertyModifications(child);
            }

            PrefabUtility.RecordPrefabInstancePropertyModifications(root);
            PrefabUtility.RecordPrefabInstancePropertyModifications(cube.Bounds);
            if (cube.HasRootMesh) cube.RefreshMesh();
        }

        internal static void ConfigureRootMesh(BlockoutCube cube, BoxCollider bounds, MeshFilter filter, Mesh source,
            bool recordUndo)
        {
            using (SerializedObject serialized = new SerializedObject(cube))
            {
                serialized.FindProperty("bounds").objectReferenceValue = bounds;
                serialized.FindProperty("visual").objectReferenceValue = null;
                serialized.FindProperty("meshFilter").objectReferenceValue = filter;
                serialized.FindProperty("sourceMesh").objectReferenceValue = source;
                if (recordUndo) serialized.ApplyModifiedProperties();
                else serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            cube.RefreshMesh();
        }
    }
}

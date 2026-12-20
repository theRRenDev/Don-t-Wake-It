using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace RRen.BlockoutCube.Editor
{
    // Provides Scene tool shortcuts and precise pivot placement controls.
    [CustomEditor(typeof(BlockoutCube))]
    internal sealed class BlockoutCubeInspector : UnityEditor.Editor
    {
        private string _conversionBlocker;

        public override void OnInspectorGUI()
        {
            BlockoutCube cube = (BlockoutCube)target;
            if (!BlockoutCubeEditing.IsEditable(cube))
            {
                EditorGUILayout.HelpBox("Edit a configured Blockout Cube in a scene or in Prefab Mode.", MessageType.Info);
                return;
            }

            if (cube.Visual != null)
            {
                if (GUILayout.Button("Convert to Single Object"))
                {
                    if (BlockoutCubeConversion.TryConvert(cube, out _conversionBlocker)) return;
                }

                if (_conversionBlocker != null) EditorGUILayout.HelpBox(_conversionBlocker, MessageType.Warning);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Resize Faces")) ToolManager.SetActiveTool<ResizeBlockoutCubeTool>();
                if (GUILayout.Button("Edit Pivot")) ToolManager.SetActiveTool<EditBlockoutCubePivotTool>();
            }

            Vector3 offset = -cube.Bounds.center;
            EditorGUI.BeginChangeCheck();
            Vector3 next = EditorGUILayout.Vector3Field(
                new GUIContent("Pivot Offset", "Pivot position relative to the cube center in local units."), offset);
            if (EditorGUI.EndChangeCheck()) BlockoutCubeEditing.MovePivot(cube, next - offset);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Center"))
                {
                    BlockoutCubeEditing.MovePivot(cube, cube.Bounds.center);
                }

                if (GUILayout.Button("Base Center"))
                {
                    Vector3 baseCenter = cube.Bounds.center - Vector3.up * (cube.Bounds.size.y * 0.5f);
                    BlockoutCubeEditing.MovePivot(cube, baseCenter);
                }
            }
        }
    }
}

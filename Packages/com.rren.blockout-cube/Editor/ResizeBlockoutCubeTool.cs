using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace RRen.BlockoutCube.Editor
{
    // Draws independent resize handles on the six local faces of a cube.
    [EditorTool("Resize Blockout Cube", typeof(BlockoutCube))]
    internal sealed class ResizeBlockoutCubeTool : BlockoutCubeSceneTool
    {
        protected override void DrawHandles(BlockoutCube cube)
        {
            using (new Handles.DrawingScope(Handles.selectedColor, cube.transform.localToWorldMatrix))
            {
                Handles.DrawWireCube(cube.Bounds.center, cube.Bounds.size);
            }

            DrawFace(cube, 0, -1, Handles.xAxisColor);
            DrawFace(cube, 0, 1, Handles.xAxisColor);
            DrawFace(cube, 1, -1, Handles.yAxisColor);
            DrawFace(cube, 1, 1, Handles.yAxisColor);
            DrawFace(cube, 2, -1, Handles.zAxisColor);
            DrawFace(cube, 2, 1, Handles.zAxisColor);
        }

        private void DrawFace(BlockoutCube cube, int axis, int direction, Color color)
        {
            Transform root = cube.transform;
            Vector3 localFace = cube.Bounds.center;
            localFace[axis] += direction * cube.Bounds.size[axis] * 0.5f;

            Vector3 localAxis = Vector3.zero;
            localAxis[axis] = direction;
            Vector3 worldAxis = root.TransformVector(localAxis);
            float axisLength = worldAxis.magnitude;
            if (axisLength < Mathf.Epsilon) return;

            Vector3 worldDirection = worldAxis / axisLength;
            Vector3 face = root.TransformPoint(localFace);
            float handleSize = HandleUtility.GetHandleSize(face) * 0.075f;
            Vector3 dragged;
            using (new Handles.DrawingScope(color, Matrix4x4.identity))
            {
                dragged = Handles.Slider(face, worldDirection, handleSize, Handles.CubeHandleCap,
                    EditorSnapSettings.move[axis]);
            }

            if (dragged == face) return;
            float worldDelta = Vector3.Dot(dragged - face, worldDirection);
            float coordinate = localFace[axis] + direction * worldDelta / axisLength;

            BeginDrag(BlockoutCubeEditing.ResizeAction);
            BlockoutCubeEditing.ResizeFace(cube, axis, direction, coordinate);
        }
    }
}

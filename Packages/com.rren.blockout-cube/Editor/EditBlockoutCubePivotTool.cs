using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace RRen.BlockoutCube.Editor
{
    // Uses Unity's position handle to place the cube's transform origin.
    [EditorTool("Edit Blockout Cube Pivot", typeof(BlockoutCube))]
    internal sealed class EditBlockoutCubePivotTool : BlockoutCubeSceneTool
    {
        public override bool gridSnapEnabled => true;

        protected override void DrawHandles(BlockoutCube cube)
        {
            Transform root = cube.transform;
            Quaternion orientation = Tools.pivotRotation == PivotRotation.Local ? root.rotation : Quaternion.identity;
            Vector3 moved = Handles.PositionHandle(root.position, orientation);
            if (moved == root.position) return;

            BeginDrag(BlockoutCubeEditing.PivotAction);
            BlockoutCubeEditing.MovePivot(cube, root.InverseTransformPoint(moved));
        }
    }
}

using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace RRen.BlockoutCube.Editor
{
    // Groups the changes from a Scene view drag into one Undo step.
    internal abstract class BlockoutCubeSceneTool : EditorTool
    {
        private int _undoGroup = -1;

        public sealed override void OnToolGUI(EditorWindow window)
        {
            if (!(window is SceneView)) return;
            BlockoutCube cube = target as BlockoutCube;
            if (Selection.gameObjects.Length != 1 || !BlockoutCubeEditing.IsEditable(cube))
            {
                FinishDrag();
                return;
            }

            EventType eventType = Event.current.rawType;
            DrawHandles(cube);
            if (eventType == EventType.MouseUp || GUIUtility.hotControl == 0) FinishDrag();
        }

        public sealed override void OnWillBeDeactivated()
        {
            FinishDrag();
        }

        protected abstract void DrawHandles(BlockoutCube cube);

        protected void BeginDrag(string action)
        {
            if (_undoGroup >= 0) return;

            Undo.IncrementCurrentGroup();
            _undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(action);
        }

        private void FinishDrag()
        {
            if (_undoGroup < 0) return;

            Undo.CollapseUndoOperations(_undoGroup);
            _undoGroup = -1;
        }
    }
}

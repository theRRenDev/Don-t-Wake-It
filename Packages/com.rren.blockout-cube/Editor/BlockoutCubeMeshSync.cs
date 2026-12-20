using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RRen.BlockoutCube.Editor
{
    // Refreshes transient meshes when serialized collider or prefab data changes in the editor.
    [InitializeOnLoad]
    internal static class BlockoutCubeMeshSync
    {
        static BlockoutCubeMeshSync()
        {
            Undo.undoRedoPerformed += RefreshAfterUndo;
            ObjectChangeEvents.changesPublished += HandleChangesPublished;
        }

        private static void RefreshAfterUndo()
        {
#if UNITY_6000_7_OR_NEWER
            BlockoutCube[] cubes = Object.FindObjectsByType<BlockoutCube>(FindObjectsInactive.Include);
#else
            BlockoutCube[] cubes = Object.FindObjectsByType<BlockoutCube>(FindObjectsInactive.Include,
                FindObjectsSortMode.None);
#endif
            foreach (BlockoutCube cube in cubes)
            {
                cube.RefreshMesh();
            }

            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null) RefreshHierarchy(stage.prefabContentsRoot);
        }

        private static void HandleChangesPublished(ref ObjectChangeEventStream stream)
        {
            for (int index = 0; index < stream.length; index++)
            {
                switch (stream.GetEventType(index))
                {
                    case ObjectChangeKind.ChangeGameObjectOrComponentProperties:
                        stream.GetChangeGameObjectOrComponentPropertiesEvent(index, out var change);
#if UNITY_6000_7_OR_NEWER
                        Object changedObject = EditorUtility.EntityIdToObject(change.entityId);
#else
                        Object changedObject = EditorUtility.InstanceIDToObject(change.instanceId);
#endif
                        RefreshChangedObject(changedObject);
                        break;
                    case ObjectChangeKind.UpdatePrefabInstances:
                        stream.GetUpdatePrefabInstancesEvent(index, out var update);
#if UNITY_6000_7_OR_NEWER
                        foreach (EntityId id in update.entityIds)
                        {
                            RefreshHierarchy(EditorUtility.EntityIdToObject(id) as GameObject);
                        }
#else
                        foreach (int id in update.instanceIds)
                        {
                            RefreshHierarchy(EditorUtility.InstanceIDToObject(id) as GameObject);
                        }
#endif
                        break;
                }
            }
        }

        private static void RefreshChangedObject(Object changedObject)
        {
            if (changedObject is BlockoutCube cube)
            {
                cube.RefreshMesh();
            }
            else if (changedObject is BoxCollider collider && collider.TryGetComponent(out BlockoutCube owner) &&
                     owner.Bounds == collider)
            {
                owner.RefreshMesh();
            }
        }

        private static void RefreshHierarchy(GameObject root)
        {
            if (root == null) return;

            foreach (BlockoutCube cube in root.GetComponentsInChildren<BlockoutCube>(true))
            {
                cube.RefreshMesh();
            }
        }
    }
}

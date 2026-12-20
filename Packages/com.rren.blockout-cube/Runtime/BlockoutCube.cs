using UnityEngine;

namespace RRen.BlockoutCube
{
    // Keeps the cube's transient mesh aligned with its serialized collider bounds.
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    [ExecuteAlways]
    [RequireComponent(typeof(BoxCollider))]
    [SelectionBase]
    public sealed class BlockoutCube : MonoBehaviour
    {
        [SerializeField, HideInInspector] private BoxCollider bounds;
        [SerializeField, HideInInspector] private Transform visual;
        [SerializeField, HideInInspector] private MeshFilter meshFilter;
        [SerializeField, HideInInspector] private Mesh sourceMesh;

        private Mesh _generatedMesh;
        private Mesh _generatedFrom;
        private Vector3[] _unitVertices;
        private Vector3[] _vertices;
        private Vector3 _lastSize;
        private Vector3 _lastCenter;

        public BoxCollider Bounds => bounds;
        public Transform Visual => visual;
        public bool HasRootMesh => meshFilter != null && sourceMesh != null && meshFilter.gameObject == gameObject;

        public void RefreshMesh()
        {
            if (!isActiveAndEnabled || bounds == null || !HasRootMesh)
            {
                ReleaseMesh();
                return;
            }

            Vector3 size = bounds.size;
            Vector3 center = bounds.center;
            if (_generatedMesh == null || _generatedFrom != sourceMesh)
            {
                ReleaseMesh();
                _generatedMesh = Instantiate(sourceMesh);
                _generatedMesh.name = "Blockout Cube (Generated)";
                _generatedMesh.hideFlags = HideFlags.HideAndDontSave;
                _generatedFrom = sourceMesh;
                _unitVertices = sourceMesh.vertices;
                _vertices = new Vector3[_unitVertices.Length];
            }
            else if (_lastSize.Equals(size) && _lastCenter.Equals(center))
            {
                if (meshFilter.sharedMesh != _generatedMesh) meshFilter.mesh = _generatedMesh;
                return;
            }

            for (int index = 0; index < _vertices.Length; index++)
            {
                _vertices[index] = Vector3.Scale(_unitVertices[index], size) + center;
            }

            _lastSize = size;
            _lastCenter = center;
            _generatedMesh.vertices = _vertices;
            _generatedMesh.bounds = new Bounds(center, size);
            if (meshFilter.sharedMesh != _generatedMesh) meshFilter.mesh = _generatedMesh;
        }

        private void OnEnable()
        {
            RefreshMesh();
        }

        private void OnDisable()
        {
            ReleaseMesh();
        }

        private void ReleaseMesh()
        {
            if (_generatedMesh == null) return;

            if (meshFilter != null && meshFilter.sharedMesh == _generatedMesh) meshFilter.mesh = null;
            if (Application.IsPlaying(gameObject)) Destroy(_generatedMesh);
            else DestroyImmediate(_generatedMesh);

            _generatedMesh = null;
            _generatedFrom = null;
            _unitVertices = null;
            _vertices = null;
        }
    }
}

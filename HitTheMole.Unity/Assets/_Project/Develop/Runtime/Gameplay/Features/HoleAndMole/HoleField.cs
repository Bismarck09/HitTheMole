using UnityEngine;

namespace _Project.Develop.Runtime
{
    public class HoleField : MonoBehaviour
    {
        private const float HOLE_SPACING = 1f / 3f;
        private const float HOLE_HEIGHT = 0.49f;

        [SerializeField] private Transform _holePrefab;

        internal Transform HolePrefab => _holePrefab;

        internal Vector3 GetHolePosition(int row, int column, int rows, int columns)
        {
            float x = (column - (columns - 1) * 0.5f) * HOLE_SPACING;
            float z = ((rows - 1) * 0.5f - row) * HOLE_SPACING;

            return new Vector3(x, HOLE_HEIGHT, z);
        }
    }
}

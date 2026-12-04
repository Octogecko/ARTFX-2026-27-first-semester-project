using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ThieftTriggerRangeVisuals : MonoBehaviour
{
    [SerializeField] private float viewRadius = 5f;
    [SerializeField, Range(0, 360)] private float viewAngle = 90f;
    [SerializeField] private int segments = 30;

    private Mesh mesh;

    private void Start()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        GenerateMesh();
    }

    private void GenerateMesh()
    {
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero;

        for (int i = 0; i <= segments; i++)
        {
            float angle = -viewAngle / 2f +
                          viewAngle * i / segments;

            float rad = angle * Mathf.Deg2Rad;

            vertices[i + 1] = new Vector3(
                Mathf.Cos(rad) * viewRadius,
                Mathf.Sin(rad) * viewRadius,
                0
            );

            if (i < segments)
            {
                int index = i * 3;

                triangles[index] = 0;
                triangles[index + 1] = i + 1;
                triangles[index + 2] = i + 2;
            }
        }

        // Generate visual mesh
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        // Generate 2D collider
        PolygonCollider2D polygon = GetComponent<PolygonCollider2D>();

        Vector2[] colliderPoints = new Vector2[segments + 2];

        colliderPoints[0] = Vector2.zero;

        for (int i = 0; i <= segments; i++)
        {
            colliderPoints[i + 1] = vertices[i + 1];
        }

        polygon.points = colliderPoints;
        polygon.isTrigger = true;
    }
}
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(PolygonCollider2D))]
public class ThieftTriggerRangeVisuals : MonoBehaviour
{
    [SerializeField] private float viewRadius = 5f;
    [SerializeField, Range(0, 360)] private float viewAngle = 90f;
    [SerializeField] private int segments = 30;

    private Mesh mesh;
    private PolygonCollider2D polygon;
    private ThieveBehavior thief;

    private void Awake()
    {
        thief = GetComponentInParent<ThieveBehavior>();

        polygon = GetComponent<PolygonCollider2D>();
        polygon.isTrigger = true;

        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        GenerateMesh();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (thief != null)
            thief.StartChasing(other.transform);
    }

    private void GenerateMesh()
    {
        segments = Mathf.Max(3, segments);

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

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        Vector2[] colliderPoints = new Vector2[segments + 2];

        for (int i = 0; i < vertices.Length; i++)
            colliderPoints[i] = vertices[i];

        polygon.points = colliderPoints;
    }

    private void OnDestroy()
    {
        if (mesh != null)
            Destroy(mesh);
    }
}
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FieldOfView2D : MonoBehaviour
{
    [Header("Vision")]
    public LayerMask wallMask;    
    public float viewRadius = 6f; 
    [Range(90, 1080)] public int rayCount = 360;
    public float wallPeek = 0.5f;  

    [Header("Rendu")]
    public float darknessDistance = 60f;
    public string sortingLayerName = "Default";
    public int sortingOrder = 100;
    public Color darknessColor = Color.black;

    private Mesh mesh;
    private Vector3[] vertices;
    private int[] triangles;

    void Awake()
    {
        mesh = new Mesh { name = "FOV Darkness" };
        GetComponent<MeshFilter>().mesh = mesh;

        var mr = GetComponent<MeshRenderer>();
        mr.material = new Material(Shader.Find("Sprites/Default")) { color = darknessColor };
        mr.sortingLayerName = sortingLayerName;
        mr.sortingOrder = sortingOrder;

        vertices = new Vector3[rayCount * 2];
        triangles = new int[rayCount * 6];


        for (int i = 0; i < rayCount; i++)
        {
            int next = (i + 1) % rayCount;
            int a = i * 2;    
            int b = i * 2 + 1; 
            int c = next * 2;
            int d = next * 2 + 1;

            int t = i * 6;
            triangles[t] = a; triangles[t + 1] = b; triangles[t + 2] = c;
            triangles[t + 3] = c; triangles[t + 4] = b; triangles[t + 5] = d;
        }
    }

    void LateUpdate()
    {
        transform.rotation = Quaternion.identity;
        Vector2 origin = transform.position;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = i * Mathf.PI * 2f / rayCount;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            RaycastHit2D hit = Physics2D.Raycast(origin, dir, viewRadius, wallMask);
            float dist = hit.collider != null ? hit.distance + wallPeek : viewRadius;

            vertices[i * 2] = dir * dist;
            vertices[i * 2 + 1] = dir * darknessDistance;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
    }
}
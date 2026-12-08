
using System.Collections.Generic;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private Vector2 gridWorldSize = new Vector2(30, 30);
    [SerializeField] private float nodeSize = 0.5f;

    [Header("Obstacle Settings")]
    [SerializeField] private LayerMask walls;

    [Header("Agent Dimensions")]
    [SerializeField] private Vector2 agentSize = new Vector2(1.1f, 1.95f);
    [SerializeField] private float targetSnapDistance = 1.5f;
    private CapsuleDirection2D agentDirection =
        CapsuleDirection2D.Vertical;

    private class Node
    {
        public Vector2 position;
        public bool walkable;
        public int x;
        public int y;

        public int gCost;
        public int hCost;
        public Node parent;

        public int fCost => gCost + hCost;

        public Node(Vector2 position, bool walkable, int x, int y)
        {
            this.position = position;
            this.walkable = walkable;
            this.x = x;
            this.y = y;
        }
    }

    private Node[,] grid;
    private int gridX;
    private int gridY;
    private Vector2 bottomLeft;

    private void Awake()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        gridX = Mathf.CeilToInt(gridWorldSize.x / nodeSize);
        gridY = Mathf.CeilToInt(gridWorldSize.y / nodeSize);

        grid = new Node[gridX, gridY];

        bottomLeft = (Vector2)transform.position
            - gridWorldSize / 2f;

        for (int x = 0; x < gridX; x++)
        {
            for (int y = 0; y < gridY; y++)
            {
                Vector2 position = bottomLeft +
                    new Vector2(
                        (x + 0.5f) * nodeSize,
                        (y + 0.5f) * nodeSize
                    );

                bool walkable = !Physics2D.OverlapCapsule(
                    position,
                    agentSize,
                    agentDirection,
                    0f,
                    walls
                );

                grid[x, y] = new Node(
                    position,
                    walkable,
                    x,
                    y
                );
            }
        }
    }

    public List<Vector2> FindPath(Vector2 start, Vector2 target)
    {
        Node startNode = GetNode(start);

        if (startNode == null)
            return null;

        if (!startNode.walkable)
        {
            startNode = GetNearestWalkableNode(start);
        }

        if (startNode == null)
            return null;
        Node targetNode = GetNode(target);

        if (startNode == null || targetNode == null)
            return null;

        if (!startNode.walkable || !targetNode.walkable)
            return null;

        foreach (Node node in grid)
        {
            node.gCost = int.MaxValue;
            node.hCost = 0;
            node.parent = null;
        }

        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, targetNode);

        List<Node> openSet = new List<Node> { startNode };
        HashSet<Node> closedSet = new HashSet<Node>();

        while (openSet.Count > 0)
        {
            Node current = openSet[0];

            foreach (Node node in openSet)
            {
                if (node.fCost < current.fCost ||
                    (node.fCost == current.fCost &&
                     node.hCost < current.hCost))
                {
                    current = node;
                }
            }

            openSet.Remove(current);
            closedSet.Add(current);

            if (current == targetNode)
                return RetracePath(startNode, targetNode);

            foreach (Node neighbour in GetNeighbours(current))
            {
                if (!neighbour.walkable ||
                    closedSet.Contains(neighbour))
                    continue;

                int newCost = current.gCost +
                    GetDistance(current, neighbour);

                if (newCost < neighbour.gCost)
                {
                    neighbour.gCost = newCost;
                    neighbour.hCost =
                        GetDistance(neighbour, targetNode);

                    neighbour.parent = current;

                    if (!openSet.Contains(neighbour))
                        openSet.Add(neighbour);
                }
            }
        }

        return null;
    }

    private Node GetNode(Vector2 position)
    {
        int x = Mathf.FloorToInt(
            (position.x - bottomLeft.x) / nodeSize
        );

        int y = Mathf.FloorToInt(
            (position.y - bottomLeft.y) / nodeSize
        );

        if (x < 0 || x >= gridX ||
            y < 0 || y >= gridY)
            return null;

        return grid[x, y];
    }

    private List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                    continue;

                int checkX = node.x + x;
                int checkY = node.y + y;

                if (checkX < 0 || checkX >= gridX ||
                    checkY < 0 || checkY >= gridY)
                    continue;

                // Prevent diagonal corner cutting.
                if (x != 0 && y != 0)
                {
                    if (!grid[node.x + x, node.y].walkable ||
                        !grid[node.x, node.y + y].walkable)
                        continue;
                }

                neighbours.Add(grid[checkX, checkY]);
            }
        }

        return neighbours;
    }

    private int GetDistance(Node a, Node b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);

        int diagonal = Mathf.Min(dx, dy);
        int straight = Mathf.Abs(dx - dy);

        return diagonal * 14 + straight * 10;
    }

    private List<Vector2> RetracePath(Node start, Node end)
    {
        List<Vector2> path = new List<Vector2>();

        Node current = end;

        while (current != start)
        {
            if (current.parent == null)
                return null;

            path.Add(current.position);
            current = current.parent;
        }

        path.Reverse();

        return path;
    }

    public void RefreshGrid()
    {
        CreateGrid();
    }
    private Node GetNearestWalkableNode(Vector2 position)
    {
        Node closestNode = null;

        float closestDistance =
            targetSnapDistance * targetSnapDistance;

        foreach (Node node in grid)
        {
            if (!node.walkable)
                continue;

            float distance =
                (node.position - position).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNode = node;
            }
        }

        return closestNode;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, gridWorldSize);
    }
}
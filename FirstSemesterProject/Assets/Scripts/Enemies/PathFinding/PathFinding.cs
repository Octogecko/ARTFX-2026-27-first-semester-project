using UnityEngine;
using System.Collections.Generic;

public class Pathfinding : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private Vector2 gridWorldSize = new Vector2(30, 30);
    [SerializeField] private float nodeSize = 0.5f;

    [Header("Obstacle Settings")]
    [SerializeField] private LayerMask obstacleLayers;
    [Header("Agent Dimensions")]
    [SerializeField] private Vector2 agentSize = new Vector2(1.1f, 1.95f);
    [SerializeField]
    private CapsuleDirection2D agentDirection =
        CapsuleDirection2D.Vertical;
    [SerializeField] private float targetSnapDistance = 1.5f;

    private Node[,] grid;

    private int gridSizeX;
    private int gridSizeY;

    private class Node
    {
        public Vector2 worldPosition;
        public bool walkable;

        public int gridX;
        public int gridY;

        public int gCost;
        public int hCost;

        public Node parent;

        public int fCost => gCost + hCost;

        public Node(Vector2 position, bool isWalkable, int x, int y)
        {
            worldPosition = position;
            walkable = isWalkable;
            gridX = x;
            gridY = y;
        }
    }

    private void Awake()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        if (nodeSize <= 0)
            return;

        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeSize);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeSize);

        grid = new Node[gridSizeX, gridSizeY];

        Vector2 bottomLeft =
            (Vector2)transform.position -
            Vector2.right * gridWorldSize.x / 2f -
            Vector2.up * gridWorldSize.y / 2f;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector2 worldPoint = bottomLeft +
                    Vector2.right * (x * nodeSize + nodeSize / 2f) +
                    Vector2.up * (y * nodeSize + nodeSize / 2f);

                bool walkable = !Physics2D.OverlapCapsule(
                worldPoint,
                agentSize,
                agentDirection,
                0f,
                obstacleLayers
                );

                grid[x, y] = new Node(
                    worldPoint,
                    walkable,
                    x,
                    y
                );
            }
        }
    }

    public List<Vector2> FindPath(Vector2 start, Vector2 target)
    {
        return CalculatePath(start, target, false, Vector2.zero, 0f);
    }

    public List<Vector2> FindPatrolPath(
        Vector2 start,
        Vector2 target,
        Vector2 patrolCenter,
        float patrolRadius)
    {
        return CalculatePath(
            start,
            target,
            true,
            patrolCenter,
            patrolRadius
        );
    }

    private List<Vector2> CalculatePath(
        Vector2 start,
        Vector2 target,
        bool restrictArea,
        Vector2 areaCenter,
        float areaRadius)
    {
        Node startNode = GetNode(start);

        if (startNode == null || !startNode.walkable)
            return null;

        Node targetNode = GetNode(target);

        if (targetNode == null || !targetNode.walkable ||
            (restrictArea && !IsInsideArea(targetNode, areaCenter, areaRadius)))
        {
            targetNode = GetNearestWalkableNode(
                target,
                restrictArea,
                areaCenter,
                areaRadius
            );
        }

        if (targetNode == null)
            return null;

        if (restrictArea && !IsInsideArea(startNode, areaCenter, areaRadius))
            return null;

        foreach (Node node in grid)
        {
            node.gCost = int.MaxValue;
            node.hCost = 0;
            node.parent = null;
        }

        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, targetNode);

        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];

            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < currentNode.fCost ||
                    (openSet[i].fCost == currentNode.fCost &&
                     openSet[i].hCost < currentNode.hCost))
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
                return RetracePath(startNode, targetNode);

            foreach (Node neighbour in GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour))
                    continue;

                if (restrictArea &&
                    !IsInsideArea(neighbour, areaCenter, areaRadius))
                    continue;

                int newCost = currentNode.gCost +
                    GetDistance(currentNode, neighbour);

                if (newCost < neighbour.gCost)
                {
                    neighbour.gCost = newCost;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.parent = currentNode;

                    if (!openSet.Contains(neighbour))
                        openSet.Add(neighbour);
                }
            }
        }

        return null;
    }

    private bool IsInsideArea(
        Node node,
        Vector2 center,
        float radius)
    {
        float safeRadius = Mathf.Max(
            0f,
            radius - nodeSize * 0.7071f
        );

        return (node.worldPosition - center).sqrMagnitude
               <= safeRadius * safeRadius;
    }

    private Node GetNearestWalkableNode(
        Vector2 position,
        bool restrictArea,
        Vector2 areaCenter,
        float areaRadius)
    {
        Node closestNode = null;

        float closestDistance = float.MaxValue;

        foreach (Node node in grid)
        {
            if (!node.walkable)
                continue;

            if (restrictArea &&
                !IsInsideArea(node, areaCenter, areaRadius))
                continue;

            float distance =
                (node.worldPosition - position).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNode = node;
            }
        }

        return closestNode;
    }

    private Node GetNearestWalkableNode(Vector2 position)
    {
        Node closestNode = null;

        float closestDistance = targetSnapDistance * targetSnapDistance;

        foreach (Node node in grid)
        {
            if (!node.walkable)
                continue;

            float distance =
                (node.worldPosition - position).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNode = node;
            }
        }

        return closestNode;
    }

    private List<Vector2> RetracePath(Node startNode, Node endNode)
    {
        if (startNode == endNode)
        {
            return new List<Vector2> { endNode.worldPosition };
        }

        List<Vector2> path = new List<Vector2>();

        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            if (currentNode.parent == null)
                return null;

            path.Add(currentNode.worldPosition);
            currentNode = currentNode.parent;
        }

        path.Reverse();

        return path;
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

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX < 0 || checkX >= gridSizeX ||
                    checkY < 0 || checkY >= gridSizeY)
                    continue;

                // Prevent diagonal corner cutting.
                if (x != 0 && y != 0)
                {
                    if (!grid[node.gridX + x, node.gridY].walkable ||
                        !grid[node.gridX, node.gridY + y].walkable)
                        continue;
                }

                neighbours.Add(grid[checkX, checkY]);
            }
        }

        return neighbours;
    }

    private Node GetNode(Vector2 worldPosition)
    {
        Vector2 bottomLeft =
            (Vector2)transform.position -
            Vector2.right * gridWorldSize.x / 2f -
            Vector2.up * gridWorldSize.y / 2f;

        int x = Mathf.FloorToInt(
            (worldPosition.x - bottomLeft.x) / nodeSize);

        int y = Mathf.FloorToInt(
            (worldPosition.y - bottomLeft.y) / nodeSize);

        if (x < 0 || x >= gridSizeX ||
            y < 0 || y >= gridSizeY)
            return null;

        return grid[x, y];
    }

    private int GetDistance(Node a, Node b)
    {
        int dstX = Mathf.Abs(a.gridX - b.gridX);
        int dstY = Mathf.Abs(a.gridY - b.gridY);

        int diagonal = Mathf.Min(dstX, dstY);
        int straight = Mathf.Abs(dstX - dstY);

        return diagonal * 14 + straight * 10;
    }

    public void RefreshGrid()
    {
        CreateGrid();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, gridWorldSize);
    }
}
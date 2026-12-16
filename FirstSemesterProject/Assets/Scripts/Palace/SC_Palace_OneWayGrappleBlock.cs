using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SC_Palace_OneWayGrappleBlock : MonoBehaviour, IGrab
{
    enum Direction { Top, Bottom, Right, Left };

    private bool dragging;
    [SerializeField] private float Distance;
    [SerializeField] private Direction direction;
    private Vector3 BasePos;
    private Vector3 MouvementDirection;
    [SerializeField] private float ComeBackSpeed;

    private void Start()
    {
        BasePos = transform.parent.position;

        switch (direction)
        {
            case Direction.Top:
                MouvementDirection = new Vector3(0, Distance, 0);
                break;
            case Direction.Bottom:
                MouvementDirection = new Vector3(0, -Distance, 0);
                break;
            case Direction.Right:
                MouvementDirection = new Vector3(Distance, 0, 0);
                break;
            case Direction.Left:
                MouvementDirection = new Vector3(-Distance, 0, 0);
                break;
        }
    }
    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        grapplingHook.DestroyGrapple();
        StopAllCoroutines();
        StartCoroutine(Move(grapplingHook));
    }
    IEnumerator Move(GrapplingHook grapplingHook)
    {
        while (Vector3.Distance(BasePos, transform.position) < Distance)
        {
            Debug.Log(Vector3.Distance(BasePos, transform.position));
            transform.parent.position += MouvementDirection.normalized  * Time.fixedDeltaTime;
            yield return new WaitForEndOfFrame();
        }
        while (transform.parent.position != BasePos)
        {   
            transform.parent.position = Vector3.MoveTowards(transform.parent.position, BasePos, ComeBackSpeed * Time.deltaTime);
            yield return new WaitForEndOfFrame();
        }
    }

}

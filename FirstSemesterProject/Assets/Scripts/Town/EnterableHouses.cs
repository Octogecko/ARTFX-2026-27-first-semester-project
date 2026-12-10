using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Experimental.GraphView;
using Unity.Cinemachine;

public class EnterableHouses : MonoBehaviour
{

     [SerializeField] PolygonCollider2D mapBoundary;

     [SerializeField] Direction direction;

     [SerializeField] Transform TransformTargetposition;




     CinemachineConfiner confiner;



     enum Direction { Up, Down, Left, Right}




      private void Start()
    {

        confiner = FindObjectOfType<CinemachineConfiner>();

    }



    private void OnTriggerEnter2D (Collider2D collision )
    {
        
        if ( collision.gameObject.CompareTag (" Player "))
        {
            
            confiner.m_BoundingShape2D = mapBoundary;

            UpdatePlayerPosition ( collision.gameObject );

            MapController_Manual.Instance?.HighlightArea ( mapBoundary.name );

            MapController_Dynamic.Instance?.UpdateCurrentArea ( mapBoundary.name );
        }

    }




    void UpdatePlayerPosition(GameObject player)
    {
        if ( direction == Direction.Teleport )
        {
            player.transform.position = teleportTargetPosition.position;

            return;
        }


        Vector3 additivePos = player.transform.position;


        switch ( direction )
        {
            case Direction.Up:

            additivePos.y += 2;

            break;

            case Direction.Down:

            additivePos.y += -2;

            break;

            case Direction.Left:

            additivePos.x += 2;

            break;

            case Direction.Right:

            additivePos.x += -2;

            break;

        }


        player.transform.position = additivePos;









    }













}








  }
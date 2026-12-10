using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Experimental.GraphView;
using Unity.Cinemachine;

public class EnterableHouses : MonoBehaviour
{

     [SerializeField] PolygonCollider2D mapBoundary;


     [SerializeField] Direction direction;

     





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
            
            
        }

        


            



        
        
            
        



    }








    void Update()
    {
        



    }







}

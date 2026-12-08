using UnityEngine;




public class Teapot : MonoBehaviour
{

    [SerializeField] private bool rotated;

    [SerializeField] private bool CheckedDirection;

   [SerializeField] private bool CorrectDirection;

   [SerializeField] private GameObject Player;



 
    void Start()
    {
        
        Player = GameObject.FindGameObjectWithTag ("Player");

    }








        void Update()
    {
        
    }

























}










using UnityEngine;
public class ThievesBehavior : MonoBehaviour
{
    [Header("Thieft Info")]
    [SerializeField] private Transform thieftTransform;
    [SerializeField] private GameObject thieft;
    [SerializeField] private Animator thieftAnimator;

    [Header("Thieft Stats")]
    [SerializeField] private float thieftPosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thieftTransform.position = new Vector2 (thieftPosition * Time.deltaTime, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

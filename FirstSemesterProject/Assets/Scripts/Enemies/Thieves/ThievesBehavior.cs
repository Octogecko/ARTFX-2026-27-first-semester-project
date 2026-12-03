using UnityEngine;
public class ThievesBehavior : MonoBehaviour
{
    [Header("Thieft Info")]
    [SerializeField] private Transform thieftTransform;
    [SerializeField] private GameObject thieft;
    [SerializeField] private float thieftSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thieftTransform.position = new Vector2 (thieftSpeed * Time.deltaTime, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

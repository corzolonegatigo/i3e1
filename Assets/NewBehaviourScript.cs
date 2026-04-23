using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{

    public Vector3 rotation = new Vector3(0, 40, 0);

    private GameObject cube;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print("start");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(rotation * Time.deltaTime);
        
    }
}

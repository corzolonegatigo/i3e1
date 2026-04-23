using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{

    public float xRotate, yRotate, zRotate;
    private Vector3 scale = new Vector3(1.5f, 1.5f, 1.5f);

    public Vector3 scaleChange = new Vector3(0.05f, 0.05f, 0.05f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print("start");
        xRotate = 65;
        yRotate = 25;
        zRotate = 35;


        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(xRotate * Time.deltaTime, yRotate * Time.deltaTime, zRotate * Time.deltaTime);
        transform.localScale += scaleChange;

        
    }
}

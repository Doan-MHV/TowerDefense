using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Hello World");
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            Debug.Log("Backspace key was pressed.");
        }
    }
}

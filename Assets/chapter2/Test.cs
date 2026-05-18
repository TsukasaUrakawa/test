using UnityEngine;

public class Test : MonoBehaviour
{
    int id = 0;
    void Start()
    {
        int x = Add(3, 4);
        Debug.Log(x);

    }

    int Add(int a, int b)
    { 
        int c = a + b;
        return c;
    }
    void Update()
    {
        
    }
}

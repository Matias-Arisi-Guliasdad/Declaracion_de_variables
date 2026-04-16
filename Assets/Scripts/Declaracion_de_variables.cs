using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Declaracion_de_variables : MonoBehaviour
{
      public int hola = 1 ;
    public string papu = "la vida es buena" ;
    public float papaleo = 5.1f;
    public bool papoy = false;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(hola);
        Debug.Log(papu);
        Debug.Log(papaleo);
        Debug.Log(papoy);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

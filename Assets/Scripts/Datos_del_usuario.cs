using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Datos_del_usuario : MonoBehaviour
{
    public int Nombre = Matias;
    public float Estatura = 1.78;
    public bool es_donante = false;
    public string edad = 16;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Mi nombre es "+ Nombre + ", tengo"  + edad + ", mido " + estatura + " metros y es " + es_donante + " que soy donante de órganos.”
);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

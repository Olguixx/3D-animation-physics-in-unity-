/******************************************************************************
 * GRADO EN DISEÑO Y DESARROLLO DE VIDEOJUEGOS - ANIMACIÓN 3D
 * Bloque 2 - Práctica Guiada 1 - Ejercicio 2
 * 
 * Clase Spring.cs: Define las propiedades del muelle elástico
 *****************************************************************************/
using UnityEngine;

public class Spring : MonoBehaviour
{
    public float k = 100f; // Constante de rigidez del muelle (N/m)
    public float length0; // Longitud natural del muelle (ahí la fuerza se
                          // anula)
    public float length; // Longitud del muelle en un momento dado
    public Vector3 pos;  // Posición 3D del punto medio del muelle
    public Vector3 u;  // Vector unitario con la dirección del muelle y que
                         // apunta siempre hacia el nodo fijo
    public float defaultSize = 2f; // Longitud natural de los cilindros en
                                   // Unity (m)
    public Quaternion rotation; // Nos permitirá calcular la orientación del
                                // muelle

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // El valor de "pos" se calcula en el script PhysicsManager según el
        // método de integración. Aquí establecemos la transformada posición del
        // gameobject para que coincida con la posición calculada
        transform.position = pos;

        // Modificamos también transformada de escala local del gameobject
        // para que el cilindro que represente el muelle conecte siempre los dos
        // nodos. Las componentes x y z no se modifican
        transform.localScale = new Vector3(transform.localScale.x,
                                           length / defaultSize,
                                           transform.localScale.z);

        // Giramos el cilindro que representa el muelle según la rotación
        // calculada en PhysicsManager
        transform.rotation = rotation;
    }
}
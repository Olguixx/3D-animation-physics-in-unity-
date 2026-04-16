/******************************************************************************
 * GRADO EN DISEÑO Y DESARROLLO DE VIDEOJUEGOS - ANIMACIÓN 3D
 * Bloque 2 - Práctica Guiada 1 - Ejercicio 2
 * 
 * Clase Node.cs: Define las propiedades de los nodos (masas puntuales en los 
 * extremos del muelle)
 *****************************************************************************/
using UnityEngine;

public class Node : MonoBehaviour
{
    public float mass = 5f; // Masa del nodo (kg)
    public Vector3 pos; // Posición 3D del nodo
    public Vector3 vel; // Velocidad 3D del nodo

    // Use this for initialization
    public void Start()
    {
        // Establecemos en el instante inicial el valor de la posición "pos"
        // a partir de la transformada position del gameobject
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // El valor de "pos" se calcula en el script PhysicsManager según el
        // método de integración. Aquí establecemos la transformada posición del
        // gameobject para que coincida con la posición calculada
        transform.position = pos;
    }
}
/******************************************************************************
 * GRADO EN DISEÑO Y DESARROLLO DE VIDEOJUEGOS - ANIMACIÓN 3D
 * Bloque 2 - Práctica Guiada 1 - Ejercicio 2
 * 
 * Clase PhysicsManager.cs: Es la que calcula las fuerzas sobre el nodo libre
 * y halla su posición a lo largo del tiempo en función del método de 
 * integración elegido. Comunica estos cálculos a las clases Node y Spring
 * para que se dibujen en pantalla los objetos en su posición y orientación
 * correctas
 *****************************************************************************/
using UnityEngine;

public class PhysicsManager : MonoBehaviour
{
    public bool paused; // Booleano que indica si la animación está pausada o no 
    public Node nodeHigh; // Nodo superior (fijo)
    public Node nodeLow; // Nodo inferior (libre)
    public Spring spring; // Muelle
    public Vector3 g = new Vector3(0f, 9.8f, 0f); // Gravedad (m/s^2)

    // Lista enumerada con los tipos de integración posibles
    public enum Integration
    {
        ExplicitEuler = 0,   // Tiene problemas de divergencia
        SymplecticEuler = 1, // Método de integración recomendado
    }

    public Integration integrationMethod; // Este será el método de integración
                                          // con el que vamos a calcular la
                                          // animación
    public float h = 0.01f; // Paso de integración (es un tiempo)

    // Use this for initialization
    void Start()
    {
        paused = true; // Inicialmente la animación está pausada

        nodeHigh.Start(); // Arrancamos el método Start del nodo superior para
                          // leer su posición vertical de su GameObject
        nodeLow.Start(); // Ídem para el nodo inferior

        // Vector que apunta desde el nodo inferior al superior con un tamaño
        // igual a la longitud del muelle
        spring.u = nodeHigh.pos - nodeLow.pos;
        // Establecemos la longitud natural del muelle como la distancia entre
        // ambos nodos en el instante inicial
        spring.length0 = spring.u.magnitude;
        // Y en ese instante inicial la longitud del muelle también coincide con
        // la longitud natural
        spring.length = spring.length0;
        // Normalizamos el vector que almacena la orientación del muelle
        spring.u = Vector3.Normalize(spring.u);
        // Posición del punto medio del muelle: media aritmética de las
        // posiciones de los dos nodos
        spring.pos = (nodeHigh.pos + nodeLow.pos) / 2f;
        // Orientamos correctamente el muelle según el vector dir
        spring.rotation = Quaternion.FromToRotation(Vector3.up, spring.u);
    }

    // Update is called once per frame
    // Este método de actualización se invoca una vez cada frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.P)) // Detectamos si se ha pulsado la tecla P
        {
            // La tecla P hace de "toggle" para pausar o quitar la pausa de la
            // animación
            paused = !paused;
        }
    }

    // Este método de actualización se invoca de manera regular
    private void FixedUpdate()
    {
        if (paused)
            // Si está pausada la animación, no hacemos nada y regresamos
            return;

        // Según el método de integración escogido, se invoca una función u otra
        switch (integrationMethod)
        {
            case Integration.ExplicitEuler:
                integrateExplicitEuler();
                break;

            case Integration.SymplecticEuler:
                integrateSymplecticEuler();
                break;
            default:
                print("ERROR METODO INTEGRACION DESCONOCIDO");
                break;
        }

        // Tras el cálculo de la nueva posición del nodo inferior según el
        // método de integración escogido, hay que recalcular la longitud del
        // muelle y la posición de su punto medio
        spring.u = nodeHigh.pos - nodeLow.pos;
        spring.length = spring.u.magnitude; // Nueva longitud
        spring.u = Vector3.Normalize(spring.u);
        // Nueva posición del punto medio
        spring.pos = (nodeHigh.pos + nodeLow.pos) / 2f;
        // Orientamos correctamente el muelle
        spring.rotation = Quaternion.FromToRotation(Vector3.up, spring.u);
    }

    /// <summary>
    /// Método de integración de Euler Explícito
    /// </summary>
    void integrateExplicitEuler()
    {
        Vector3 force;
        // r_(n+1) = r_n + h * v_n
        nodeLow.pos += h * nodeLow.vel;
        // F = -m g + k (L - L_0)
        force = -nodeLow.mass * g + spring.k * (spring.length - spring.length0)
            * spring.u;
        // v_(n+1) = v_n + h F_n / m
        nodeLow.vel += h * force / nodeLow.mass;
    }

    /// <summary>
    ///  Método de integración de Euler Simpléctico
    /// </summary>
    void integrateSymplecticEuler()
    {
        Vector3 force;
        force = -nodeLow.mass * g + spring.k * (spring.length - spring.length0)
            * spring.u;
        // v_(n+1) = v_n + h F_n / m
        nodeLow.vel += h * force / nodeLow.mass;
        // r_(n+1) = r_n + h v_(n+1)
        nodeLow.pos += h * nodeLow.vel;
    }
}
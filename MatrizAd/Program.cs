using System;

class Program
{
    static string[] nodos = { "A", "B", "C", "D" };

    // Matriz de adyacencia (1 = conexión, 0 = sin conexión)
    static int[,] matriz = {
        {0, 1, 1, 0}, // A → B, C
        {1, 0, 0, 1}, // B → A, D
        {1, 0, 0, 1}, // C → A, D
        {0, 1, 1, 0}  // D → B, C
    };

    static bool HayConexion(string nodo1, string nodo2)
    {
        int i = Array.IndexOf(nodos, nodo1);
        int j = Array.IndexOf(nodos, nodo2);

        return matriz[i, j] == 1;
    }

    static void Main()
    {
        Console.WriteLine("¿A está conectado con B? " + HayConexion("A", "B"));
        Console.WriteLine("¿A está conectado con D? " + HayConexion("A", "D"));
    }
}

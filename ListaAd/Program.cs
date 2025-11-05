using System;
using System.Collections.Generic;

class Program
{
    // Grafo representado como lista de adyacencia
    static Dictionary<string, List<string>> grafo = new Dictionary<string, List<string>>()
    {
        {"A", new List<string> {"B", "C"}},
        {"B", new List<string> {"D", "E"}},
        {"C", new List<string> {"F"}},
        {"D", new List<string>()},
        {"E", new List<string> {"F"}},
        {"F", new List<string>()}
    };

    static void BFS(string inicio)
    {
        HashSet<string> visitados = new HashSet<string>();
        Queue<string> cola = new Queue<string>();

        cola.Enqueue(inicio);

        while (cola.Count > 0)
        {
            string nodo = cola.Dequeue();

            if (!visitados.Contains(nodo))
            {
                Console.Write(nodo + " ");
                visitados.Add(nodo);

                foreach (var vecino in grafo[nodo])
                {
                    if (!visitados.Contains(vecino))
                        cola.Enqueue(vecino);
                }
            }
        }
    }

    static void Main()
    {
        Console.WriteLine("Recorrido BFS desde A:");
        BFS("A");
    }
}

using System;
using System.Collections.Generic;

namespace ExamenGrafoNoDirigido
{
    class GrafoNoDirigido
    {
        private readonly Dictionary<string, List<string>> adyacencia = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        public void AgregarVertice(string vertice)
        {
            vertice = vertice.Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(vertice))
            {
                Console.WriteLine("El nombre del vertice no puede estar vacio.");
                return;
            }

            if (!adyacencia.ContainsKey(vertice))
            {
                adyacencia[vertice] = new List<string>();
                Console.WriteLine($"Vertice '{vertice}' agregado.");
            }
            else
            {
                Console.WriteLine($"El vertice '{vertice}' ya existe.");
            }
        }

        public void AgregarArista(string origen, string destino)
        {
            origen = origen.Trim().ToUpper();
            destino = destino.Trim().ToUpper();

            if (!adyacencia.ContainsKey(origen) || !adyacencia.ContainsKey(destino))
            {
                Console.WriteLine("Error: ambos vertices deben existir previamente en el grafo.");
                return;
            }

            if (origen == destino)
            {
                Console.WriteLine("No se admiten bucles simples en este ejemplo.");
                return;
            }

            if (!adyacencia[origen].Contains(destino))
                adyacencia[origen].Add(destino);

            if (!adyacencia[destino].Contains(origen))
                adyacencia[destino].Add(origen);

            Console.WriteLine($"Arista no dirigida ({origen}, {destino}) agregada.");
        }

        public void MostrarVecinos(string vertice)
        {
            vertice = vertice.Trim().ToUpper();
            if (!adyacencia.ContainsKey(vertice))
            {
                Console.WriteLine($"El vertice '{vertice}' no existe en el grafo.");
                return;
            }

            List<string> vecinos = adyacencia[vertice];
            if (vecinos.Count == 0)
                Console.WriteLine($"El vertice '{vertice}' no tiene vecinos.");
            else
                Console.WriteLine($"Vecinos de '{vertice}': {string.Join(", ", vecinos)}");
        }

        public void RecorridoDFS(string inicio)
        {
            inicio = inicio.Trim().ToUpper();
            if (!adyacencia.ContainsKey(inicio))
            {
                Console.WriteLine($"El vertice '{inicio}' no existe.");
                return;
            }

            HashSet<string> visitados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> orden = new List<string>();
            DFSRecursivo(inicio, visitados, orden);

            Console.WriteLine($"Recorrido DFS desde '{inicio}': {string.Join(" -> ", orden)}");
        }

        private void DFSRecursivo(string actual, HashSet<string> visitados, List<string> orden)
        {
            visitados.Add(actual);
            orden.Add(actual);

            foreach (string vecino in adyacencia[actual])
            {
                if (!visitados.Contains(vecino))
                {
                    DFSRecursivo(vecino, visitados, orden);
                }
            }
        }

        public void RecorridoBFS(string inicio)
        {
            inicio = inicio.Trim().ToUpper();
            if (!adyacencia.ContainsKey(inicio))
            {
                Console.WriteLine($"El vertice '{inicio}' no existe.");
                return;
            }

            HashSet<string> visitados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Queue<string> cola = new Queue<string>();
            List<string> orden = new List<string>();

            visitados.Add(inicio);
            cola.Enqueue(inicio);

            while (cola.Count > 0)
            {
                string actual = cola.Dequeue();
                orden.Add(actual);

                foreach (string vecino in adyacencia[actual])
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        cola.Enqueue(vecino);
                    }
                }
            }

            Console.WriteLine($"Recorrido BFS desde '{inicio}': {string.Join(" -> ", orden)}");
        }

        public void MostrarDiferenciaDFSyBFS()
        {
            Console.WriteLine("\n--- Diferencia entre DFS y BFS ---");
            Console.WriteLine("DFS (Depth-First Search / En profundidad): explora lo mas lejos posible por cada rama antes de retroceder (usa recursion o pila).");
            Console.WriteLine("BFS (Breadth-First Search / En anchura): explora primero todos los vecinos directos por niveles antes de pasar al siguiente nivel (usa cola).");
        }
    }

    class Program
    {
        static void Main()
        {
            GrafoNoDirigido grafo = new GrafoNoDirigido();
            int opcion;

            do
            {
                Console.WriteLine("\n=== GRAFO NO DIRIGIDO ===");
                Console.WriteLine("1. Agregar vertice");
                Console.WriteLine("2. Agregar arista");
                Console.WriteLine("3. Mostrar vecinos de un vertice");
                Console.WriteLine("4. Recorrido en profundidad (DFS)");
                Console.WriteLine("5. Recorrido en anchura (BFS)");
                Console.WriteLine("6. Ver diferencia entre DFS y BFS");
                Console.WriteLine("0. Salir");
                Console.Write("Selecciona una opcion: ");

                while (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.Write("Entrada invalida. Ingresa un numero entero: ");
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del vertice: ");
                        grafo.AgregarVertice(Console.ReadLine() ?? "");
                        break;

                    case 2:
                        Console.Write("Vertice origen: ");
                        string origen = Console.ReadLine() ?? "";
                        Console.Write("Vertice destino: ");
                        string destino = Console.ReadLine() ?? "";
                        grafo.AgregarArista(origen, destino);
                        break;

                    case 3:
                        Console.Write("Vertice a consultar: ");
                        grafo.MostrarVecinos(Console.ReadLine() ?? "");
                        break;

                    case 4:
                        Console.Write("Vertice inicial para DFS: ");
                        grafo.RecorridoDFS(Console.ReadLine() ?? "");
                        break;

                    case 5:
                        Console.Write("Vertice inicial para BFS: ");
                        grafo.RecorridoBFS(Console.ReadLine() ?? "");
                        break;

                    case 6:
                        grafo.MostrarDiferenciaDFSyBFS();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }

            } while (opcion != 0);
        }
    }
}
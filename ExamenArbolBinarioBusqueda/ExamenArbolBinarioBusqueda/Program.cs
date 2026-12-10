using System;

namespace ExamenArbolBinarioBusqueda
{
    class Nodo
    {
        public int Valor;
        public Nodo? Izquierdo;
        public Nodo? Derecho;

        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }

    class ArbolBinarioBusqueda
    {
        private Nodo? raiz;

        // Método separado para insertar sin duplicados
        public bool Insertar(int valor)
        {
            if (Buscar(valor))
            {
                return false; // No se permiten duplicados
            }

            raiz = InsertarRecursivo(raiz, valor);
            return true;
        }

        private Nodo InsertarRecursivo(Nodo? actual, int valor)
        {
            if (actual == null)
            {
                return new Nodo(valor);
            }

            if (valor < actual.Valor)
            {
                actual.Izquierdo = InsertarRecursivo(actual.Izquierdo, valor);
            }
            else if (valor > actual.Valor)
            {
                actual.Derecho = InsertarRecursivo(actual.Derecho, valor);
            }

            return actual;
        }

        // Método separado para buscar un valor
        public bool Buscar(int valor)
        {
            return BuscarRecursivo(raiz, valor);
        }

        private bool BuscarRecursivo(Nodo? actual, int valor)
        {
            if (actual == null)
                return false;

            if (valor == actual.Valor)
                return true;

            return valor < actual.Valor
                ? BuscarRecursivo(actual.Izquierdo, valor)
                : BuscarRecursivo(actual.Derecho, valor);
        }

        // Métodos separados para recorridos
        public void MostrarPreorden()
        {
            Console.Write("Preorden:  ");
            if (raiz == null)
                Console.WriteLine("(Árbol vacío)");
            else
            {
                RecorrerPreorden(raiz);
                Console.WriteLine();
            }
        }

        private void RecorrerPreorden(Nodo? nodo)
        {
            if (nodo == null) return;
            Console.Write($"{nodo.Valor} ");
            RecorrerPreorden(nodo.Izquierdo);
            RecorrerPreorden(nodo.Derecho);
        }

        public void MostrarInorden()
        {
            Console.Write("Inorden:   ");
            if (raiz == null)
                Console.WriteLine("(Árbol vacío)");
            else
            {
                RecorrerInorden(raiz);
                Console.WriteLine();
            }
        }

        private void RecorrerInorden(Nodo? nodo)
        {
            if (nodo == null) return;
            RecorrerInorden(nodo.Izquierdo);
            Console.Write($"{nodo.Valor} ");
            RecorrerInorden(nodo.Derecho);
        }

        public void MostrarPostorden()
        {
            Console.Write("Postorden: ");
            if (raiz == null)
                Console.WriteLine("(Árbol vacío)");
            else
            {
                RecorrerPostorden(raiz);
                Console.WriteLine();
            }
        }

        private void RecorrerPostorden(Nodo? nodo)
        {
            if (nodo == null) return;
            RecorrerPostorden(nodo.Izquierdo);
            RecorrerPostorden(nodo.Derecho);
            Console.Write($"{nodo.Valor} ");
        }

        // Contar total de nodos
        public int ContarNodos()
        {
            return ContarNodosRecursivo(raiz);
        }

        private int ContarNodosRecursivo(Nodo? nodo)
        {
            if (nodo == null) return 0;
            return 1 + ContarNodosRecursivo(nodo.Izquierdo) + ContarNodosRecursivo(nodo.Derecho);
        }
    }

    class Program
    {
        static void Main()
        {
            ArbolBinarioBusqueda abb = new ArbolBinarioBusqueda();
            int opcion;

            do
            {
                Console.WriteLine("\n=== ARBOL BINARIO DE BUSQUEDA (ABB) ===");
                Console.WriteLine("1. Insertar numero entero");
                Console.WriteLine("2. Buscar un valor");
                Console.WriteLine("3. Mostrar recorridos (Preorden, Inorden, Postorden)");
                Console.WriteLine("4. Mostrar total de nodos");
                Console.WriteLine("0. Salir");
                Console.Write("Selecciona una opcion: ");

                while (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.Write("Entrada invalida. Ingresa un numero entero: ");
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa el numero entero a insertar: ");
                        if (int.TryParse(Console.ReadLine(), out int valorInsertar))
                        {
                            if (abb.Insertar(valorInsertar))
                                Console.WriteLine($"Valor {valorInsertar} insertado correctamente.");
                            else
                                Console.WriteLine($"El valor {valorInsertar} ya existe. No se permiten duplicados.");
                        }
                        else
                        {
                            Console.WriteLine("Error: debes ingresar un numero entero valido.");
                        }
                        break;

                    case 2:
                        Console.Write("Ingresa el numero a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int valorBuscar))
                        {
                            bool existe = abb.Buscar(valorBuscar);
                            Console.WriteLine(existe
                                ? $"El valor {valorBuscar} SI existe en el arbol."
                                : $"El valor {valorBuscar} NO existe en el arbol.");
                        }
                        else
                        {
                            Console.WriteLine("Error: debes ingresar un numero entero valido.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("\n--- Recorridos ---");
                        abb.MostrarPreorden();
                        abb.MostrarInorden();
                        abb.MostrarPostorden();
                        break;

                    case 4:
                        Console.WriteLine($"Total de nodos en el arbol: {abb.ContarNodos()}");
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
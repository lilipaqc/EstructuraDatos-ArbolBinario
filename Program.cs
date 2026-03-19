using System;

// entrada del programa
// se maneja el menú y la interacción con el usuario
namespace ArbolBST
{
    class Program
    {
        //Instancia del árbol que se usará durante toda la ejecución
        static ArbolBinario arbol = new ArbolBinario();

        static void Main(string[] args)
        {
            int opcion;

            // menú se repite hasta que el usuario elija salir, opción 0
            do
            {
                MostrarMenu();
                Console.Write("\n  Elige una opción: ");
                opcion = LeerEntero();

                switch (opcion)
                {
                    case 1: Insertar(); break;
                    case 2: Buscar(); break;
                    case 3: Eliminar(); break;
                    case 4: MostrarRecorridos(); break;
                    case 5: MostrarEstadisticas(); break;
                    case 6: Limpiar(); break;
                    case 0: Console.WriteLine("\n  ¡Hasta luego!\n"); break;
                    default: Console.WriteLine("\n  Opción no válida."); break;
                }

                // pausa para que el usuario pueda leer el resultado
                if (opcion != 0)
                {
                    Console.WriteLine("\n  Presiona ENTER para continuar...");
                    Console.ReadLine();
                }

            } while (opcion != 0);
        }

        // Dibuja el menú principal en consola
        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("   ÁRBOL BINARIO DE BÚSQUEDA (BST)    ");
            Console.WriteLine("                                      ");
            Console.WriteLine("  1. Insertar valor                   ");
            Console.WriteLine("  2. Buscar valor                     ");
            Console.WriteLine("  3. Eliminar valor                   ");
            Console.WriteLine("  4. Ver recorridos                   ");
            Console.WriteLine("  5. Ver mínimo, máximo y altura      ");
            Console.WriteLine("  6. Limpiar árbol                    ");
            Console.WriteLine("  0. Salir                            ");
           
        }

        // Pide un valor al usuario y lo inserta en el árbol
        static void Insertar()
        {
            Console.Write("\n  Ingresa el valor a insertar: ");
            int val = LeerEntero();
            arbol.Insertar(val);
            Console.WriteLine($"\n   Valor {val} insertado correctamente.");
        }

        // pide un valor y verifica si existe en el arbol
        static void Buscar()
        {
            Console.Write("\n  Ingresa el valor a buscar: ");
            int val = LeerEntero();
            bool encontrado = arbol.Buscar(val);
            Console.WriteLine(encontrado
                ? $"\n   El valor {val} SÍ existe en el árbol."
                : $"\n   El valor {val} NO existe en el árbol.");
        }

        // Pide un valor y lo elimina del árbol si existe
        static void Eliminar()
        {
            if (arbol.EstaVacio())
            {
                Console.WriteLine("\n  El árbol está vacío, no hay nada que eliminar.");
                return;
            }
            Console.Write("\n  Ingresa el valor a eliminar: ");
            int val = LeerEntero();
            arbol.Eliminar(val);
            Console.WriteLine("   Operación de eliminación completada.");
        }

        // Muestra los tres tipos de recorrido del árbol
        static void MostrarRecorridos()
        {
            if (arbol.EstaVacio())
            {
                Console.WriteLine("\n  El árbol está vacío.");
                return;
            }

            Console.WriteLine("\n      RECORRIDOS DEL ÁRBOL    ");

            Console.Write("\n  PreOrden  (Raíz, Izq, Der): ");
            arbol.PreOrden(arbol.Raiz);

            Console.Write("\n  InOrden   (Izq, Raíz, Der): ");
            arbol.InOrden(arbol.Raiz);

            Console.Write("\n  PostOrden (Izq, Der, Raíz): ");
            arbol.PostOrden(arbol.Raiz);

            Console.WriteLine();
        }

        // muestra el valor mínimo, máximo y la altura actual del árbol
        static void MostrarEstadisticas()
        {
            if (arbol.EstaVacio())
            {
                Console.WriteLine("\n  El árbol está vacío.");
                return;
            }

            Console.WriteLine("\n      ESTADÍSTICAS DEL ÁRBOL    ");
            Console.WriteLine($"\n  Mínimo : {arbol.ObtenerMinimo()}");
            Console.WriteLine($"  Máximo : {arbol.ObtenerMaximo()}");
            Console.WriteLine($"  Altura : {arbol.Altura(arbol.Raiz)}");
        }

        // Vacía el árbol completamente
        static void Limpiar()
        {
            arbol.Limpiar();
            Console.WriteLine("\n   Árbol limpiado correctamente.");
        }

        // Lee un numero entero desde consola y valida que sea correcto
        //sigue pidiendo el dato si el usuario escribe algo que no es numero
        static int LeerEntero()
        {
            int resultado;
            while (!int.TryParse(Console.ReadLine(), out resultado))
                Console.Write("  Por favor ingresa un número válido: ");
            return resultado;
        }
    }
}


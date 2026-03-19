using System;

//Contiene toda la logica del Árbol Binario de Búsqueda
namespace ArbolBST
{
    class ArbolBinario
    {
        //La raíz es el punto de entrada del árbol
        //desde aquí se accede a todos los demás nodos
        private Nodo raiz;

        //Propiedad pública para que program pueda leer la raíz
        public Nodo Raiz => raiz;

        //verifica si el árbol no tiene ningún nodo todavía
        public bool EstaVacio() => raiz == null;

        
        // INSERCIÓN

        //método público que inicia la inserción desde la raíz
        public void Insertar(int valor)
        {
            raiz = InsertarRec(raiz, valor);
        }

        //Método recursivo que encuentra el lugar correcto para insertar
        //recorre el árbol comparando valores hasta llegar a un espacio vacio
        private Nodo InsertarRec(Nodo nodo, int valor)
        {
            //si llegamos a un espacio vacío aquí va el nuevo nodo
            if (nodo == null)
                return new Nodo(valor);

            if (valor < nodo.Valor)
                //el valor es menor, entonces va al subárbol izquierdo
                nodo.Izquierdo = InsertarRec(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                //El valor es mayor, entonces va al subárbol derecho
                nodo.Derecho = InsertarRec(nodo.Derecho, valor);
            else
                //El valor ya existe, no se permiten duplicados en un BST
                Console.WriteLine($"  El valor {valor} ya existe en el árbol.");

            return nodo;
        }

        
        // BÚSQUEDA

        //Método público que inicia la búsqueda desde la raíz
        public bool Buscar(int valor)
        {
            return BuscarRec(raiz, valor);
        }

        //metodo recursivo que recorre el árbol buscando el valor
        //aprovecha el orden del BST para descartar mitades del árbol
        private bool BuscarRec(Nodo nodo, int valor)
        {
            //Si llegamos a null, el valor no existe en el árbol
            if (nodo == null) return false;

            //encontramos el valor
            if (nodo.Valor == valor) return true;

            if (valor < nodo.Valor)
                //El valor buscado es menor, seguimos por la izquierda
                return BuscarRec(nodo.Izquierdo, valor);
            else
                //El valor buscado es mayor, seguimos por la derecha
                return BuscarRec(nodo.Derecho, valor);
        }


        // ELIMINACIÓN

        //Método público que inicia la eliminación desde la raíz
        public void Eliminar(int valor)
        {
            raiz = EliminarRec(raiz, valor);
        }

        // método recursivo que maneja los 3 casos posibles de eliminación:
        // 1) Nodo sin hijos se elimina directamente
        // 2) Nodo con un hijo se reemplaza con ese hijo
        // 3) Nodo con dos hijos se reemplaza con el sucesor más pequeño
        private Nodo EliminarRec(Nodo nodo, int valor)
        {
            //el valor no existe en el árbol
            if (nodo == null)
            {
                Console.WriteLine("  Valor no encontrado en el árbol.");
                return null;
            }

            if (valor < nodo.Valor)
                //el valor a eliminar esta en el subárbol izquierdo
                nodo.Izquierdo = EliminarRec(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                // El valor a eliminar está en el subárbol derecho
                nodo.Derecho = EliminarRec(nodo.Derecho, valor);
            else
            {
                //encontramos el nodo a eliminar

                //Caso 1 y 2: sin hijo izquierdo, subimos el hijo derecho
                if (nodo.Izquierdo == null) return nodo.Derecho;

                //caso 2: sin hijo derecho, subimos el hijo izquierdo
                if (nodo.Derecho == null) return nodo.Izquierdo;

                // Caso 3: tiene dos hijos
                //buscamos el sucesor,el menor del subárbol derecho
                // y lo usamos para reemplazar el nodo eliminado
                nodo.Valor = ObtenerMinValor(nodo.Derecho);
                nodo.Derecho = EliminarRec(nodo.Derecho, nodo.Valor);
            }

            return nodo;
        }

        //Recorre hacia la izquierda hasta el final para obtener el menor valor
        //se usa como auxiliar en la eliminación con dos hijos
        private int ObtenerMinValor(Nodo nodo)
        {
            int min = nodo.Valor;
            while (nodo.Izquierdo != null)
            {
                min = nodo.Izquierdo.Valor;
                nodo = nodo.Izquierdo;
            }
            return min;
        }

       
        // RECORRIDOS

        //PreOrden: visita raíz, izquierdo, derecho
        //util para copiar o exportar la estructura del árbol
        public void PreOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                Console.Write(nodo.Valor + " "); // primero la raíz
                PreOrden(nodo.Izquierdo);        //luego el lado izquierdo
                PreOrden(nodo.Derecho);          //por último el lado derecho
            }
        }

        //InOrden: visita izquierdo, raíz, derecho
        // produce los valores ordenados de menor a mayor
        public void InOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                InOrden(nodo.Izquierdo);         // primero el lado izquierdo
                Console.Write(nodo.Valor + " "); // luego la raíz
                InOrden(nodo.Derecho);           // por último el lado derecho
            }
        }

        //PostOrden: visita izquierdo, derecho, raíz
        //Útil para eliminar el árbol completo de forma segura
        public void PostOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                PostOrden(nodo.Izquierdo);       // Primero el lado izquierdo
                PostOrden(nodo.Derecho);         // luego el lado derecho
                Console.Write(nodo.Valor + " "); // por último la raíz
            }
        }

        
        // MÍNIMO Y MÁXIMO

        //En un BST el mínimo siempre está en el nodo más a la izquierda
        public int ObtenerMinimo()
        {
            if (raiz == null) throw new Exception("El árbol está vacío.");
            Nodo actual = raiz;
            while (actual.Izquierdo != null)
                actual = actual.Izquierdo;
            return actual.Valor;
        }

        //en un BST el máximo siempre está en el nodo más a la derecha
        public int ObtenerMaximo()
        {
            if (raiz == null) throw new Exception("El árbol está vacío.");
            Nodo actual = raiz;
            while (actual.Derecho != null)
                actual = actual.Derecho;
            return actual.Valor;
        }

    
        // ALTURA

        //Calcula la altura del árbol: la cantidad de niveles desde la raíz
        // hasta la hoja más lejana. Un árbol con un solo nodo tiene altura 0.
        public int Altura(Nodo nodo)
        {
            // Si no hay nodo, la altura es -1 pues el árbol vacío no tiene niveles
            if (nodo == null) return -1;

            // Calculamos la altura del subárbol izquierdo y derecho
            int alturaIzq = Altura(nodo.Izquierdo);
            int alturaDer = Altura(nodo.Derecho);

            // La altura del árbol es la rama más larga más 1 por el nodo actual
            return Math.Max(alturaIzq, alturaDer) + 1;
        }

        
        // LIMPIAR

        // Elimina todos los nodos poniendo la raíz en null
        // el recolector de basura de C# libera la memoria automáticamente
        public void Limpiar()
        {
            raiz = null;
        }
    }
}

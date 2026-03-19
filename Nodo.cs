// Representa cada elemento individual del arbol
//cada nodo guarda un valor y apunta a sus dos hijos
namespace ArbolBST
{
    class Nodo
    {
        //Valor que almacena este nodo
        public int Valor;

        //Referencia al hijo izquierdo valores menores
        public Nodo Izquierdo;

        //Referencia al hijo derecho valores mayores
        public Nodo Derecho;

        //Constructor: crea el nodo con un valor y sin hijos aun
        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }
}


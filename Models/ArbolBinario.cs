using System;
using System.Collections.Generic;

namespace DocuTrack.Models
{
    public class ArbolBinario
    {
        public Nodo Raiz { get; private set; }
        public int Comparaciones { get; private set; }

        public ArbolBinario()
        {
            Raiz = null;
        }

        public bool Insertar(string nombre, bool esCarpeta)
        {
            Comparaciones = 0;
            if (string.IsNullOrEmpty(nombre))
                return false;

            if (Buscar(nombre) != null)
                return false; // No permitir duplicados

            Raiz = InsertarRecursivo(Raiz, nombre, esCarpeta);
            return true;
        }

        private Nodo InsertarRecursivo(Nodo nodo, string nombre, bool esCarpeta)
        {
            if (nodo == null)
            {
                return new Nodo(nombre, esCarpeta);
            }

            int comparacion = string.Compare(nombre, nodo.Nombre, StringComparison.OrdinalIgnoreCase);
            Comparaciones++;

            if (comparacion < 0)
            {
                nodo.Izquierdo = InsertarRecursivo(nodo.Izquierdo, nombre, esCarpeta);
            }
            else if (comparacion > 0)
            {
                nodo.Derecho = InsertarRecursivo(nodo.Derecho, nombre, esCarpeta);
            }

            return nodo;
        }

        public Nodo Buscar(string nombre)
        {
            Comparaciones = 0;
            return BuscarRecursivo(Raiz, nombre);
        }

        private Nodo BuscarRecursivo(Nodo nodo, string nombre)
        {
            if (nodo == null)
                return null;

            int comparacion = string.Compare(nombre, nodo.Nombre, StringComparison.OrdinalIgnoreCase);
            Comparaciones++;

            if (comparacion == 0)
                return nodo;
            else if (comparacion < 0)
                return BuscarRecursivo(nodo.Izquierdo, nombre);
            else
                return BuscarRecursivo(nodo.Derecho, nombre);
        }

        public bool Actualizar(string nombreAntiguo, string nombreNuevo)
        {
            if (string.IsNullOrEmpty(nombreAntiguo) || string.IsNullOrEmpty(nombreNuevo))
                return false;

            Nodo nodo = Buscar(nombreAntiguo);
            if (nodo == null)
                return false;

            if (Buscar(nombreNuevo) != null)
                return false; // El nuevo nombre ya existe

            bool esCarpeta = nodo.EsCarpeta;
            Eliminar(nombreAntiguo);
            return Insertar(nombreNuevo, esCarpeta);
        }

        public bool Eliminar(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
                return false;

            if (Buscar(nombre) == null)
                return false;

            Raiz = EliminarRecursivo(Raiz, nombre);
            return true;
        }

        private Nodo EliminarRecursivo(Nodo nodo, string nombre)
        {
            if (nodo == null)
                return null;

            int comparacion = string.Compare(nombre, nodo.Nombre, StringComparison.OrdinalIgnoreCase);

            if (comparacion < 0)
            {
                nodo.Izquierdo = EliminarRecursivo(nodo.Izquierdo, nombre);
            }
            else if (comparacion > 0)
            {
                nodo.Derecho = EliminarRecursivo(nodo.Derecho, nombre);
            }
            else
            {
                // Nodo encontrado
                if (nodo.Izquierdo == null && nodo.Derecho == null)
                {
                    // Caso hoja
                    return null;
                }
                else if (nodo.Izquierdo == null)
                {
                    // Caso con un hijo (derecho)
                    return nodo.Derecho;
                }
                else if (nodo.Derecho == null)
                {
                    // Caso con un hijo (izquierdo)
                    return nodo.Izquierdo;
                }
                else
                {
                    // Caso con dos hijos: encontrar sucesor (mínimo del subárbol derecho)
                    Nodo sucesor = EncontrarMinimo(nodo.Derecho);
                    nodo.Nombre = sucesor.Nombre;
                    nodo.EsCarpeta = sucesor.EsCarpeta;
                    nodo.Derecho = EliminarRecursivo(nodo.Derecho, sucesor.Nombre);
                }
            }

            return nodo;
        }

        private Nodo EncontrarMinimo(Nodo nodo)
        {
            while (nodo.Izquierdo != null)
            {
                nodo = nodo.Izquierdo;
            }
            return nodo;
        }

        public List<Nodo> RecorridoPreorden()
        {
            var resultado = new List<Nodo>();
            RecorridoPreordenRecursivo(Raiz, resultado);
            return resultado;
        }

        private void RecorridoPreordenRecursivo(Nodo nodo, List<Nodo> resultado)
        {
            if (nodo != null)
            {
                resultado.Add(nodo);
                RecorridoPreordenRecursivo(nodo.Izquierdo, resultado);
                RecorridoPreordenRecursivo(nodo.Derecho, resultado);
            }
        }

        public List<Nodo> RecorridoInorden()
        {
            var resultado = new List<Nodo>();
            RecorridoInordenRecursivo(Raiz, resultado);
            return resultado;
        }

        private void RecorridoInordenRecursivo(Nodo nodo, List<Nodo> resultado)
        {
            if (nodo != null)
            {
                RecorridoInordenRecursivo(nodo.Izquierdo, resultado);
                resultado.Add(nodo);
                RecorridoInordenRecursivo(nodo.Derecho, resultado);
            }
        }

        public List<Nodo> RecorridoPostorden()
        {
            var resultado = new List<Nodo>();
            RecorridoPostordenRecursivo(Raiz, resultado);
            return resultado;
        }

        private void RecorridoPostordenRecursivo(Nodo nodo, List<Nodo> resultado)
        {
            if (nodo != null)
            {
                RecorridoPostordenRecursivo(nodo.Izquierdo, resultado);
                RecorridoPostordenRecursivo(nodo.Derecho, resultado);
                resultado.Add(nodo);
            }
        }

        public List<Nodo> RecorridoPorNiveles()
        {
            var resultado = new List<Nodo>();
            if (Raiz == null) return resultado;

            var cola = new Queue<Nodo>();
            cola.Enqueue(Raiz);

            while (cola.Count > 0)
            {
                Nodo actual = cola.Dequeue();
                resultado.Add(actual);

                if (actual.Izquierdo != null)
                    cola.Enqueue(actual.Izquierdo);
                if (actual.Derecho != null)
                    cola.Enqueue(actual.Derecho);
            }

            return resultado;
        }

        public int GetAltura()
        {
            return CalcularAltura(Raiz);
        }

        private int CalcularAltura(Nodo nodo)
        {
            if (nodo == null)
                return -1;

            int alturaIzquierda = CalcularAltura(nodo.Izquierdo);
            int alturaDerecha = CalcularAltura(nodo.Derecho);

            return 1 + Math.Max(alturaIzquierda, alturaDerecha);
        }

        // Métodos para encontrar nodos específicos
        public Nodo EncontrarNodoHoja()
        {
            var nodos = RecorridoPorNiveles();
            foreach (var nodo in nodos)
            {
                if (nodo.Izquierdo == null && nodo.Derecho == null)
                {
                    return nodo;
                }
            }
            return null;
        }

        public Nodo EncontrarNodoConUnHijo()
        {
            var nodos = RecorridoPorNiveles();
            foreach (var nodo in nodos)
            {
                bool tieneIzquierdo = nodo.Izquierdo != null;
                bool tieneDerecho = nodo.Derecho != null;
                
                if ((tieneIzquierdo && !tieneDerecho) || (!tieneIzquierdo && tieneDerecho))
                {
                    return nodo;
                }
            }
            return null;
        }

        public Nodo ObtenerRaiz()
        {
            return Raiz;
        }
    }
}
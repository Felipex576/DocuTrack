using DocuTrack.Models;
using System;
using System.Collections.Generic;

namespace DocuTrack.Views
{
    public class ArbolView
    {
        public void MostrarArbol(ArbolBinario arbol)
        {
            Console.WriteLine("\n====== Árbol Binario ======");
            if (arbol.Raiz == null)
            {
                Console.WriteLine("Árbol vacío");
                return;
            }

            ImprimirNodo(arbol.Raiz, "", true);
            Console.WriteLine();
        }

        private void ImprimirNodo(Nodo nodo, string prefijo, bool esUltimo)
        {
            if (nodo != null)
            {
                Console.Write(prefijo);
                if (prefijo.Length > 0)
                {
                    Console.Write(esUltimo ? "└── " : "├── ");
                }

                string tipo = nodo.EsCarpeta ? "[Carpeta]" : "[Archivo]";
                Console.WriteLine($"{nodo.Nombre} {tipo}");
                
                string nuevoPrefijo = prefijo + (prefijo.Length > 0 ? (esUltimo ? "    " : "│   ") : "");
                
                var hijos = new List<(Nodo, bool)> { (nodo.Izquierdo, false), (nodo.Derecho, true) };
                var hijosValidos = new List<(Nodo, bool)>();
                
                foreach (var (hijo, esDerecho) in hijos)
                {
                    if (hijo != null) hijosValidos.Add((hijo, esDerecho));
                }
                
                for (int i = 0; i < hijosValidos.Count; i++)
                {
                    var (hijo, esDerecho) = hijosValidos[i];
                    bool esUltimoHijo = (i == hijosValidos.Count - 1);
                    ImprimirNodo(hijo, nuevoPrefijo, esUltimoHijo);
                }
            }
        }

        public void MostrarResultadoBusqueda(string nombre, bool encontrado, int comparaciones)
        {
            string resultado = encontrado ? "Encontrado" : "No encontrado";
            Console.WriteLine($"Búsqueda de '{nombre}': {resultado} (comparaciones: {comparaciones})");
        }

        public void MostrarRecorrido(string tipo, List<Nodo> nodos)
        {
            Console.WriteLine($"\n--- Recorrido {tipo} ---");
            foreach (var nodo in nodos)
            {
                string tipoNodo = nodo.EsCarpeta ? "[C]" : "[A]";
                Console.Write($"{nodo.Nombre} {tipoNodo} ");
            }
            Console.WriteLine();
        }

        public void MostrarAltura(int altura)
        {
            Console.WriteLine($"\nAltura del árbol: {altura}");
        }

        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }

        public void MostrarCasoEliminacion(string caso)
        {
            Console.WriteLine($"Caso de eliminación: {caso}");
        }

        public void MostrarErrorDuplicado(string nombre)
        {
            Console.WriteLine($"Error: Ya existe un nodo con el nombre '{nombre}'. No se permiten duplicados.");
        }
    }
}
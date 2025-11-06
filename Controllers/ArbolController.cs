using DocuTrack.Models;
using DocuTrack.Views;
using System;
using System.Collections.Generic;

namespace DocuTrack.Controllers
{
    public class ArbolController
    {
        private ArbolBinario arbol;
        private ArbolView view;

        public ArbolController()
        {
            arbol = new ArbolBinario();
            view = new ArbolView();
        }

        public void EjecutarProyecto()
        {
            Console.WriteLine("========= Proyecto DocuTrack S.A. =========\n");

            // 1. Construcción del árbol
            Console.WriteLine("=== 1. Construcción del árbol ===");
            ConstruirArbol();
            view.MostrarArbol(arbol);

            // 2. Búsquedas rápidas
            Console.WriteLine("\n=== 2. Búsquedas rápidas ===");
            RealizarBusquedas();

            // 3. Actualizaciones selectivas
            Console.WriteLine("\n === 3. Actualizaciones selectivas ===");
            RealizarActualizacionesAutomaticas();

            // 4. Eliminaciones selectivas
            Console.WriteLine("\n === 4. Eliminaciones selectivas ===");
            RealizarEliminacionesAutomaticas();

            // 5. Recorridos de verificación
            Console.WriteLine("\n === 5. Recorridos de verificación ===");
            RealizarRecorridos();

            // 6. Altura del árbol
            view.MostrarAltura(arbol.GetAltura());
        }

        private void ConstruirArbol()
        {
            // Insertar al menos 14 nodos para cumplir con los requisitos
            var nodos = new (string nombre, bool esCarpeta)[]
            {
                ("Proyectos", true),
                ("Documentos", true),
                ("Reportes", true),
                ("Contratos", true),
                ("Facturas", true),
                ("Archivos2023", true),
                ("Archivos2024", true),
                ("Planificacion.xlsm", false),
                ("Contrato_A.docx", false),
                ("Contrato_B.docx", false),
                ("Informe_Q1.pdf", false),
                ("Informe_Q2.pdf", false),
                ("Resumen.txt", false),
                ("Backup.zip", false)
            };

            foreach (var (nombre, esCarpeta) in nodos)
            {
                bool insertado = arbol.Insertar(nombre, esCarpeta);
                if (!insertado)
                {
                    view.MostrarErrorDuplicado(nombre);
                }
            }
        }

        private void RealizarBusquedas()
        {
            // 2 existentes en subárbol izquierdo
            BuscarYMostrar("Documentos");
            BuscarYMostrar("Contratos");

            // 2 existentes en subárbol derecho
            BuscarYMostrar("Reportes");
            BuscarYMostrar("Archivos2024");

            // 2 inexistentes
            BuscarYMostrar("Inexistente1");
            BuscarYMostrar("Inexistente2");
        }

        private void BuscarYMostrar(string nombre)
        {
            var nodo = arbol.Buscar(nombre);
            view.MostrarResultadoBusqueda(nombre, nodo != null, arbol.Comparaciones);
        }

        private void RealizarActualizacionesAutomaticas()
        {
            // Actualizar hoja - encontrar automáticamente
            Console.WriteLine("\n- Actualizando archivo hoja:");
            Nodo nodoHoja = arbol.EncontrarNodoHoja();
            if (nodoHoja != null)
            {
                string nuevoNombre = $"{nodoHoja.Nombre}Actualizado";
                bool actualizado = arbol.Actualizar(nodoHoja.Nombre, nuevoNombre);
                if (actualizado)
                {
                    Console.WriteLine($"Nodo hoja '{nodoHoja.Nombre}' actualizado a '{nuevoNombre}'");
                    view.MostrarArbol(arbol);
                }
                else
                {
                    Console.WriteLine($"Error al actualizar nodo hoja: '{nodoHoja.Nombre}'");
                }
            }
            else
            {
                Console.WriteLine("No se encontró un nodo hoja para actualizar.");
            }

            // Actualizar nodo con un hijo - encontrar automáticamente
            Console.WriteLine("\n- Actualizando nodo con un hijo:");
            Nodo nodoConUnHijo = arbol.EncontrarNodoConUnHijo();
            if (nodoConUnHijo != null)
            {
                string nuevoNombre = $"{nodoConUnHijo.Nombre}Actualizado";
                bool actualizado = arbol.Actualizar(nodoConUnHijo.Nombre, nuevoNombre);
                if (actualizado)
                {
                    Console.WriteLine($"Nodo con un hijo '{nodoConUnHijo.Nombre}' actualizado a '{nuevoNombre}'");
                    view.MostrarArbol(arbol);
                }
                else
                {
                    Console.WriteLine($"Error al actualizar nodo con un hijo: '{nodoConUnHijo.Nombre}'");
                }
            }
            else
            {
                Console.WriteLine("No se encontró un nodo con un solo hijo para actualizar.");
            }

            // Actualizar raíz - usar la raíz actual
            Console.WriteLine("\n- Actualizando raíz:");
            Nodo raizActual = arbol.ObtenerRaiz();
            if (raizActual != null)
            {
                string nuevoNombre = $"{raizActual.Nombre}Actualizado";
                bool actualizado = arbol.Actualizar(raizActual.Nombre, nuevoNombre);
                if (actualizado)
                {
                    Console.WriteLine($"Raíz '{raizActual.Nombre}' actualizada a '{nuevoNombre}'");
                    view.MostrarArbol(arbol);
                }
                else
                {
                    Console.WriteLine($"Error al actualizar raíz: '{raizActual.Nombre}'");
                }
            }
            else
            {
                Console.WriteLine("No hay raíz para actualizar.");
            }
        }

        private void RealizarEliminacionesAutomaticas()
        {
            // Eliminar hoja - encontrar automáticamente
            Console.WriteLine("\n- Eliminando hoja:");
            Nodo nodoHoja = arbol.EncontrarNodoHoja();
            if (nodoHoja != null)
            {
                bool eliminado = arbol.Eliminar(nodoHoja.Nombre);
                if (eliminado)
                {
                    Console.WriteLine($"Nodo hoja '{nodoHoja.Nombre}' eliminado");
                    view.MostrarArbol(arbol);
                }
                else
                {
                    Console.WriteLine($"Error al eliminar nodo hoja: '{nodoHoja.Nombre}'");
                }
            }
            else
            {
                Console.WriteLine("No se encontró un nodo hoja para eliminar.");
            }

            // Eliminar nodo con un hijo - encontrar automáticamente
            Console.WriteLine("\n- Eliminando nodo con un hijo:");
            Nodo nodoConUnHijo = arbol.EncontrarNodoConUnHijo();
            if (nodoConUnHijo != null)
            {
                bool eliminado = arbol.Eliminar(nodoConUnHijo.Nombre);
                if (eliminado)
                {
                    Console.WriteLine($"Nodo con un hijo '{nodoConUnHijo.Nombre}' eliminado");
                    view.MostrarArbol(arbol);
                }
                else
                {
                    Console.WriteLine($"Error al eliminar nodo con un hijo: '{nodoConUnHijo.Nombre}'");
                }
            }
            else
            {
                Console.WriteLine("No se encontró un nodo con un solo hijo para eliminar.");
            }

            // Eliminar raíz - usar la raíz actual
            Console.WriteLine("\n- Eliminando raíz:");
            Nodo raizActual = arbol.ObtenerRaiz();
            if (raizActual != null)
            {
                bool eliminado = arbol.Eliminar(raizActual.Nombre);
                if (eliminado)
                {
                    Console.WriteLine($"Raíz '{raizActual.Nombre}' eliminada");
                    view.MostrarArbol(arbol);
                }
                else
                {
                    Console.WriteLine($"Error al eliminar raíz: '{raizActual.Nombre}'");
                }
            }
            else
            {
                Console.WriteLine("No hay raíz para eliminar.");
            }
        }

        private void RealizarRecorridos()
        {
            view.MostrarRecorrido("Preorden", arbol.RecorridoPreorden());
            view.MostrarRecorrido("Inorden", arbol.RecorridoInorden());
            view.MostrarRecorrido("Postorden", arbol.RecorridoPostorden());
            view.MostrarRecorrido("Por Niveles", arbol.RecorridoPorNiveles());
            
            Console.WriteLine("\nJustificación: El recorrido Inorden confirma que el BST sigue ordenado,");
            Console.WriteLine("ya que visita los nodos en orden ascendente según la clave (Nombre).");
        }
    }
}
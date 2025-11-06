# DocuTrack S.A. - Sistema de Gestión de Documentos

Sistema de gestión jerárquica de documentos implementado con un Árbol Binario de Búsqueda (BST) que modela un árbol de documentos (carpetas/archivos) usando arquitectura MVC. Proyecto para consola .NET en C#.

## Estructura del proyecto

DocuTrack/
├── Models/
│   ├── ArbolBinario.cs
│   └── Nodo.cs
├── Views/
│   └── ArbolView.cs
├── Controllers/
│   └── ArbolController.cs
├── Program.cs
└── README.md

## Requisitos para ejecutar

- .NET 6.0 o superior
- Visual Studio o Visual Studio Code con el SDK de .NET

## Compilación y ejecución

dotnet build
dotnet run

## Checklist (implementado)
- Construcción del árbol con >= 14 nodos.
- Impresión ASCII del árbol inicial.
- 6 búsquedas (2 izq, 2 der, 2 inexistentes) con número de comparaciones.
- 3 actualizaciones (hoja, un hijo, raíz) implementadas como Eliminar + Insertar.
- 3 eliminaciones (hoja, un hijo, raíz) con impresión tras cada una.
- Recorridos: preorden, inorden, postorden y por niveles.
- Altura final calculada.

## Autor

Felipe Clavijo
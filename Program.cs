using DocuTrack.Controllers;

namespace DocuTrack
{
    class Program
    {
        static void Main(string[] args)
        {
            var controller = new ArbolController();
            controller.EjecutarProyecto();
        }
    }
}
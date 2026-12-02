internal class Program
{
    public  string originalContent { get; set; } = Path.Combine(Directory.GetCurrentDirectory(),"original.txt");
    private static void Main(string[] args)
    {
        string routerMonitor = Path.Combine(Directory.GetDirectoryRoot(Directory.GetCurrentDirectory()), "home", Environment.UserName, ".config", "hypr", "monitors.lua");

        Program app = new Program();
        
        if (File.Exists(routerMonitor)) {
            Console.WriteLine("El archivo a aparecido!");
            Console.WriteLine("Elige que monitor vas a querer cambiar la resolucion");
            Console.WriteLine("0) HDMI-A-1\n1) HDMI-A-3");
            string? option = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(option)) Environment.Exit(1);
            if (!option.Contains('1') || option.Contains('0')) {
                Console.WriteLine("\nDebes poner un monitor que exista ");
                Environment.Exit(1);
            }

            string monitor = option == "1" ? "HDMI-A-3" : "HDMI-A-1";

            Console.WriteLine(string.Format("Monitor selecionado: {0}\nAhora seleciona la resolucion que quieres poner. ej\n 800x600@100",monitor));

            option = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(option)) Environment.Exit(1);
            if (!option.Contains('x') && !option.Contains('@')) {
                Console.WriteLine("\nDebes poner una resolucion correcta con el formato: 800x600@100");
                Environment.Exit(1);
            }


            string contentOfMonitor = File.ReadAllText(routerMonitor); // ver el contenido...
            // limpiar el contenido antes de cambiar la resolucion.
            File.WriteAllText(routerMonitor,File.ReadAllText(app.originalContent));

            // Realizar operacion.
            app.setResolution(option,routerMonitor,monitor);
        }
    }

    private string? placeHolder(string monitor,string resolution) {
        if (monitor == "HDMI-A-1" || monitor == "HDMI-A-3") {
            string result = string.Format("hl.monitor(% output = '{0}', mode = '{1}', position = 'auto', scale = 1 &)",monitor,resolution);
            return result.Replace('%','{').Replace('&','}');
        }
        Console.WriteLine("Error el monitor no existe.");
        Environment.Exit(1);
        return "";
    }

    private void setResolution(string r,string pathMonitor,string monitor) {
        string? placeHolder = this.placeHolder(monitor,r);

        Console.WriteLine(placeHolder);

        if (string.IsNullOrEmpty(placeHolder)) {
            Console.WriteLine("Algo salio mal");
            Environment.Exit(1);
        }
        File.AppendAllText(pathMonitor,placeHolder);
    }
}

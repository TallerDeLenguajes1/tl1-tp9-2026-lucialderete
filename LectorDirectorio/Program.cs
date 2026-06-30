string ruta;
do
{
    Console.WriteLine("Ingrese la ruta del directorio");
    ruta= Console.ReadLine();
    if (!Directory.Exists(ruta))
    {
        Console.WriteLine("El la ruta del directorio no existe. \n Ingrese otra direccion");
    }
}while(!Directory.Exists(ruta));

string[] carpetaDirectorio = Directory.GetDirectories(ruta);
string[] archivosDelDirectorio = Directory.GetFiles(ruta);

if(carpetaDirectorio.Length != 0)
{
    Console.WriteLine("Carpetas encontradas en el directorio");
    foreach(string carpeta in carpetaDirectorio)
    {
        string subcarpeta = Path.GetFileName(carpeta);
        Console.WriteLine(subcarpeta);
    }
}
else
{
    Console.WriteLine("no existen carpetas en esta direccion");
}

if(archivosDelDirectorio.Length != 0)
{
    Console.WriteLine("Archivos encontrados en el directorio: ");
    foreach(var archivo in archivosDelDirectorio)
    {
        FileInfo file = new FileInfo(archivo);
        Console.WriteLine($"{file.Name}\t{Math.Round(file.Length/1024.0, 2):F2} KB");
    }
}
else
{
    Console.WriteLine("no existen archivos en esta direccion");
}

List<string> datosArchivos = new List<string>();
datosArchivos.Add("Nombre, Tamanio(KB), Fecha de ultima modificacion");

foreach(var archivo in archivosDelDirectorio)
{
    FileInfo file = new FileInfo(archivo);
    string nombre = file.Name;
    double tamanio = Math.Round(file.Length/1024.0, 2);
    string ultimaModificacion = file.LastWriteTime.ToString("dd/MM/yyyy HH:mm");;
    string linea = $"{nombre}, {tamanio:F2}, {ultimaModificacion}";
    datosArchivos.Add(linea);
}

string nombreArchivoCSV = "reporte_archivos.csv";
string direccionArchivoCSV = Path.Combine(ruta, nombreArchivoCSV);
File.WriteAllLines(direccionArchivoCSV, datosArchivos);

if (File.Exists(direccionArchivoCSV))
{
    Console.WriteLine("archivo creado exitosamente");
}
else
{
    Console.WriteLine("Error, no se pudo crear el archivo");
}
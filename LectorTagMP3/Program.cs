using System.Text;
using EspacioTag;

string direccionArchivo;
while (true)
{
    Console.WriteLine("Ingrese la direccion del archivo mp3 que quiere analizar");
    direccionArchivo= Console.ReadLine();
    if (!File.Exists(direccionArchivo))
    {
        Console.WriteLine("el archivo ingresado no existe");
        continue;
    }
    break;
}

using (FileStream archivo = new FileStream(direccionArchivo, FileMode.Open, FileAccess.Read))
using(BinaryReader archivoBinario = new BinaryReader(archivo))
{
    archivo.Seek(-128, SeekOrigin.End);
    byte[] tag = archivoBinario.ReadBytes(128);
    string cadena = Encoding.GetEncoding("latin1").GetString(tag, 0, 3);
    if(cadena != "TAG")
    {
        Console.WriteLine("Este archivo no contiene un tag ID3v1 valido.");
    }
    else
    {
        Id3v1Tag datosCancion = new Id3v1Tag(tag);

        Console.WriteLine("Información de la cancion:\n");
        Console.WriteLine($"Nombre: {datosCancion.Titulo}");
        Console.WriteLine($"Artista: {datosCancion.Artista}");
        Console.WriteLine($"Album: {datosCancion.Album}");
        Console.WriteLine($"Anio: {datosCancion.AnioCancion}");
    }
    
}




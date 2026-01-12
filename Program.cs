
using System.Runtime.InteropServices.Marshalling;

int nilai;
string nama;

Console.WriteLine("Aplikasi Nilai Siswa");

Console.Write("Masukkan nama");
nama = Console.ReadLine();

Console.Write("Masukkan nilai");
nilai = int.Parse(Console.ReadLine());

if (nilai >= 75)
{
    Console.WriteLine("Status: lulus");
}
else
{
    Console.WriteLine("Status: tidak lulus");
}


using System.Text;
using System.IO;

//1

Console.Write("Сколько контактов: ");
int n = Convert.ToInt32(Console.ReadLine());
File.WriteAllText("contacts.csv", "name;contact\n", Encoding.UTF8);
for (int i = 0; i < n; i++)
{
    Console.Write("название контакта: ");
    string name = Console.ReadLine();
    Console.Write("контакт: ");
    string contact = Console.ReadLine();
    File.AppendAllText("contacts.csv", $"{name};{contact}\n", Encoding.UTF8);
}
string text = File.ReadAllText("contacts.csv", Encoding.UTF8);
Console.WriteLine(text);

//2

string text2 = File.ReadAllText(@"D:\Users\babenischev.na4293\source\repos\ConsoleApp9\ConsoleApp9\tablica.csv", Encoding.UTF8);
Console.WriteLine(text2);

//3

Console.Write("Введите имя исходного файла (например, contacts.csv): ");
string oldFile = Console.ReadLine();
Console.Write("Введите новую кодировку (например, utf-8 или utf-26): ");
string encName = Console.ReadLine();
Console.Write("Введите новый разделитель (например, , или |): ");
string newSep = Console.ReadLine();
Console.Write("Введите имя нового файла (например, new.csv): ");
string newFile = Console.ReadLine();
string text3 = File.ReadAllText(oldFile, Encoding.UTF8);
text3 = text3.Replace(";", newSep);
Encoding newEncoding = Encoding.GetEncoding(encName);
File.WriteAllText(newFile, text3, newEncoding);
Console.WriteLine("Файл перезаписан.");

string text4 = File.ReadAllText(newFile, Encoding.UTF8);
Console.WriteLine(text4);
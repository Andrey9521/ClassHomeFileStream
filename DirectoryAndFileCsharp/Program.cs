// string path1 = @"C:\test\MyFile.txt";
// FileInfo file = new FileInfo(path1);
//
// string path2 = @"C:\test2\MyFile.txt";
//
// await File.WriteAllTextAsync(path1, "Hello World!");
// await File.AppendAllTextAsync(path1, "\nMy text number two");
// string fileText = await File.ReadAllTextAsync(path1);
// Console.WriteLine(fileText);
//

using System.ComponentModel.DataAnnotations;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

// CopyFile(path1, path2);

// void CopyFile(string path, string newPath)
// {
//     FileInfo file = new FileInfo(path);
//     if (file.Exists)
//     {
//         file.CopyTo(newPath, true);
//     }
// }

// void MuveFile(string path, string newPath)
// {
//     FileInfo file = new FileInfo(newPath);
//     if (file.Exists)
//     {
//         file.MoveTo(newPath, true);
//     }
// }
//
//
// void DeleteFile()
// {
//     if (file.Exists)
//     {
//         file.Delete();
//     }
// }
// void ShowInfoFile()
// {
//     if (file.Exists)
//     {
//         Console.WriteLine($"Name file: {file.Name}");
//         Console.WriteLine($"Created time: {file.CreationTime}");
//         Console.WriteLine($"Size: {file.Length} bytes");
//     }
//     
// }
//____________________FileStream__binarni______________
// string path = @"TextFile.txt";
// if (File.Exists(path))
//     Console.WriteLine("File exists");
// else
// {
//     Console.WriteLine("File does not exist");
// }


// using System.Text;
// string path = @"C:\test\MyFile.txt";
// string text = "\"Дуже гарна погода\"";
//
// using (StreamWriter fstream = new StreamWriter(path, false))
// {
//     await fstream.WriteAsync(text);
// }
// using (StreamReader fstream = new StreamReader(path))
// {
//     string result = await fstream.ReadToEndAsync();
//     Console.WriteLine(result);
// }
// using (StreamReader sr = new StreamReader(path))
// {
//     string? line;
//     while ((line = await sr.ReadLineAsync()) != null)
//     {
//         Console.WriteLine(line);
//     }
// }
// using (FileStream fstream = new FileStream(path, FileMode.OpenOrCreate))
// {
//     byte[] buffer = Encoding.Default.GetBytes(text);
//     await fstream.WriteAsync(buffer, 0, buffer.Length);
//     Console.WriteLine("ДАНІ ЗАПИСАНІ");
// }
// using (FileStream fstream = File.OpenRead(path))
// {
//     byte[] buffer = new byte[fstream.Length];
//     await fstream.ReadAsync(buffer, 0, buffer.Length);
//     string textFromFile = Encoding.Default.GetString(buffer);
//     Console.WriteLine(textFromFile);
// }
//____________________Home_BFile_______________

//1.1
// string path = @"D:/Test/test.txt";

// async Task First(string path)
// {
//     Console.WriteLine("Enter your name:");
//     string name = Console.ReadLine();
//     using (StreamWriter sw = new StreamWriter(path, false))
//     {
//         await sw.WriteLineAsync("Hello " + name);
//     }
//
//     using (StreamReader sr = new StreamReader(path))
//     {
//         string line = await sr.ReadLineAsync();
//         Console.WriteLine(line);
//     }
//
//     int lineCount = 0;
//     using (StreamReader sr = new StreamReader(path))
//     {
//         while (sr.ReadLine() != null)
//         {
//             lineCount++;
//         }
//         Console.WriteLine($"Line count: {lineCount}");
//     }
// }
//2.3
// string path = @"D:\Test\test.txt";
// string path2 = @"D:/Test/test2.txt";
// await ReadeText(path);
// async Task ReadeText(string path)
// {
//     if (!File.Exists(path))
//     {
//         Console.WriteLine("File not found");
//         return;
//     }
//     using (StreamReader sr = new StreamReader(path))
//     {
//         string? line;
//         while ((line = await sr.ReadLineAsync()) != null)
//         {
//             
//             if (line.Trim().ToLower().StartsWith("error"))
//             {
//                 
//                 Console.WriteLine($"Your line: {line}");
//                 using (StreamWriter sw = new StreamWriter(path2, true))
//                 {
//                     await sw.WriteLineAsync(line);
//                     Console.WriteLine("Text input in: test2.txt");
//                 }
//                 return;
//             }
//         }
//         Console.WriteLine("Your file not have line - error");
//     }
// }
//2.4
// string path = @"D:\Test\input.txt";
// string path2 = @"D:\Test\output.txt";
// await WriteText();
// async Task WriteText()
// {
//     if (!File.Exists(path))
//     {
//         Console.WriteLine("File not found");
//         return; 
//     }
//
//     using (StreamWriter sw = File.CreateText(path2))
//     {
//         int counter = 1;
//         using (StreamReader sr = new StreamReader(path))
//         {
//             string? line;
//             while ((line = await sr.ReadLineAsync()) != null)
//             {
//                 await sw.WriteLineAsync($"{counter++}. {line}");
//             }
//         }
//         Console.WriteLine("Your file has been created");
//     }
// }
//3.5
// string path = @"D:\Test\log.txt";
// await MyLog();
// async Task MyLog(){
//     if (!File.Exists(path))
//     {
//         Console.WriteLine("File does not exist");
//         return;
//     }
//     using (StreamWriter sw = new StreamWriter(path, true))
//     {
//         string date = DateTime.Now.ToString("dd/MM/yyyy/HH:mm:ss");
//         await sw.WriteLineAsync($"Your program is started at {date}");
//         Console.WriteLine("Start program");
//     }
//     Console.WriteLine("Your program is finished");
// }
//3.6
// string path = @"D:\Test\test.txt";;
// string outputPath = @"D:\Test\result.txt";
// await CountOfLine(path, outputPath);
// async Task CountOfLine(string input, string output)
// {
//     if (!File.Exists(input))
//     {
//         Console.WriteLine("File not found: " + input);
//         return;
//     }
//     using (StreamReader sr = new StreamReader(path))
//     using (StreamWriter sw = new StreamWriter(output))
//     {
//         string? line;
//         int lineNumber = 1;
//         while ((line = await sr.ReadLineAsync()) != null)
//         {
//             int wordCount = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
//             await sw.WriteLineAsync($"Line - {lineNumber++}, count {wordCount}");
//         }
//     }
//     Console.WriteLine("Done");
// }


//__________________Class_work____________________
// string path = "person.dat";
//
// Person[] people =
// {
//     new Person("Tom", 32),
//     new Person("John", 24)
// };
//
// List<Person> people2 = new List<Person>();
// using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
// {
//     string name = "";
//     int age;
//     while (reader.PeekChar() > -1)
//     {
//         name = reader.ReadString();
//         age = reader.ReadInt32();
//         people2.Add(new Person(name, age));
//     }
// }
//
// foreach (Person person in people2)
// {
//     Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
// }


// using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create)))
// {
//     foreach (Person person in people)
//     {
//         writer.Write(person.Name);
//         writer.Write(person.Age);
//     }
//     Console.WriteLine("Done");
// }
// using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
// {
//     string name = reader.ReadString();
//     int age = reader.ReadInt32();
//     Console.WriteLine($"Name: {name}, Age: {age}");
//     name = reader.ReadString();
//     age = reader.ReadInt32();
//     Console.WriteLine($"Name: {name}, Age: {age}");
// }
// class Person
// {
//     public string Name { get; set; }
//     public int Age { get; set; }
//
//     public Person(string name, int age)
//     {
//         Name = name;
//         Age = age;
//     }
// }

//_______________________Zip_file________
// string sourceFile = "book.pdf";
// string compressedFile = "book.gz";
// string targetFile = "book_new.pdf";
// await CompressAsync(sourceFile, compressedFile);
// await DecompressAsync(compressedFile, targetFile);
// async Task CompressAsync(string sourceFile, string compressedFile)
// {
//     using FileStream sourceStream = new FileStream(sourceFile, FileMode.OpenOrCreate);
//     using FileStream targetStream = File.Create(compressedFile);
//     
//     using GZipStream compressionStream = new GZipStream(targetStream, CompressionMode.Compress);
//     await sourceStream.CopyToAsync(compressionStream);
//     
//     Console.WriteLine($"Compressing file {sourceFile} done");
//     Console.WriteLine($"Uncompress Size = {sourceStream.Length} - Compressed Size {targetStream.Length}");
// }
//
// async Task DecompressAsync(string compressedFile, string targetFile)
// {
//     using FileStream sourceStream = new FileStream(compressedFile, FileMode.Open);
//     using FileStream targetStream = File.Create(targetFile);
//     
//     using GZipStream decompressionStream = new GZipStream(sourceStream, CompressionMode.Decompress);
//     await decompressionStream.CopyToAsync(targetStream);
//     Console.WriteLine($"Decompressing file {compressedFile} done");
// }
//_________________
// string sourceFolder = @"D:\folder";
// string zipFolder = @"D:\test3.zip";
// string targetFolder = "new_folder";

// ZipFile.CreateFromDirectory(sourceFolder, zipFolder);
// Console.WriteLine($"Done");
// ZipFile.ExtractToDirectory(zipFolder, targetFolder);
// Console.WriteLine($"Done 2");

// Console.WriteLine(IsSafePath(zipFolder));
// bool IsSafePath(string path)
// {
//  
//     char[] invalidChars = Path.GetInvalidPathChars()
//         .Concat(Path.GetInvalidFileNameChars()).ToArray();
//  
//     if (path.Any(c => invalidChars.Contains(c)))
//         return false;
//  
//  
//     if (Regex.IsMatch(path, @"[А-Яа-яЇїІіЄєҐґ]"))
//         return false;
//  
//  
//     if (path.Contains(" "))
//         return false;
//  
//  
//     if (path.Length > 250)
//         return false;
//  
//     return true;
// }




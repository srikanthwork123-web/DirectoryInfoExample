using System;
using System.IO;

namespace namespace1
{
    class Program
    {
        static void Main()
        {
            //DirectoryInfo   provides information about your folder and inside folder files and subfolders information.
            DirectoryInfo d = new DirectoryInfo(@"D:\CSharp\myfolder1");
            Console.WriteLine("Exists: " + d.Exists);

            if (d.Exists)
            {
                Console.WriteLine("Full name: " + d.FullName);
                Console.WriteLine("Name: " + d.Name);
                Console.WriteLine("Directory name: " + d.Parent);
                Console.WriteLine("Creation date and time: " + d.CreationTime);
                Console.WriteLine("Modification date and time: " + d.LastWriteTime);
                Console.WriteLine("Access date and time: " + d.LastAccessTime);

                Console.WriteLine("\nFiles:");
                FileInfo[] files = d.GetFiles();
                //USING FOR LOOP PRINT THE ARRAY DATA
                for (int i = 0; i < files.Length; i++)
                {
                    Console.WriteLine(files[i].FullName);
                }
                //Using Foreach Loop print the filesInfo array data
                foreach(var item in files)
                {
                    Console.WriteLine(item.FullName);
                }
                  
                Console.WriteLine("\nSub directories:");
                DirectoryInfo[] directories = d.GetDirectories();
                for (int i = 0; i < directories.Length; i++)
                {
                    Console.WriteLine(directories[i].FullName);
                }

                //Using Foreach Loop print the DirectioriesInfo ArrayData
                foreach (var item in directories)
                {
                    Console.WriteLine(item.FullName);
                }
            }

            Console.ReadKey();
        }
    }
}/*OUTPUT:
  * Exists: True
Full name: D:\CSharp\myfolder1
Name: myfolder1
Directory name: CSharp
Creation date and time: 03-03-2026 08:40:40
Modification date and time: 03-03-2026 08:47:29
Access date and time: 03-03-2026 08:47:40

Files:
D:\CSharp\myfolder1\SQL  detail notes.pdf
D:\CSharp\myfolder1\sql in 16 days ??.pdf
D:\CSharp\myfolder1\SQL Kannababu (1).pdf

Sub directories:
D:\CSharp\myfolder1\EMAILDASHBOARD
D:\CSharp\myfolder1\SMSDASHBOARD
*/



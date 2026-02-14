using System;
using Student_Average_Calculation;

// 1. Nesne oluşturma / Crate Object
Averages averagesHelper = new Averages();

Console.WriteLine("--- Student Average Calculation Program ---\n");

    // 2. İsim ve Soyisim Girişi / Surname and Name Input
    Console.Write("Student Name: ");
    string studentName = Console.ReadLine() ?? "Unknown";

    Console.Write("Student Surname: ");
    string studentSurname = Console.ReadLine() ?? "Unknown";

    // 3. Öğrenci Numarası / Student Number Input with Validation
    int studentNumber; // Değişkeni dışarıda tanımlıyoruz /  We declare the variable outside to use it after the loop
    Console.Write("Student Number Input: ");
    string? inputNumber = Console.ReadLine();


while (!int.TryParse(inputNumber, out studentNumber))
{
    Console.Write("Error! Invalid Number. Please enter a valid integer: ");
    inputNumber = Console.ReadLine();
}

// 4. Notları Kullanıcıdan Alma / Student Grades Input
Console.Write("Grade 1: ");
int n1 = int.Parse(Console.ReadLine() ?? "0");
Console.Write("Grade 2: ");
int n2 = int.Parse(Console.ReadLine() ?? "0");
Console.Write("Grade 3: ");
int n3 = int.Parse(Console.ReadLine() ?? "0");

// 5. Struct Kullanımı ve Hesaplamalar / Using Struct and Calculations
Student student = new Student(studentName, studentSurname, studentNumber, n1, n2, n3);
double avg = averagesHelper.average(student.Not1, student.Not2, student.Not3);
string letter = averagesHelper.averageLetter(avg);

// 6. Çıktı Ekranı / Output Screen
Console.WriteLine("\n-------------------------------------------");
Console.WriteLine($"Student Information: {student.Name} {student.Surname} (No: {student.StudentNumber})");
Console.WriteLine($"Average: {avg:F2}"); // F2: Virgülden sonra 2 basamak gösterir / F2: Shows 2 decimal places
Console.WriteLine($"Grade Letter: {letter}");
Console.WriteLine("-------------------------------------------");

Console.WriteLine($"====================");

Console.WriteLine("Press the Exit Random Key Button.\n");

Console.WriteLine($"====================");

Console.ReadKey(); // Programın hemen kapanmamasını önler / Prevents the program from closing immediately
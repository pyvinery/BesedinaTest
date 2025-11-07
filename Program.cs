using LibraryLib;


LibraryFunctions lib = new LibraryFunctions();

Console.WriteLine("Название библиотеки: " + lib.GetLibraryName());
Console.WriteLine("Главный библиотекарь: " + lib.GetChiefLibrarian());

Console.WriteLine("\nСписок сотрудников:");
foreach (var staff in lib.GetStaff())
    Console.WriteLine(staff);

Console.WriteLine("\nДобавляем нового сотрудника: Смирнов А.Б.");
lib.AddStaff("Смирнов А.Б.");

Console.WriteLine("Список сотрудников после добавления:");
foreach (var staff in lib.GetStaff())
    Console.WriteLine(staff);

Console.WriteLine("\nМеняем главного библиотекаря на Петров П.С.");
lib.SetChiefLibrarian("Петров П.С.");
Console.WriteLine("Новый главный библиотекарь: " + lib.GetChiefLibrarian());

string code = lib.GenerateBookCode("FAN");
Console.WriteLine("Код книги: " + code);

Console.ReadLine();
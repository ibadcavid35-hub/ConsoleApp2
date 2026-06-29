using ConsoleApp2.Models;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Debtor> debtor = Debtor.debtors;

            //2.rhyta.com və ya dayrep.com domenlərində e-poçt ünvanı olan borclular.

            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nrhyta.com və ya dayrep.com domenlərində e-poçt ünvanı olan borclular.\n");
            Console.ResetColor();
            var debtorNames = debtor.Where(email => email.Email.Contains("rhyta.com") || email.Email.Contains("dayrep.com")).Select(name => name.FullName);
            if (debtorNames.Any()) { foreach (var debtorName in debtorNames) { Console.WriteLine(debtorName); } } else Console.WriteLine("Borclu tapılmadı.");


            //3.Yaşı 26-dan 36-ya qədər olan borclular.

            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nYaşı 26-dan 36-ya qədər olan borclular.\n");
            Console.ResetColor();
            var debtorsByAge = debtor.Where(year => (2026 - year.BirthDay.Year) >= 26 && (2026 - year.BirthDay.Year) <= 36).Select(name => name.FullName);
            if (debtorsByAge.Any()) { foreach (var debtorName in debtorsByAge) { Console.WriteLine(debtorName); } } else Console.WriteLine("Borclu tapılmadı.");


            //4.Borcu 5000-dən çox olmayan borclular.

            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nBorcu 5000-dən çox olmayan borclular.\n");
            Console.ResetColor();
            var debtorsWithDebtUpTo5000 = debtor.Where(debt => debt.Debt < 5000).Select(name => name.FullName);
            if (debtorsWithDebtUpTo5000.Any()) { foreach (var debtorName in debtorsWithDebtUpTo5000) { Console.WriteLine(debtorName); } } else Console.WriteLine("Borclu tapılmadı.");


            //5.Bütöv adı 18 simvoldan çox olan və telefon nömrəsində ən azı 2 dəfə '7' rəqəmi keçən borclular.

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nBütöv adı 18 simvoldan çox olan və telefon nömrəsində ən azı 2 dəfə '7' rəqəmi keçən borclular.\n");
            Console.ResetColor();
            var longNameDebtors = debtor.Where(x => x.FullName.Length > 18 && x.Phone.Count(c => c == '7') >= 2).Select(name => name.FullName);
            if (longNameDebtors.Any()) { foreach (var debtorName in longNameDebtors) { Console.WriteLine(debtorName); } } else Console.WriteLine("Borclu tapılmadı.");


            //7.Qışda anadan olan borcluları çıxarmaq.

            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nQışda anadan olan borcluları çıxarmaq.\n");
            Console.ResetColor();
            var winterBornDebtors = debtor.Where(month => month.BirthDay.Month == 12 || month.BirthDay.Month == 1 || month.BirthDay.Month == 2).Select(n => n.FullName);
            if (winterBornDebtors.Any()) { foreach (var debtorName in winterBornDebtors) { Console.WriteLine(debtorName); } } else Console.WriteLine("Borclu tapılmadı.");


            //8.Borcu ümumi borcların orta məbləğindən çox olan borcluları çıxarmaq və nəticəni əvvəl soyadına görə artan, sonra isə borc məbləğinə görə azalan qaydada sıralanması.

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nBorcu ümumi borcların orta məbləğindən çox olan borcluları çıxarmaq və nəticəni əvvəl soyadına görə artan, sonra isə borc məbləğinə görə azalan qaydada sıralanması.\n");
            Console.ResetColor();
            double AvarageDebt = debtor.Average(x => x.Debt);
            var debtorsAboveAverageDebt = debtor.Where(debt => debt.Debt > AvarageDebt).OrderBy(name => name.FullName).OrderByDescending(debt => debt.Debt);
            if (debtorsAboveAverageDebt.Any()) { foreach (var debtorInfo in debtorsAboveAverageDebt) { Console.WriteLine($"Fullname: {debtorInfo.FullName} | Debt: {debtorInfo.Debt}"); } } else Console.WriteLine("Borclu tapılmadı.");


            //9.Telefon nömrəsində '8' rəqəmi olmayan borcluların yalnız soyadını, yaşını və ümumi borc məbləğini çıxarılması.

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nTelefon nömrəsində '8' rəqəmi olmayan borcluların yalnız soyadını, yaşını və ümumi borc məbləğini çıxarılması.\n");
            Console.ResetColor();
            var debtorsWithout8 = debtor.Where(phone => !phone.Phone.Contains('8')).OrderByDescending(debt => debt.Debt).Select(debtorInfo => new { surname = debtorInfo.FullName.Split(' ')[2], debt = debtorInfo.Debt, age = 2026 - debtorInfo.BirthDay.Year });
            if (debtorsWithout8.Any()) { foreach (var debtorInfo in debtorsWithout8) { Console.WriteLine($"Surname: {debtorInfo.surname} | Age: {debtorInfo.age} | Debt: {debtorInfo.debt}"); } } else Console.WriteLine("Borclu tapılmadı.");


            //11.Adında və soyadında ən azı 3 eyni hərf olan borcluların siyahısını çıxarın və onların əlifba sırasına görə çeşidlənməsi

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nAdında və soyadında ən azı 3 eyni hərf olan borcluların siyahısını çıxarın və onların əlifba sırasına görə çeşidlənməsi\n");
            Console.ResetColor();
            var sortedDebtorsWithThreeSameLetters = debtor.Where(name => name.FullName.ToLower().Replace(" ", "").GroupBy(letter => letter).Any(letter => letter.Count() >= 3)).OrderBy(n => n.FullName)
                .Select(name => name.FullName); if (sortedDebtorsWithThreeSameLetters.Any()) { foreach (var debtorName in sortedDebtorsWithThreeSameLetters) { Console.WriteLine(debtorName); } } else Console.WriteLine("Borclu tapılmadı.");


            //13.Borcluların ən çoxunun doğulduğu ili çıxarmaq.

            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nBorcluların ən çoxunun doğulduğu ili çıxarmaq.\n"); Console.ResetColor();
            var mostCommonBirthYear = debtor.GroupBy(year => year.BirthDay.Year).OrderByDescending(x => x.Count()).FirstOrDefault();
            if (mostCommonBirthYear != null) { Console.WriteLine($"Ən çox borclu {mostCommonBirthYear.Key} ilində doğulub!"); } else Console.WriteLine("Borclu tapılmadı.");


            //14.Borcu ən böyük olan 5 borclunun siyahısını çıxarmaq.

            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nBorcu ən böyük olan 5 borclunun siyahısını çıxarmaq.\n"); Console.ResetColor();
            var top5DebtorsByDebt = debtor.OrderByDescending(debt => debt.Debt).Take(5);
            if (top5DebtorsByDebt.Any()) { foreach (var debtorInfo in top5DebtorsByDebt) { Console.WriteLine($"Surname: {debtorInfo.FullName} | Debt: {debtorInfo.Debt}"); } } else Console.WriteLine("Borclu tapılmadı.");


            //15.Bütün borcluların borclarını cəmləyərək ümumi borcu çıxarmaq.

            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nBütün borcluların borclarını cəmləyərək ümumi borcu çıxarmaq.\n"); Console.ResetColor();
            var totalDebt = debtor.Sum(debt => debt.Debt); if (totalDebt != 0) { Console.WriteLine($"Ümumi borc: {totalDebt}"); } else { Console.WriteLine("Borc yoxdur."); }


            //16.İkinci Dünya müharibəsini görmüş bocluların siyahısını çıxarmaq.

            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nİkinci Dünya müharibəsini görmüş borcluların siyahısını çıxarmaq.\n"); Console.ResetColor();
            var ww2Debtors = debtor.Where(year => year.BirthDay.Year <= 1945).Select(name => name.FullName);
            if (ww2Debtors.Any()) { foreach (var debtorName in ww2Debtors) { Console.WriteLine(debtorName); } } else Console.WriteLine("Borclu tapılmadı.");


            //18.Nömrəsində təkrar rəqəmlər olmayan borcluların və onların borc məbləğinin çıxarılması.
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nNömrəsində təkrar rəqəmlər olmayan borcluların və onların borc məbləğinin çıxarılması.\n");
            Console.ResetColor();
            var debtorsWithoutRepeatedDigits = debtor.Where(phone => phone.Phone.Distinct().Count() == phone.Phone.Length);
            if (debtorsWithoutRepeatedDigits.Any())
            {
                foreach (var debtorInfo in debtorsWithoutRepeatedDigits)
                { Console.WriteLine($"Debtor: {debtorInfo.FullName} | Debt: {debtorInfo.Debt}"); }
            }
            else Console.WriteLine("Borclu tapılmadı.");


            //19.
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nBütün borclular bugündən etibarən hər ay 500 AZN borc ödəyəcəklər. " +
                "Öz doğum gününə qədər borcunu tam ödəyə bilən borcluların siyahısını çıxarmaq.\n");
            Console.ResetColor();
            var debtBirthday = debtor.Where(year => (year.Debt - 500 * (year.BirthDay.Month) <= 0)).Select(name => name.FullName);
            if (debtBirthday.Any()) { foreach (var debtorName in debtBirthday) { Console.WriteLine(debtorName); } } else Console.WriteLine("Borclu tapılmadı.");


            //20.Adındakı və soyadındakı hərflərdən \"smile\" sözünü düzəltmək mümkün olan borcluların siyahısını çıxarmaq.
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nAdındakı və soyadındakı hərflərdən \"smile\" sözünü düzəltmək mümkün olan borcluların siyahısını çıxarmaq.\n");
            Console.ResetColor();
            var smileWordDebtors = debtor.Where(x => x.FullName.Contains("s") && x.FullName.Contains("m") && x.FullName.Contains("i") && x.FullName.Contains("l") && x.FullName.Contains("e")).Select(x => x.FullName);
            if (smileWordDebtors.Any()) { foreach (var debtorName in smileWordDebtors) { Console.WriteLine(debtorName); } } else Console.WriteLine("Borclu tapılmadı.");
        }

    }
}
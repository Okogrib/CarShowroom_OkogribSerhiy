using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace CarShowroom_Okogrib
{
    internal class Program
    {
        const string CsvSeparator = ";";

        static string Escape(string value)
        {
            if (value == null)
            {
                return "";
            }

            bool needQuotes = value.Contains(CsvSeparator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");

            if (!needQuotes)
            {
                return value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            bool running = true;
            bool dirty = false;

            const int capacity = 100;
            double[] carPrices = new double[capacity];
            int count = 0;

            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] vins = new string[Capacity];
            string[] brands = new string[Capacity];
            int[] modelCodes = new int[Capacity];
            int[] years = new int[Capacity];
            int[] mileages = new int[Capacity];
            string[] colors = new string[Capacity];
            double[] prices = new double[Capacity];
            bool[] isSold = new bool[Capacity];

            int carsCount = 0;
            int nextId = 1;

            const int ModelDirCapacity = 20;
            int[] modelDirIds = new int[ModelDirCapacity];
            string[] modelDirNames = new string[ModelDirCapacity];
            bool[] modelDirActive = new bool[ModelDirCapacity];
            int modelDirCount = 0;
            int nextModelDirId = 1;

            const int UserCapacity = 20;
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] passwordHashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;
            int currentUserIndex = -1;

            Console.WriteLine($"Каталог файлів даних: {AppContext.BaseDirectory}");
            Console.WriteLine($"Шлях до файлу записів: {PathTo("records.txt")}");
            Console.WriteLine($"Шлях до CSV-файлу: {PathTo("records.csv")}");
            Console.WriteLine();

            if (!LoadModelDirectory(modelDirIds, modelDirNames, modelDirActive, ref modelDirCount, ref nextModelDirId, ModelDirCapacity))
            {
                SeedSampleModelCodes(modelDirIds, modelDirNames, modelDirActive, ref modelDirCount, ref nextModelDirId, ModelDirCapacity);
            }

            if (!LoadUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity))
            {
                EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity);
            }

            LoadRecords(ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, ref carsCount, ref nextId, Capacity, modelDirIds, modelDirCount);
            dirty = false;
            Console.WriteLine();

            while (running)
            {
                if (currentUserIndex == -1)
                {
                    ShowAuthMenu();
                    string authChoice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    switch (authChoice)
                    {
                        case "1":
                            currentUserIndex = Login(logins, passwordHashes, fullNames, roles, userActive, userCount);
                            Pause();
                            break;
                        case "2":
                            if (Register(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity))
                            {
                                dirty = true;
                            }
                            Pause();
                            break;
                        case "0":
                            if (dirty)
                            {
                                Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
                                string answer = Normalize(Console.ReadLine()).ToLower();
                                if (answer == "так" || answer == "yes" || answer == "1")
                                {
                                    SaveAll(
                                        modelDirIds, modelDirNames, modelDirActive, modelDirCount,
                                        userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                                        ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount,
                                        ref dirty);
                                }
                            }
                            running = false;
                            Console.WriteLine("Роботу програми завершено. До побачення!");
                            break;
                        default:
                            Console.WriteLine("Помилка: оберіть 1, 2 або 0.");
                            Pause();
                            break;
                    }
                    continue;
                }

                string currentRole = roles[currentUserIndex];
                ShowMenu(fullNames[currentUserIndex], currentRole, dirty);
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintCarsTable(ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount, modelDirIds, modelDirNames, modelDirCount);
                        Pause();
                        break;
                    case "2":
                        if (AddCar(currentRole, ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, ref carsCount, ref nextId, Capacity, modelDirIds, modelDirNames, modelDirActive, modelDirCount))
                        {
                            dirty = true;
                        }
                        Pause();
                        break;
                    case "3":
                        SearchByBrandSubstring(ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount, modelDirIds, modelDirNames, modelDirCount);
                        Pause();
                        break;
                    case "4":
                        SearchByPriceRange(ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount, modelDirIds, modelDirNames, modelDirCount);
                        Pause();
                        break;
                    case "5":
                        if (EditCarById(currentRole, ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount, modelDirIds, modelDirNames, modelDirActive, modelDirCount))
                        {
                            dirty = true;
                        }
                        Pause();
                        break;
                    case "6":
                        if (DeleteCarById(currentRole, ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, ref carsCount))
                        {
                            dirty = true;
                        }
                        Pause();
                        break;
                    case "7":
                        ShowSinglePassSummary(ids, prices, isSold, carsCount);
                        Pause();
                        break;
                    case "8":
                        if (SeedSampleCars(currentRole, ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, ref carsCount, ref nextId, Capacity))
                        {
                            dirty = true;
                        }
                        Pause();
                        break;
                    case "9": ShowAbout(); Pause(); break;
                    case "10": ShowCostTable(); Pause(); break;
                    case "11": ShowWorkloadTable(); Pause(); break;
                    case "12":
                        if (EnsureAdminRole(currentRole))
                        {
                            double newPrice = ReadDouble("Введіть ціну автомобіля (тис. $, від 1 до 500): ", 1, 500);
                            if (AddPrice(currentRole, carPrices, ref count, newPrice, capacity))
                            {
                                dirty = true;
                            }
                            Console.WriteLine($"Кількість записів у масиві після виклику: {count}");
                        }
                        Pause();
                        break;
                    case "13":
                        PrintPricesTable(carPrices, count);
                        Pause();
                        break;
                    case "14":
                        if (EnsureAdminRole(currentRole))
                        {
                            if (count == 0)
                            {
                                Console.WriteLine("База порожня. Немає елементів для видалення.");
                            }
                            else
                            {
                                PrintPricesTable(carPrices, count);
                                int numberToRemove = ReadInt("Введіть номер запису для видалення: ", -100, 1000);
                                if (RemoveAt(currentRole, carPrices, ref count, numberToRemove - 1))
                                {
                                    dirty = true;
                                }
                            }
                        }
                        Pause();
                        break;
                    case "15":
                        if (count == 0)
                        {
                            Console.WriteLine("База порожня. Неможливо порахувати статистику.");
                        }
                        else
                        {
                            CalculateStatistics(carPrices, count, out double totalSum, out double averagePrice);
                            FindMaxPrice(carPrices, count, out double maxPrice, out int maxNumber);
                            Console.WriteLine("СТАТИСТИКА АВТОСАЛОНУ");
                            Console.WriteLine($"Кількість авто: {count}");
                            Console.WriteLine($"Загальна вартість: {totalSum:F2} тис. $");
                            Console.WriteLine($"Середня ціна авто: {averagePrice:F2} тис. $");
                            Console.WriteLine($"Найдорожчий автомобіль: №{maxNumber} ({maxPrice:F2} тис. $)");
                        }
                        Pause();
                        break;
                    case "16":
                        RunTypesExperiment();
                        Pause();
                        break;
                    case "17":
                        ShowModelDirectory(modelDirIds, modelDirNames, modelDirActive, modelDirCount);
                        Pause();
                        break;
                    case "18":
                        if (AddModelToDirectory(currentRole, modelDirIds, modelDirNames, modelDirActive, ref modelDirCount, ref nextModelDirId, ModelDirCapacity))
                        {
                            dirty = true;
                        }
                        Pause();
                        break;
                    case "19":
                        if (ToggleModelActive(currentRole, modelDirIds, modelDirNames, modelDirActive, modelDirCount))
                        {
                            dirty = true;
                        }
                        Pause();
                        break;
                    case "20":
                        ShowSummaryPivotTable(modelCodes, prices, isSold, carsCount, modelDirIds, modelDirNames, modelDirCount);
                        Pause();
                        break;
                    case "21":
                        RunSelfTest(currentRole);
                        Pause();
                        break;
                    case "22":
                        Console.WriteLine($"Ви вийшли з облікового запису {logins[currentUserIndex]}.");
                        currentUserIndex = -1;
                        Pause();
                        break;
                    case "23":
                        RunCharacterCodesExperiment();
                        Pause();
                        break;
                    case "24":
                        if (ChangePassword(logins, passwordHashes, currentUserIndex))
                        {
                            dirty = true;
                        }
                        Pause();
                        break;
                    case "25":
                        if (SaveRecords(ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount))
                        {
                            dirty = false;
                        }
                        Pause();
                        break;
                    case "26":
                        if (LoadRecords(ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, ref carsCount, ref nextId, Capacity, modelDirIds, modelDirCount))
                        {
                            dirty = false;
                        }
                        Pause();
                        break;
                    case "27":
                        SaveAll(
                            modelDirIds, modelDirNames, modelDirActive, modelDirCount,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                            ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount,
                            ref dirty);
                        Pause();
                        break;
                    case "28":
                        LoadAll(
                            modelDirIds, modelDirNames, modelDirActive, ref modelDirCount, ref nextModelDirId, ModelDirCapacity,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity,
                            ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, ref carsCount, ref nextId, Capacity,
                            ref currentUserIndex, ref dirty);
                        Pause();
                        break;
                    case "29":
                        RunPersistenceSelfTest(currentRole);
                        Pause();
                        break;
                    case "30":
                        ExportCsv(ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount, modelDirIds, modelDirNames, modelDirCount);
                        Pause();
                        break;
                    case "31":
                        if (ImportCsv(currentRole, ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, ref carsCount, ref nextId, Capacity, modelDirIds, modelDirNames, modelDirActive, ref modelDirCount, ref nextModelDirId, ModelDirCapacity))
                        {
                            dirty = true;
                        }
                        Pause();
                        break;
                    case "32":
                        RunCsvSelfTest(currentRole);
                        Pause();
                        break;
                    case "0":
                        if (dirty)
                        {
                            Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
                            string answer = Normalize(Console.ReadLine()).ToLower();
                            if (answer == "так" || answer == "yes" || answer == "1")
                            {
                                SaveAll(
                                    modelDirIds, modelDirNames, modelDirActive, modelDirCount,
                                    userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                                    ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount,
                                    ref dirty);
                            }
                        }
                        running = false;
                        Console.WriteLine("Роботу програми завершено. До побачення!");
                        break;
                    default: Console.WriteLine("Помилка: такого пункту меню не існує. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        static void RunCsvSelfTest(string currentRole)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return;
            }

            Console.WriteLine("САМОПЕРЕВІРКА ЕКСПОРТУ ТА ІМПОРТУ CSV");

            string sampleWithSep = "Чорний; металік";
            string sampleWithQuotes = "Модель \"Sport\"";
            string sampleWithNewLine = "Рядок 1\nРядок 2";
            Console.WriteLine($"1. Escape(\"{sampleWithSep}\") -> {Escape(sampleWithSep)}");
            Console.WriteLine($"2. Escape({sampleWithQuotes}) -> {Escape(sampleWithQuotes)}");
            Console.WriteLine($"3. Escape(з переносом рядка) -> {Escape(sampleWithNewLine).Replace("\n", "\\n")}");

            string rawCsvLine = "1;\"WBA3A5C51DF102938\";\"BMW\";\"Седан\";1;2021;45;\"Чорний; матовий\";34.50;1";
            string[] parsed = SplitCsvLineSmart(rawCsvLine, CsvSeparator);
            Console.WriteLine($"4. SplitCsvLineSmart полів: {parsed.Length}, колір = \"{parsed[7]}\"");

            bool okTrue = TryParseBoolCsv("так", out bool bTrue);
            bool okFalse = TryParseBoolCsv("0", out bool bFalse);
            bool okBad = TryParseBoolCsv("можливо", out _);
            Console.WriteLine($"5. TryParseBoolCsv: \"так\"->{okTrue}/{bTrue}, \"0\"->{okFalse}/{bFalse}, \"можливо\"->{okBad}");

            string[] testLines =
            {
                "Номер;VIN;Марка;Модель;КодМоделі;Рік;Пробіг;Колір;Ціна;Статус",
                "10;WBA99988877766655;BMW;Седан;1;2022;25;Чорний;39.90;так",
                "11;BAD;BMW;Седан;1;2022;25;Чорний;39.90;так",
                "12;WBA11122233344455;Audi;Кросовер;2;1850;25;Сірий;28.00;ні",
                "13;WBA55566677788899;Toyota;Седан;1;2020;40;Білий;abc;1"
            };

            string tempPath = PathTo("selftest_records.csv");
            File.WriteAllLines(tempPath, testLines, Encoding.UTF8);

            int[] tIds = new int[10];
            string[] tVins = new string[10];
            string[] tBrands = new string[10];
            int[] tModels = new int[10];
            int[] tYears = new int[10];
            int[] tMileages = new int[10];
            string[] tColors = new string[10];
            double[] tPrices = new double[10];
            bool[] tSold = new bool[10];
            int tCount = 0;
            int tNextId = 1;

            int[] dIds = { 1, 2 };
            string[] dNames = { "Седан", "Кросовер" };
            bool[] dActive = { true, true };
            int dCount = 2;
            int dNextId = 3;

            int startIdx = !int.TryParse(Normalize(SplitCsvLineSmart(testLines[0], CsvSeparator)[0]), out _) ? 1 : 0;
            int accepted = 0;
            int rejected = 0;

            for (int i = startIdx; i < testLines.Length; i++)
            {
                string[] parts = SplitCsvLineSmart(testLines[i], CsvSeparator);
                if (parts.Length != 10
                    || !int.TryParse(Normalize(parts[0]), out int id) || id <= 0
                    || !LooksLikeVin(Normalize(parts[1]).ToUpper())
                    || !LooksLikeName(Normalize(parts[2]))
                    || !int.TryParse(Normalize(parts[5]), out int yr) || yr < 1990 || yr > 2026
                    || !int.TryParse(Normalize(parts[6]), out int ml) || ml < 0 || ml > 1000
                    || !LooksLikeName(Normalize(parts[7]))
                    || !double.TryParse(Normalize(parts[8]), NumberStyles.Float, CultureInfo.InvariantCulture, out double pr) || pr < 1 || pr > 500
                    || !TryParseBoolCsv(parts[9], out bool sl))
                {
                    rejected++;
                    continue;
                }

                int mc = EnsureModelCodeForImport(parts[3], 0, false, dIds, dNames, dActive, ref dCount, ref dNextId, 10);
                if (mc == -1 || HasDuplicateVin(tVins, tCount, Normalize(parts[1]).ToUpper()))
                {
                    rejected++;
                    continue;
                }

                tIds[tCount] = id;
                tVins[tCount] = Normalize(parts[1]).ToUpper();
                tBrands[tCount] = Normalize(parts[2]);
                tModels[tCount] = mc;
                tYears[tCount] = yr;
                tMileages[tCount] = ml;
                tColors[tCount] = Normalize(parts[7]);
                tPrices[tCount] = pr;
                tSold[tCount] = sl;
                tCount++;
                tNextId = Math.Max(tNextId, id + 1);
                accepted++;
            }

            string exportedFile = PathTo("selftest_export.csv");
            string[] expLines = new string[tCount + 1];
            expLines[0] = string.Join(CsvSeparator, "Номер", "VIN", "Марка", "Модель", "КодМоделі", "Рік", "Пробіг", "Колір", "Ціна", "Статус");
            for (int i = 0; i < tCount; i++)
            {
                expLines[i + 1] = string.Join(CsvSeparator,
                    tIds[i].ToString(), Escape(tVins[i]), Escape(tBrands[i]),
                    Escape(ModelNameById(dIds, dNames, dCount, tModels[i])), tModels[i].ToString(),
                    tYears[i].ToString(), tMileages[i].ToString(), Escape(tColors[i]),
                    tPrices[i].ToString("F2", CultureInfo.InvariantCulture), tSold[i] ? "1" : "0");
            }
            File.WriteAllLines(exportedFile, expLines, Encoding.UTF8);

            Console.WriteLine($"6. Тестовий імпорт: прийнято {accepted}, відкинуто {rejected} (очікувано 1 та 3).");
            Console.WriteLine($"7. Експортовано {tCount} записів у {exportedFile} (збережено {File.Exists(exportedFile)}).");

            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
            if (File.Exists(exportedFile))
            {
                File.Delete(exportedFile);
            }
        }

        static string[] SplitCsvLineSmart(string line, string separator)
        {
            if (line == null)
            {
                return new string[0];
            }

            int fieldCount = 1;
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (!inQuotes && line.Substring(i).StartsWith(separator))
                {
                    fieldCount++;
                    i += separator.Length - 1;
                }
            }

            string[] fields = new string[fieldCount];
            int idx = 0;
            inQuotes = false;
            StringBuilder current = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (!inQuotes && line.Substring(i).StartsWith(separator))
                {
                    fields[idx++] = current.ToString();
                    current.Clear();
                    i += separator.Length - 1;
                }
                else
                {
                    current.Append(c);
                }
            }

            if (idx < fields.Length)
            {
                fields[idx] = current.ToString();
            }

            return fields;
        }

        static bool TryParseBoolCsv(string raw, out bool result)
        {
            string norm = Normalize(raw).ToLower();
            if (norm == "1" || norm == "true" || norm == "так" || norm == "yes")
            {
                result = true;
                return true;
            }
            if (norm == "0" || norm == "false" || norm == "ні" || norm == "no")
            {
                result = false;
                return true;
            }
            result = false;
            return false;
        }

        static int EnsureModelCodeForImport(
            string modelNameRaw, int modelCodeParsed, bool hasParsedCode,
            int[] dirIds, string[] dirNames, bool[] dirActive, ref int dirCount, ref int nextDirId, int dirCapacity)
        {
            string cleanName = Normalize(modelNameRaw);
            if (LooksLikeName(cleanName))
            {
                for (int i = 0; i < dirCount; i++)
                {
                    if (string.Equals(dirNames[i], cleanName, StringComparison.OrdinalIgnoreCase))
                    {
                        return dirIds[i];
                    }
                }

                if (dirCount < dirCapacity)
                {
                    int newId = hasParsedCode && modelCodeParsed > 0 && FindModelIndexById(dirIds, dirCount, modelCodeParsed) == -1
                        ? modelCodeParsed
                        : nextDirId;
                    dirIds[dirCount] = newId;
                    dirNames[dirCount] = cleanName;
                    dirActive[dirCount] = true;
                    dirCount++;
                    if (newId >= nextDirId)
                    {
                        nextDirId = newId + 1;
                    }
                    return newId;
                }
            }

            if (hasParsedCode && FindModelIndexById(dirIds, dirCount, modelCodeParsed) != -1)
            {
                return modelCodeParsed;
            }

            return -1;
        }

        static bool ImportCsv(
            string currentRole,
            int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int carsCount, ref int nextId, int capacity,
            int[] dirIds, string[] dirNames, bool[] dirActive, ref int dirCount, ref int nextDirId, int dirCapacity)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return false;
            }

            string path = PathTo("records.csv");
            string[] lines;

            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл CSV не знайдено: {path}");
                return false;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Каталог файлу CSV не знайдено: {path}");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав доступу для читання файлу CSV: {path}");
                return false;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл CSV: {e.Message}");
                return false;
            }

            Console.WriteLine("Оберіть режим імпорту:");
            Console.WriteLine("1. Додати прочитане до наявних записів");
            Console.WriteLine("2. Замінити прочитаним усе сховище");
            int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            bool replaceMode = mode == 2;
            Console.WriteLine();

            int startIndex = 0;
            if (lines.Length > 0)
            {
                string[] firstFields = SplitCsvLineSmart(lines[0], CsvSeparator);
                if (firstFields.Length > 0 && !int.TryParse(Normalize(firstFields[0]), out _))
                {
                    startIndex = 1;
                }
            }

            int tempCount = replaceMode ? 0 : carsCount;
            int tempNextId = replaceMode ? 1 : nextId;

            int[] tempIds = new int[capacity];
            string[] tempVins = new string[capacity];
            string[] tempBrands = new string[capacity];
            int[] tempModelCodes = new int[capacity];
            int[] tempYears = new int[capacity];
            int[] tempMileages = new int[capacity];
            string[] tempColors = new string[capacity];
            double[] tempPrices = new double[capacity];
            bool[] tempIsSold = new bool[capacity];

            for (int i = 0; i < tempCount; i++)
            {
                tempIds[i] = ids[i];
                tempVins[i] = vins[i];
                tempBrands[i] = brands[i];
                tempModelCodes[i] = modelCodes[i];
                tempYears[i] = years[i];
                tempMileages[i] = mileages[i];
                tempColors[i] = colors[i];
                tempPrices[i] = prices[i];
                tempIsSold[i] = isSold[i];
            }

            int readDataLines = 0;
            int acceptedCount = 0;
            int rejectedCount = 0;
            int overflowCount = 0;
            int maxId = replaceMode ? 0 : (tempNextId - 1);
            string[] rejectReasons = new string[lines.Length];

            for (int i = startIndex; i < lines.Length; i++)
            {
                string rawLine = lines[i];
                if (rawLine.Trim().Length == 0)
                {
                    continue;
                }

                readDataLines++;
                int lineNumber = i + 1;
                string[] parts = SplitCsvLineSmart(rawLine, CsvSeparator);

                int id;
                string vin;
                string brand;
                int modelCode;
                int year;
                int mileage;
                string color;
                double price;
                bool sold;

                if (parts.Length == 10)
                {
                    if (!int.TryParse(Normalize(parts[0]), out id) || id <= 0)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: «{parts[0]}» не є коректним номером";
                        continue;
                    }

                    vin = Normalize(parts[1]).ToUpper();
                    brand = Normalize(parts[2]);
                    string modelName = Normalize(parts[3]);
                    bool hasCode = int.TryParse(Normalize(parts[4]), out int parsedCode);
                    modelCode = EnsureModelCodeForImport(modelName, parsedCode, hasCode, dirIds, dirNames, dirActive, ref dirCount, ref nextDirId, dirCapacity);

                    if (!LooksLikeVin(vin))
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: некоректний VIN «{parts[1]}»";
                        continue;
                    }
                    if (!LooksLikeName(brand))
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: некоректна марка «{parts[2]}»";
                        continue;
                    }
                    if (modelCode == -1)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: невідома модель «{parts[3]}»";
                        continue;
                    }
                    if (!int.TryParse(Normalize(parts[5]), out year) || year < 1990 || year > 2026)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: рік «{parts[5]}» поза діапазоном 1990..2026";
                        continue;
                    }
                    if (!int.TryParse(Normalize(parts[6]), out mileage) || mileage < 0 || mileage > 1000)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: пробіг «{parts[6]}» поза діапазоном 0..1000";
                        continue;
                    }
                    color = Normalize(parts[7]);
                    if (!LooksLikeName(color))
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: некоректний колір «{parts[7]}»";
                        continue;
                    }
                    if (!double.TryParse(Normalize(parts[8]), NumberStyles.Float, CultureInfo.InvariantCulture, out price) || price < 1 || price > 500)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: ціна «{parts[8]}» не є коректним числом (1..500)";
                        continue;
                    }
                    if (!TryParseBoolCsv(parts[9], out sold))
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: статус «{parts[9]}» не є булевим значенням";
                        continue;
                    }
                }
                else if (parts.Length == 9)
                {
                    if (!int.TryParse(Normalize(parts[0]), out id) || id <= 0)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: «{parts[0]}» не є коректним номером";
                        continue;
                    }
                    vin = Normalize(parts[1]).ToUpper();
                    brand = Normalize(parts[2]);
                    if (!LooksLikeVin(vin))
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: некоректний VIN «{parts[1]}»";
                        continue;
                    }
                    if (!LooksLikeName(brand))
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: некоректна марка «{parts[2]}»";
                        continue;
                    }
                    if (!int.TryParse(Normalize(parts[3]), out modelCode) || FindModelIndexById(dirIds, dirCount, modelCode) == -1)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: код моделі «{parts[3]}» відсутній у довіднику";
                        continue;
                    }
                    if (!int.TryParse(Normalize(parts[4]), out year) || year < 1990 || year > 2026)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: рік «{parts[4]}» поза діапазоном 1990..2026";
                        continue;
                    }
                    if (!int.TryParse(Normalize(parts[5]), out mileage) || mileage < 0 || mileage > 1000)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: пробіг «{parts[5]}» поза діапазоном 0..1000";
                        continue;
                    }
                    color = Normalize(parts[6]);
                    if (!LooksLikeName(color))
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: некоректний колір «{parts[6]}»";
                        continue;
                    }
                    if (!double.TryParse(Normalize(parts[7]), NumberStyles.Float, CultureInfo.InvariantCulture, out price) || price < 1 || price > 500)
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: ціна «{parts[7]}» не є коректним числом (1..500)";
                        continue;
                    }
                    if (!TryParseBoolCsv(parts[8], out sold))
                    {
                        rejectReasons[rejectedCount++] = $"рядок {lineNumber}: статус «{parts[8]}» не є булевим значенням";
                        continue;
                    }
                }
                else
                {
                    rejectReasons[rejectedCount++] = $"рядок {lineNumber}: полів {parts.Length} замість очікуваних";
                    continue;
                }

                if (HasDuplicateVin(tempVins, tempCount, vin))
                {
                    rejectReasons[rejectedCount++] = $"рядок {lineNumber}: дублікат VIN «{vin}»";
                    continue;
                }

                if (tempCount >= capacity)
                {
                    overflowCount++;
                    continue;
                }

                tempIds[tempCount] = id;
                tempVins[tempCount] = vin;
                tempBrands[tempCount] = brand;
                tempModelCodes[tempCount] = modelCode;
                tempYears[tempCount] = year;
                tempMileages[tempCount] = mileage;
                tempColors[tempCount] = color;
                tempPrices[tempCount] = price;
                tempIsSold[tempCount] = sold;
                tempCount++;
                acceptedCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            for (int i = 0; i < tempCount; i++)
            {
                ids[i] = tempIds[i];
                vins[i] = tempVins[i];
                brands[i] = tempBrands[i];
                modelCodes[i] = tempModelCodes[i];
                years[i] = tempYears[i];
                mileages[i] = tempMileages[i];
                colors[i] = tempColors[i];
                prices[i] = tempPrices[i];
                isSold[i] = tempIsSold[i];
            }

            carsCount = tempCount;
            nextId = maxId + 1;

            Console.WriteLine("ЗВІТ ПРО ІМПОРТ З CSV");
            Console.WriteLine($"Режим імпорту: {(replaceMode ? "заміна сховища" : "додавання до наявних")}");
            Console.WriteLine($"Прочитано рядків даних: {readDataLines}");
            Console.WriteLine($"Прийнято: {acceptedCount}");
            Console.WriteLine($"Відкинуто: {rejectedCount}");
            for (int i = 0; i < rejectedCount; i++)
            {
                Console.WriteLine($"  - {rejectReasons[i]}");
            }
            if (overflowCount > 0)
            {
                Console.WriteLine($"Увага: сховище заповнене (місткість {capacity}), {overflowCount} рядків лишилося поза межами.");
            }

            return acceptedCount > 0 || replaceMode;
        }

        static void ExportCsv(
            int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int carsCount, int[] dirIds, string[] dirNames, int dirCount)
        {
            string path = PathTo("records.csv");
            string[] lines = new string[carsCount + 1];

            lines[0] = string.Join(CsvSeparator,
                "Номер", "VIN", "Марка", "Модель", "КодМоделі", "Рік", "Пробіг", "Колір", "Ціна", "Статус");

            for (int i = 0; i < carsCount; i++)
            {
                string modelName = ModelNameById(dirIds, dirNames, dirCount, modelCodes[i]);
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(),
                    Escape(vins[i]),
                    Escape(brands[i]),
                    Escape(modelName),
                    modelCodes[i].ToString(),
                    years[i].ToString(),
                    mileages[i].ToString(),
                    Escape(colors[i]),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    isSold[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів у CSV: {carsCount}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Помилка: каталог для файлу не знайдено ({path}).");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Помилка: немає прав на запис у файл «{path}». Можливо, файл доступний лише для читання.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати CSV-файл: {e.Message}");
                Console.WriteLine("Можливо, файл records.csv відкритий в Excel або іншій програмі.");
            }
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string ModelDirRecordToLine(int id, string name, bool active)
        {
            return id + ";" + name + ";" + (active ? "1" : "0");
        }

        static bool SaveModelDirectory(int[] dirIds, string[] dirNames, bool[] dirActive, int dirCount)
        {
            string path = PathTo("categories.txt");
            string[] lines = new string[dirCount];
            for (int i = 0; i < dirCount; i++)
            {
                lines[i] = ModelDirRecordToLine(dirIds[i], dirNames[i], dirActive[i]);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено позицій довідника: {dirCount} (файл: {path}).");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти довідник моделей: {e.Message}");
                return false;
            }
        }

        static bool LoadModelDirectory(
            int[] dirIds, string[] dirNames, bool[] dirActive,
            ref int dirCount, ref int nextDirId, int capacity)
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл довідника categories.txt не знайдено, використовуємо стандартні позиції.");
                return false;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати categories.txt: {e.Message}");
                return false;
            }

            dirCount = 0;
            int skipped = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }
                if (dirCount == capacity)
                {
                    Console.WriteLine("Досягнуто межі місткості довідника моделей, решту рядків пропущено.");
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                string name = Normalize(parts[1]);
                if (!LooksLikeName(name))
                {
                    skipped++;
                    continue;
                }

                string activeRaw = parts[2].Trim().ToLower();
                bool active;
                if (activeRaw == "1" || activeRaw == "true" || activeRaw == "так")
                {
                    active = true;
                }
                else if (activeRaw == "0" || activeRaw == "false" || activeRaw == "ні")
                {
                    active = false;
                }
                else
                {
                    skipped++;
                    continue;
                }

                dirIds[dirCount] = id;
                dirNames[dirCount] = name;
                dirActive[dirCount] = active;
                dirCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextDirId = maxId + 1;
            Console.WriteLine($"Завантажено позицій довідника: {dirCount} (пропущено некоректних рядків: {skipped}).");
            return true;
        }

        static string UserRecordToLine(int id, string login, int passwordHash, string fullName, string role, bool active)
        {
            return id + ";" + login + ";" + passwordHash + ";" + fullName + ";" + role + ";" + (active ? "1" : "0");
        }

        static bool SaveUsers(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount)
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = UserRecordToLine(userIds[i], logins[i], passwordHashes[i], fullNames[i], roles[i], userActive[i]);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount} (файл: {path}).");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
                return false;
            }
        }

        static bool LoadUsers(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int capacity)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл користувачів users.txt не знайдено, створюємо стандартного адміністратора.");
                return false;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати users.txt: {e.Message}");
                return false;
            }

            userCount = 0;
            int skipped = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }
                if (userCount == capacity)
                {
                    Console.WriteLine("Досягнуто межі місткості масиву користувачів, решту рядків пропущено.");
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                string login = Normalize(parts[1]);
                if (login.Length < 3 || login.Length > 20 || login.Contains(";"))
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[2].Trim(), out int hash))
                {
                    skipped++;
                    continue;
                }

                string fullName = Normalize(parts[3]);
                if (!LooksLikeName(fullName))
                {
                    skipped++;
                    continue;
                }

                string role = Normalize(parts[4]).ToLower();
                if (role != "адміністратор" && role != "користувач")
                {
                    skipped++;
                    continue;
                }

                string activeRaw = parts[5].Trim().ToLower();
                bool active;
                if (activeRaw == "1" || activeRaw == "true" || activeRaw == "так")
                {
                    active = true;
                }
                else if (activeRaw == "0" || activeRaw == "false" || activeRaw == "ні")
                {
                    active = false;
                }
                else
                {
                    skipped++;
                    continue;
                }

                userIds[userCount] = id;
                logins[userCount] = login;
                passwordHashes[userCount] = hash;
                fullNames[userCount] = fullName;
                roles[userCount] = role;
                userActive[userCount] = active;
                userCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount} (пропущено некоректних рядків: {skipped}).");
            return true;
        }

        static void SaveAll(
            int[] dirIds, string[] dirNames, bool[] dirActive, int dirCount,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
            int[] ids, string[] vins, string[] brands, int[] modelCodes, int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold, int carsCount,
            ref bool dirty)
        {
            Console.WriteLine("ЗБЕРЕЖЕННЯ ВСІХ ДАНИХ");
            bool okDir = SaveModelDirectory(dirIds, dirNames, dirActive, dirCount);
            bool okUsers = SaveUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
            bool okCars = SaveRecords(ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, carsCount);
            if (okDir && okUsers && okCars)
            {
                dirty = false;
            }
        }

        static void LoadAll(
            int[] dirIds, string[] dirNames, bool[] dirActive, ref int dirCount, ref int nextDirId, int dirCapacity,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int userCapacity,
            int[] ids, string[] vins, string[] brands, int[] modelCodes, int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold, ref int carsCount, ref int nextId, int carsCapacity,
            ref int currentUserIndex, ref bool dirty)
        {
            Console.WriteLine("ЗАВАНТАЖЕННЯ ВСІХ ДАНИХ");
            if (!LoadModelDirectory(dirIds, dirNames, dirActive, ref dirCount, ref nextDirId, dirCapacity))
            {
                dirCount = 0;
                nextDirId = 1;
                SeedSampleModelCodes(dirIds, dirNames, dirActive, ref dirCount, ref nextDirId, dirCapacity);
            }

            if (!LoadUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, userCapacity))
            {
                userCount = 0;
                nextUserId = 1;
                EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, userCapacity);
            }
            currentUserIndex = -1;

            LoadRecords(ids, vins, brands, modelCodes, years, mileages, colors, prices, isSold, ref carsCount, ref nextId, carsCapacity, dirIds, dirCount);
            dirty = false;
        }

        static string CarRecordToLine(
            int id, string vin, string brand, int modelCode,
            int year, int mileage, string color, double price, bool sold)
        {
            return id + ";"
                + vin + ";"
                + brand + ";"
                + modelCode + ";"
                + year + ";"
                + mileage + ";"
                + color + ";"
                + price.ToString(CultureInfo.InvariantCulture) + ";"
                + (sold ? "1" : "0");
        }

        static bool SaveRecords(
            int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int carsCount)
        {
            string path = PathTo("records.txt");
            string[] lines = new string[carsCount];
            for (int i = 0; i < carsCount; i++)
            {
                lines[i] = CarRecordToLine(
                    ids[i], vins[i], brands[i], modelCodes[i],
                    years[i], mileages[i], colors[i], prices[i], isSold[i]);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів авто: {carsCount} (файл: {path}).");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти записи: {e.Message}");
                return false;
            }
        }

        static bool LoadRecords(
            int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int carsCount, ref int nextId, int capacity,
            int[] dirIds, int dirCount)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл записів records.txt не знайдено, починаємо з порожнього сховища.");
                return false;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати records.txt: {e.Message}");
                return false;
            }

            carsCount = 0;
            int skipped = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }
                if (carsCount == capacity)
                {
                    Console.WriteLine("Досягнуто межі місткості масиву записів, решту рядків пропущено.");
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 9)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                string vin = Normalize(parts[1]).ToUpper();
                string brand = Normalize(parts[2]);
                if (!LooksLikeVin(vin) || !LooksLikeName(brand))
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[3].Trim(), out int modelCode) || FindModelIndexById(dirIds, dirCount, modelCode) == -1)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[4].Trim(), out int year) || year < 1990 || year > 2026)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[5].Trim(), out int mileage) || mileage < 0 || mileage > 1000)
                {
                    skipped++;
                    continue;
                }

                string color = Normalize(parts[6]);
                if (!LooksLikeName(color))
                {
                    skipped++;
                    continue;
                }

                if (!double.TryParse(parts[7].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || price < 1 || price > 500)
                {
                    skipped++;
                    continue;
                }

                string soldRaw = parts[8].Trim().ToLower();
                bool sold;
                if (soldRaw == "1" || soldRaw == "true" || soldRaw == "так")
                {
                    sold = true;
                }
                else if (soldRaw == "0" || soldRaw == "false" || soldRaw == "ні")
                {
                    sold = false;
                }
                else
                {
                    skipped++;
                    continue;
                }

                ids[carsCount] = id;
                vins[carsCount] = vin;
                brands[carsCount] = brand;
                modelCodes[carsCount] = modelCode;
                years[carsCount] = year;
                mileages[carsCount] = mileage;
                colors[carsCount] = color;
                prices[carsCount] = price;
                isSold[carsCount] = sold;
                carsCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextId = maxId + 1;
            Console.WriteLine($"Завантажено записів авто: {carsCount} (пропущено некоректних рядків: {skipped}).");
            return true;
        }

        static void RunPersistenceSelfTest(string currentRole)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return;
            }

            Console.WriteLine("САМОПЕРЕВІРКА ЗБЕРЕЖЕННЯ Й ЗАВАНТАЖЕННЯ (ЛР 15)");
            string carLine = CarRecordToLine(1, "WBA3A5C51DF102938", "BMW", 1, 2021, 45, "Чорний", 34.50, true);
            string dirLine = ModelDirRecordToLine(1, "Седан", true);
            string userLine = UserRecordToLine(1, "admin", PasswordHash("admin123"), "Адміністратор Системи", "адміністратор", true);

            Console.WriteLine($"1. Шлях до records.txt: {PathTo("records.txt")}");
            Console.WriteLine($"2. Рядок авто (9 полів): {carLine}");
            Console.WriteLine($"3. Рядок довідника (3 поля): {dirLine}");
            Console.WriteLine($"4. Рядок користувача (6 полів): {userLine}");
        }

        static bool ChangePassword(string[] logins, int[] passwordHashes, int currentUserIndex)
        {
            if (currentUserIndex < 0)
            {
                Console.WriteLine("Помилка: користувач не авторизований.");
                return false;
            }

            Console.WriteLine($"ЗМІНА ПАРОЛЯ (Користувач: {logins[currentUserIndex]})");
            string currentPassword = ReadPassword("Введіть поточний пароль: ");
            if (PasswordHash(currentPassword) != passwordHashes[currentUserIndex])
            {
                Console.WriteLine("Помилка: поточний пароль неправильний. Пароль не змінено.");
                return false;
            }

            string newPassword = ReadPassword("Введіть новий пароль (мінімум 4 символи): ");
            if (newPassword.Length < 4)
            {
                Console.WriteLine("Помилка: новий пароль закороткий (потрібно щонайменше 4 символи).");
                return false;
            }

            string confirmPassword = ReadPassword("Повторіть новий пароль: ");
            if (newPassword != confirmPassword)
            {
                Console.WriteLine("Помилка: введені нові паролі не збігаються. Пароль не змінено.");
                return false;
            }

            passwordHashes[currentUserIndex] = PasswordHash(newPassword);
            Console.WriteLine("Пароль успішно оновлено (збережено новий відбиток).");
            return true;
        }

        static bool IsAdminRole(string role)
        {
            return string.Equals(role, "адміністратор", StringComparison.OrdinalIgnoreCase);
        }

        static bool EnsureAdminRole(string role)
        {
            if (IsAdminRole(role))
            {
                return true;
            }

            Console.WriteLine("Відмова в доступі: ця дія дозволена лише користувачам із роллю «адміністратор».");
            return false;
        }

        static void RunCharacterCodesExperiment()
        {
            Console.WriteLine("ДОСЛІД: КОДИ СИМВОЛІВ (UNICODE) ТА БАЙТИ В UTF-8");
            Console.Write("Введіть рядок для аналізу (наприклад, латиницю, кирилицю, цифри або емодзі): ");
            string text = Console.ReadLine() ?? "";

            if (text.Length == 0)
            {
                Console.WriteLine("Рядок порожній: 0 символів, 0 байтів.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"№",3} | {"Символ",-8} | {"Код Unicode",12} | {"Hex",8} | {"Байтів UTF-8",12}");
            Console.WriteLine(new string('-', 53));

            int itemNumber = 1;
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    string pair = text.Substring(i, 2);
                    int codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                    int bytesCount = Encoding.UTF8.GetByteCount(pair);
                    Console.WriteLine($"{itemNumber,3} | {pair,-8} | {codePoint,12} | {$"U+{codePoint:X4}",8} | {bytesCount,12}");
                    i++;
                    itemNumber++;
                }
                else
                {
                    char c = text[i];
                    int code = (int)c;
                    string display = c == ' ' ? "[пробіл]" : c.ToString();
                    int bytesCount = Encoding.UTF8.GetByteCount(c.ToString());
                    Console.WriteLine($"{itemNumber,3} | {display,-8} | {code,12} | {$"U+{code:X4}",8} | {bytesCount,12}");
                    itemNumber++;
                }
            }

            Console.WriteLine(new string('-', 53));
            int totalChars = text.Length;
            int totalBytes = Encoding.UTF8.GetByteCount(text);
            Console.WriteLine($"Підсумок: довжина у символах (char) = {totalChars}, розмір у UTF-8 = {totalBytes} байт(ів).");
        }

        static void ShowAuthMenu()
        {
            Console.WriteLine("АВТОСАЛОН — АВТОРИЗАЦІЯ");
            Console.WriteLine("1. Увійти");
            Console.WriteLine("2. Зареєструватися");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть дію: ");
        }

        static bool Register(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int capacity)
        {
            if (userCount >= capacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            Console.WriteLine("РЕЄСТРАЦІЯ НОВОГО КОРИСТУВАЧА");
            string login = ReadLoginField("Логін (3..20 символів, латиниця/цифри/підкреслення): ", 3, 20);
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (мінімум 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий. Потрібно щонайменше 4 символи.");
                return false;
            }

            string fullName = ReadNameField("Прізвище та ім'я (2..40 символів): ", 2, 40);

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;

            Console.WriteLine($"Користувача «{login}» створено з роллю «користувач». Тепер ви можете увійти.");
            return true;
        }

        static int Login(
            string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount)
        {
            Console.WriteLine("ВХІД У СИСТЕМУ");
            string login = ReadText("Логін: ");
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
                    && passwordHashes[i] == hash
                    && userActive[i])
                {
                    Console.WriteLine($"Вітаємо, {fullNames[i]}! Роль: {roles[i]}.");
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static string ReadLoginField(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine());
                if (normalized.Length < minLength || normalized.Length > maxLength)
                {
                    Console.WriteLine($"Помилка! Довжина логіна має бути від {minLength} до {maxLength} символів.");
                    continue;
                }

                bool valid = true;
                for (int i = 0; i < normalized.Length; i++)
                {
                    char c = normalized[i];
                    if (!char.IsLetterOrDigit(c) && c != '_' && c != '-' && c != '.')
                    {
                        valid = false;
                        break;
                    }
                }

                if (!valid)
                {
                    Console.WriteLine("Помилка! У логіні дозволені лише літери, цифри, крапка, дефіс і підкреслення.");
                    continue;
                }

                return normalized;
            }
        }

        static int PasswordHash(string password)
        {
            if (password == null)
            {
                return 0;
            }

            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                password += key.KeyChar;
                Console.Write("*");
            }
        }

        static void EnsureDefaultAdmin(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int capacity)
        {
            if (userCount > 0 || capacity <= 0)
            {
                return;
            }

            userIds[userCount] = nextUserId;
            logins[userCount] = "admin";
            passwordHashes[userCount] = PasswordHash("admin123");
            fullNames[userCount] = "Адміністратор Системи";
            roles[userCount] = "адміністратор";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;
        }

        static string Normalize(string input)
        {
            if (input == null)
            {
                return "";
            }

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        static string Fit(string value, int width)
        {
            if (width <= 0)
            {
                return "";
            }

            string safe = value ?? "";
            if (safe.Length <= width)
            {
                return safe.PadRight(width);
            }

            if (width == 1)
            {
                return "…";
            }

            return safe.Substring(0, width - 1) + "…";
        }

        static bool LooksLikeName(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Contains(";"))
            {
                return false;
            }

            int lettersCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    lettersCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'')
                {
                    return false;
                }
            }

            return lettersCount >= 2;
        }

        static bool LooksLikeVin(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 5 || value.Length > 25 || value.Contains(";"))
            {
                return false;
            }

            int lettersOrDigits = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetterOrDigit(c))
                {
                    lettersOrDigits++;
                }
                else if (c != '-')
                {
                    return false;
                }
            }

            return lettersOrDigits >= 5;
        }

        static bool IsFieldMatch(string fieldValue, string query, bool startsWithOnly)
        {
            if (string.IsNullOrEmpty(fieldValue) || string.IsNullOrEmpty(query))
            {
                return false;
            }

            if (startsWithOnly)
            {
                return fieldValue.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }

            return fieldValue.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static bool HasDuplicateVin(string[] vins, int count, string candidateVin, int excludeIndex = -1)
        {
            for (int i = 0; i < count; i++)
            {
                if (i == excludeIndex)
                {
                    continue;
                }
                if (string.Equals(vins[i], candidateVin, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        static bool HasDuplicateCarSignature(
            string[] brands, int[] modelCodes, int[] years, int count,
            string candidateBrand, int candidateModelCode, int candidateYear, int excludeIndex = -1)
        {
            for (int i = 0; i < count; i++)
            {
                if (i == excludeIndex)
                {
                    continue;
                }
                if (string.Equals(brands[i], candidateBrand, StringComparison.OrdinalIgnoreCase)
                    && modelCodes[i] == candidateModelCode
                    && years[i] == candidateYear)
                {
                    return true;
                }
            }
            return false;
        }

        static void RunSelfTest(string currentRole)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return;
            }

            Console.WriteLine("САМОПЕРЕВІРКА (ЛР 13 ТА ЛР 14)");

            string rawBrand = "  bmw   m3   coupe  ";
            string normalizedBrand = Normalize(rawBrand);
            Console.WriteLine($"1. Normalize(\"{rawBrand}\") -> \"{normalizedBrand}\"");

            string longName = "Mercedes-Benz AMG GT";
            string fitted = Fit(longName, 12);
            Console.WriteLine($"2. Fit(\"{longName}\", 12) -> \"{fitted}\" (довжина: {fitted.Length})");

            int h1 = PasswordHash("pass123");
            int h2 = PasswordHash("pass123");
            int h3 = PasswordHash("123pass");
            Console.WriteLine($"3. Відбитки паролів: \"pass123\" = {h1}, повторно = {h2}, \"123pass\" = {h3}");

            string cyrWord = "Привіт";
            Console.WriteLine($"4. «{cyrWord}»: символів = {cyrWord.Length}, байтів UTF-8 = {Encoding.UTF8.GetByteCount(cyrWord)}");
        }

        static void ShowMenu(string currentUserName, string currentRole, bool dirty)
        {
            bool isAdmin = IsAdminRole(currentRole);
            string dirtyStatus = dirty ? "є незбережені зміни" : "збережено";
            Console.WriteLine($"АВТОСАЛОН (Користувач: {currentUserName} | Роль: {currentRole} | {dirtyStatus})");
            Console.WriteLine("1. Показати всі автомобілі");
            if (isAdmin)
            {
                Console.WriteLine("2. Додати новий автомобіль");
            }
            Console.WriteLine("3. Пошук авто за текстовими полями (режим збігу)");
            Console.WriteLine("4. Знайти авто за діапазоном ціни");
            if (isAdmin)
            {
                Console.WriteLine("5. Змінити запис за номером");
                Console.WriteLine("6. Видалити запис за номером");
            }
            Console.WriteLine("7. Підсумки (один прохід)");
            if (isAdmin)
            {
                Console.WriteLine("8. Заповнити базу тестовими даними");
            }
            Console.WriteLine("9. Про програму");
            Console.WriteLine("10. Таблиця вартості авто залежно від пробігу");
            Console.WriteLine("11. Зведена таблиця наявності та продажу машин");
            if (isAdmin)
            {
                Console.WriteLine("12. Додати ціну автомобіля до бази");
            }
            Console.WriteLine("13. Показати список цін автомобілів");
            if (isAdmin)
            {
                Console.WriteLine("14. Видалити ціну за номером");
            }
            Console.WriteLine("15. Показати статистику та найдорожче авто");
            Console.WriteLine("16. Дослід: передавання за значенням та посиланням");
            Console.WriteLine("17. Довідник моделей (перегляд)");
            if (isAdmin)
            {
                Console.WriteLine("18. Додати позицію до довідника моделей");
                Console.WriteLine("19. Увімкнути/вимкнути позицію довідника");
            }
            Console.WriteLine("20. Зведена таблиця (модель × статус продажу)");
            if (isAdmin)
            {
                Console.WriteLine("21. Самоперевірка функцій (ЛР 13–14)");
            }
            Console.WriteLine("22. Вийти з облікового запису");
            Console.WriteLine("23. Дослід: коди символів (Unicode) та байти в UTF-8");
            Console.WriteLine("24. Змінити пароль");
            Console.WriteLine("25. Зберегти записи у файл (records.txt)");
            Console.WriteLine("26. Завантажити записи з файлу (records.txt)");
            Console.WriteLine("27. Зберегти всі дані (довідник, авто, користувачі)");
            Console.WriteLine("28. Завантажити всі дані з файлів");
            if (isAdmin)
            {
                Console.WriteLine("29. Самоперевірка збереження й завантаження (ЛР 15)");
            }
            Console.WriteLine("30. Експорт записів у CSV (records.csv)");
            if (isAdmin)
            {
                Console.WriteLine("31. Імпорт записів із CSV (records.csv)");
                Console.WriteLine("32. Самоперевірка експорту та імпорту CSV");
            }
            Console.WriteLine("0. Вихід із програми");
            Console.Write("Оберіть пункт меню: ");
        }

        static int FindModelIndexById(int[] dirIds, int dirCount, int id)
        {
            for (int i = 0; i < dirCount; i++)
            {
                if (dirIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static double[,] BuildModelStatusGrid(
            int[] modelCodes, double[] prices, bool[] isSold, int carsCount,
            int[] dirIds, int dirCount, bool sumPricesMode)
        {
            double[,] grid = new double[dirCount, 2];

            for (int k = 0; k < carsCount; k++)
            {
                int row = FindModelIndexById(dirIds, dirCount, modelCodes[k]);
                int col = isSold[k] ? 1 : 0;
                if (row >= 0)
                {
                    if (sumPricesMode)
                    {
                        grid[row, col] += prices[k];
                    }
                    else
                    {
                        grid[row, col] += 1;
                    }
                }
            }

            return grid;
        }

        static void PrintModelStatusGrid(double[,] grid, string[] dirNames, bool sumPricesMode)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            string title = sumPricesMode
                ? "ЗВЕДЕНА ТАБЛИЦЯ: СУМА ЦІН АВТО ЗА МОДЕЛЯМИ ТА СТАТУСОМ (ТИС. $)"
                : "ЗВЕДЕНА ТАБЛИЦЯ: КІЛЬКІСТЬ АВТО ЗА МОДЕЛЯМИ ТА СТАТУСОМ (ШТ.)";

            Console.WriteLine(title);
            Console.WriteLine($"{"Модель",-16} | {"В наявності",14} | {"Продано",14} | {"Разом",14}");
            Console.WriteLine(new string('-', 67));

            double[] colTotals = new double[cols];
            double sumOfRowTotals = 0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                Console.Write($"{Fit(dirNames[i], 16)} |");
                for (int j = 0; j < cols; j++)
                {
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                    if (sumPricesMode)
                    {
                        Console.Write($" {grid[i, j],13:F2} |");
                    }
                    else
                    {
                        Console.Write($" {(int)grid[i, j],13} |");
                    }
                }

                sumOfRowTotals += rowTotal;
                if (sumPricesMode)
                {
                    Console.WriteLine($" {rowTotal,13:F2}");
                }
                else
                {
                    Console.WriteLine($" {(int)rowTotal,13}");
                }
            }

            Console.WriteLine(new string('-', 67));
            Console.Write($"{"Разом",-16} |");
            double sumOfColTotals = 0;
            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                if (sumPricesMode)
                {
                    Console.Write($" {colTotals[j],13:F2} |");
                }
                else
                {
                    Console.Write($" {(int)colTotals[j],13} |");
                }
            }

            if (sumPricesMode)
            {
                Console.WriteLine($" {sumOfRowTotals,13:F2}");
                Console.WriteLine($"\nПеревірка підсумків: сума рядків = {sumOfRowTotals:F2} тис. $, сума стовпців = {sumOfColTotals:F2} тис. $ — збіглися.");
            }
            else
            {
                Console.WriteLine($" {(int)sumOfRowTotals,13}");
                Console.WriteLine($"\nПеревірка підсумків: сума рядків = {(int)sumOfRowTotals} шт., сума стовпців = {(int)sumOfColTotals} шт. — збіглися.");
            }
        }

        static void ShowSummaryPivotTable(
            int[] modelCodes, double[] prices, bool[] isSold, int carsCount,
            int[] dirIds, string[] dirNames, int dirCount)
        {
            if (dirCount == 0)
            {
                Console.WriteLine("Довідник моделей порожній. Неможливо побудувати зведену таблицю.");
                return;
            }
            if (carsCount == 0)
            {
                Console.WriteLine("Сховище автомобілів порожнє. Немає записів для зведення.");
                return;
            }

            Console.WriteLine("Оберіть режим зведеної таблиці:");
            Console.WriteLine("1. Кількість автомобілів (шт.)");
            Console.WriteLine("2. Сумарна вартість автомобілів (тис. $)");
            int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            bool sumPricesMode = mode == 2;
            Console.WriteLine();

            double[,] grid = BuildModelStatusGrid(modelCodes, prices, isSold, carsCount, dirIds, dirCount, sumPricesMode);
            PrintModelStatusGrid(grid, dirNames, sumPricesMode);
        }

        static void SeedSampleModelCodes(
            int[] dirIds, string[] dirNames, bool[] dirActive,
            ref int dirCount, ref int nextDirId, int capacity)
        {
            string[] names = { "Седан", "Кросовер", "Універсал", "Хетчбек", "Купе", "Електрокар" };
            for (int i = 0; i < names.Length && dirCount < capacity; i++)
            {
                dirIds[dirCount] = nextDirId;
                dirNames[dirCount] = names[i];
                dirActive[dirCount] = true;
                dirCount++;
                nextDirId++;
            }
        }

        static string ModelNameById(int[] dirIds, string[] dirNames, int dirCount, int id)
        {
            for (int i = 0; i < dirCount; i++)
            {
                if (dirIds[i] == id)
                {
                    return dirNames[i];
                }
            }
            return "(невідома)";
        }

        static int FindActiveModelIndexById(int[] dirIds, bool[] dirActive, int dirCount, int id)
        {
            for (int i = 0; i < dirCount; i++)
            {
                if (dirIds[i] == id && dirActive[i])
                {
                    return i;
                }
            }
            return -1;
        }

        static void ShowModelDirectory(int[] dirIds, string[] dirNames, bool[] dirActive, int dirCount)
        {
            if (dirCount == 0)
            {
                Console.WriteLine("Довідник моделей порожній.");
                return;
            }

            Console.WriteLine("ДОВІДНИК МОДЕЛЕЙ АВТОМОБІЛІВ");
            Console.WriteLine($"{"Код",5} | {"Назва",-20} | {"Статус",10}");
            Console.WriteLine(new string('-', 41));
            for (int i = 0; i < dirCount; i++)
            {
                string status = dirActive[i] ? "активна" : "вимкнена";
                Console.WriteLine($"{dirIds[i],5} | {Fit(dirNames[i], 20)} | {status,10}");
            }
        }

        static bool AddModelToDirectory(
            string currentRole, int[] dirIds, string[] dirNames, bool[] dirActive,
            ref int dirCount, ref int nextDirId, int capacity)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return false;
            }

            if (dirCount == capacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return false;
            }

            string name = ReadNameField("Назва позиції довідника (2..60 символів, літери/пробіли/дефіс/апостроф): ", 2, 60);
            for (int i = 0; i < dirCount; i++)
            {
                if (string.Equals(dirNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Позиція з такою назвою вже існує у довіднику.");
                    return false;
                }
            }

            dirIds[dirCount] = nextDirId;
            dirNames[dirCount] = name;
            dirActive[dirCount] = true;
            dirCount++;
            nextDirId++;

            Console.WriteLine($"Додано позицію №{dirIds[dirCount - 1]}: \"{name}\".");
            return true;
        }

        static bool ToggleModelActive(string currentRole, int[] dirIds, string[] dirNames, bool[] dirActive, int dirCount)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return false;
            }

            if (dirCount == 0)
            {
                Console.WriteLine("Довідник моделей порожній.");
                return false;
            }

            ShowModelDirectory(dirIds, dirNames, dirActive, dirCount);
            int id = ReadInt("Введіть код позиції для зміни статусу: ", 1, int.MaxValue);

            int foundIndex = -1;
            for (int i = 0; i < dirCount; i++)
            {
                if (dirIds[i] == id)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex == -1)
            {
                Console.WriteLine($"Позиції з кодом {id} у довіднику немає.");
                return false;
            }

            dirActive[foundIndex] = !dirActive[foundIndex];
            string newState = dirActive[foundIndex] ? "активна" : "вимкнена";
            Console.WriteLine($"Позицію \"{dirNames[foundIndex]}\" (код {id}) переведено у статус: {newState}.");
            return true;
        }

        static int SelectActiveModelCode(int[] dirIds, string[] dirNames, bool[] dirActive, int dirCount)
        {
            int activeCount = 0;
            Console.WriteLine("Доступні активні позиції довідника моделей:");
            for (int i = 0; i < dirCount; i++)
            {
                if (dirActive[i])
                {
                    Console.WriteLine($"  {dirIds[i]} — {dirNames[i]}");
                    activeCount++;
                }
            }

            if (activeCount == 0)
            {
                Console.WriteLine("Увага: немає жодної активної позиції у довіднику. Використано код 0.");
                return 0;
            }

            while (true)
            {
                int chosenId = ReadInt("Оберіть код моделі зі списку: ", 1, int.MaxValue);
                if (FindActiveModelIndexById(dirIds, dirActive, dirCount, chosenId) != -1)
                {
                    return chosenId;
                }
                Console.WriteLine("Помилка! Оберіть код із переліку активних позицій вище.");
            }
        }

        static int ReadOptionalActiveModelCode(string prompt, int currentCode, int[] dirIds, string[] dirNames, bool[] dirActive, int dirCount)
        {
            string currentName = ModelNameById(dirIds, dirNames, dirCount, currentCode);
            while (true)
            {
                Console.Write($"{prompt} [{currentCode} — {currentName}]: ");
                string input = Console.ReadLine();
                string normalized = Normalize(input);
                if (normalized.Length == 0)
                {
                    return currentCode;
                }
                if (int.TryParse(normalized, out int chosenId) && FindActiveModelIndexById(dirIds, dirActive, dirCount, chosenId) != -1)
                {
                    return chosenId;
                }
                Console.WriteLine("Помилка! Введіть код активної позиції довідника або натисніть Enter.");
            }
        }

        static void CalculateSinglePassTotals(
            int[] ids, double[] prices, bool[] isSold, int count,
            out int recordsCount,
            out int soldCount,
            out double soldTotalPrice,
            out double maxPrice,
            out int maxId,
            out double minPrice,
            out int minId,
            out double avgPrice)
        {
            recordsCount = count;
            soldCount = 0;
            soldTotalPrice = 0;
            maxPrice = 0;
            maxId = 0;
            minPrice = 0;
            minId = 0;
            avgPrice = 0;

            if (count <= 0)
            {
                return;
            }

            double sum = prices[0];
            maxPrice = prices[0];
            maxId = ids[0];
            minPrice = prices[0];
            minId = ids[0];

            if (isSold[0])
            {
                soldCount++;
                soldTotalPrice += prices[0];
            }

            for (int i = 1; i < count; i++)
            {
                sum += prices[i];

                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxId = ids[i];
                }

                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                    minId = ids[i];
                }

                if (isSold[i])
                {
                    soldCount++;
                    soldTotalPrice += prices[i];
                }
            }

            avgPrice = sum / count;
        }

        static void ShowSinglePassSummary(int[] ids, double[] prices, bool[] isSold, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculateSinglePassTotals(
                ids, prices, isSold, count,
                out int recordsCount,
                out int soldCount,
                out double soldTotalPrice,
                out double maxPrice,
                out int maxId,
                out double minPrice,
                out int minId,
                out double avgPrice);

            Console.WriteLine("ПІДСУМКИ ЗА АВТОМОБІЛЯМИ (ОДИН ПРОХІД)");
            Console.WriteLine($"Кількість записів: {recordsCount}");
            Console.WriteLine($"Кількість проданих авто: {soldCount} шт.");
            Console.WriteLine($"Кількість авто в наявності: {recordsCount - soldCount} шт.");
            Console.WriteLine($"Сума проданих авто: {soldTotalPrice:F2} тис. $");
            Console.WriteLine($"Найдорожче авто: №{maxId} — {maxPrice:F2} тис. $");
            Console.WriteLine($"Найдешевше авто: №{minId} — {minPrice:F2} тис. $");
            Console.WriteLine($"Середня ціна авто: {avgPrice:F2} тис. $");
        }

        static bool DeleteCarById(
            string currentRole, int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return false;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return false;
            }

            int id = ReadInt("Номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return false;
            }

            Console.Write($"Справді видалити запис №{id} ({brands[index]}, {vins[index]})? (так/ні): ");
            string confirm = Normalize(Console.ReadLine()).ToLower();
            if (confirm != "так")
            {
                Console.WriteLine("Скасовано.");
                return false;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                vins[i] = vins[i + 1];
                brands[i] = brands[i + 1];
                modelCodes[i] = modelCodes[i + 1];
                years[i] = years[i + 1];
                mileages[i] = mileages[i + 1];
                colors[i] = colors[i + 1];
                prices[i] = prices[i + 1];
                isSold[i] = isSold[i + 1];
            }

            count--;
            Console.WriteLine($"Запис №{id} видалено. Лишилося записів: {count}.");
            return true;
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static string ReadOptionalNameField(string prompt, string currentValue, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string normalized = Normalize(Console.ReadLine());
                if (normalized.Length == 0)
                {
                    return currentValue;
                }
                if (normalized.Contains(";"))
                {
                    Console.WriteLine("Помилка! Символ «;» заборонений.");
                    continue;
                }
                if (normalized.Length < minLength)
                {
                    Console.WriteLine($"Помилка! Треба щонайменше {minLength} символи.");
                    continue;
                }
                if (normalized.Length > maxLength)
                {
                    Console.WriteLine($"Помилка! Не більше {maxLength} символів.");
                    continue;
                }
                if (!LooksLikeName(normalized))
                {
                    Console.WriteLine("Помилка! Дозволено лише літери, пробіли, дефіс і апостроф (щонайменше 2 літери).");
                    continue;
                }
                return normalized;
            }
        }

        static string ReadOptionalVinField(string prompt, string currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string normalized = Normalize(Console.ReadLine()).ToUpper();
                if (normalized.Length == 0)
                {
                    return currentValue;
                }
                if (!LooksLikeVin(normalized))
                {
                    Console.WriteLine("Помилка! VIN-код має містити від 5 до 25 літер, цифр або дефісів.");
                    continue;
                }
                return normalized;
            }
        }

        static int ReadOptionalInt(string prompt, int currentValue, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string input = Normalize(Console.ReadLine());
                if (input.Length == 0)
                {
                    return currentValue;
                }
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка! Введіть ціле число від {min} до {max} або натисніть Enter.");
            }
        }

        static double ReadOptionalDouble(string prompt, double currentValue, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue:F2}]: ");
                string input = Normalize(Console.ReadLine());
                if (input.Length == 0)
                {
                    return currentValue;
                }
                if (double.TryParse(input, out double value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка! Введіть число від {min} до {max} або натисніть Enter.");
            }
        }

        static bool ReadOptionalBool(string prompt, bool currentValue)
        {
            string currentLabel = currentValue ? "так" : "ні";
            while (true)
            {
                Console.Write($"{prompt} [{currentLabel}]: ");
                string normalized = Normalize(Console.ReadLine()).ToLower();
                if (normalized.Length == 0)
                {
                    return currentValue;
                }
                if (normalized == "так" || normalized == "yes" || normalized == "1")
                {
                    return true;
                }
                if (normalized == "ні" || normalized == "no" || normalized == "0")
                {
                    return false;
                }
                Console.WriteLine("Помилка! Введіть «так» або «ні» або натисніть Enter.");
            }
        }

        static bool EditCarById(
            string currentRole, int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] dirIds, string[] dirNames, bool[] dirActive, int dirCount)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return false;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return false;
            }

            int id = ReadInt("Введіть номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return false;
            }

            Console.WriteLine($"РЕДАГУВАННЯ ЗАПИСУ №{ids[index]} (Enter — залишити поточне значення):");
            string newVin = ReadOptionalVinField("VIN-код", vins[index]);
            if (HasDuplicateVin(vins, count, newVin, index))
            {
                Console.WriteLine($"Помилка! Автомобіль із VIN-кодом «{newVin}» уже є в базі. Зміни скасовано.");
                return false;
            }

            string newBrand = ReadOptionalNameField("Марка (2..50 символів)", brands[index], 2, 50);
            int newModelCode = ReadOptionalActiveModelCode("Код моделі", modelCodes[index], dirIds, dirNames, dirActive, dirCount);
            int newYear = ReadOptionalInt("Рік випуску (1990..2026)", years[index], 1990, 2026);
            if (HasDuplicateCarSignature(brands, modelCodes, years, count, newBrand, newModelCode, newYear, index))
            {
                Console.WriteLine("Помилка! Дублікат за комбінацією (Марка + Модель + Рік) уже існує. Зміни скасовано.");
                return false;
            }

            vins[index] = newVin;
            brands[index] = newBrand;
            modelCodes[index] = newModelCode;
            years[index] = newYear;
            mileages[index] = ReadOptionalInt("Пробіг, тис. км (0..1000)", mileages[index], 0, 1000);
            colors[index] = ReadOptionalNameField("Колір (2..50 символів)", colors[index], 2, 50);
            prices[index] = ReadOptionalDouble("Ціна, тис. $ (1..500)", prices[index], 1, 500);
            isSold[index] = ReadOptionalBool("Продано (так/ні)", isSold[index]);

            Console.WriteLine($"Запис №{ids[index]} оновлено.");
            return true;
        }

        static void PrintCarsTableHeader()
        {
            Console.WriteLine($"{"№",4} | {"VIN",-18} | {"Марка",-12} | {"Модель",-12} | {"Рік",5} | {"Пробіг",7} | {"Колір",-11} | {"Ціна,$",8} | {"Продано",7}");
            Console.WriteLine(new string('-', 104));
        }

        static void PrintCarRow(int id, string vin, string brand, int modelCode, int year, int mileage, string color, double price, bool sold, int[] dirIds, string[] dirNames, int dirCount)
        {
            string soldMark = sold ? "так" : "ні";
            string modelLabel = ModelNameById(dirIds, dirNames, dirCount, modelCode);
            Console.WriteLine($"{id,4} | {Fit(vin, 18)} | {Fit(brand, 12)} | {Fit(modelLabel, 12)} | {year,5} | {mileage,7} | {Fit(color, 11)} | {price,8:F2} | {soldMark,7}");
        }

        static void SearchByBrandSubstring(
            int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] dirIds, string[] dirNames, int dirCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            Console.WriteLine("Режим пошуку:");
            Console.WriteLine("1. Будь-де в рядку");
            Console.WriteLine("2. Тільки з початку значення");
            int mode = ReadInt("Оберіть режим (1 або 2): ", 1, 2);
            bool startsWithOnly = mode == 2;

            Console.Write("Введіть пошуковий запит: ");
            string query = Normalize(Console.ReadLine());
            if (query.Length == 0)
            {
                Console.WriteLine("Нічого шукати: запит порожній.");
                return;
            }

            int matches = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                string modelLabel = ModelNameById(dirIds, dirNames, dirCount, modelCodes[i]);
                string matchedFields = "";

                if (IsFieldMatch(vins[i], query, startsWithOnly))
                {
                    matchedFields += (matchedFields.Length > 0 ? ", " : "") + "VIN";
                }
                if (IsFieldMatch(brands[i], query, startsWithOnly))
                {
                    matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Марка";
                }
                if (IsFieldMatch(modelLabel, query, startsWithOnly))
                {
                    matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Модель";
                }
                if (IsFieldMatch(colors[i], query, startsWithOnly))
                {
                    matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Колір";
                }

                if (matchedFields.Length > 0)
                {
                    if (!headerPrinted)
                    {
                        string modeTitle = startsWithOnly ? "З ПОЧАТКУ РЯДКА" : "БУДЬ-ДЕ В РЯДКУ";
                        Console.WriteLine($"РЕЗУЛЬТАТИ ПОШУКУ ЗА ТЕКСТОВИМИ ПОЛЯМИ ({modeTitle})");
                        PrintCarsTableHeader();
                        headerPrinted = true;
                    }
                    PrintCarRow(ids[i], vins[i], brands[i], modelCodes[i], years[i], mileages[i], colors[i], prices[i], isSold[i], dirIds, dirNames, dirCount);
                    Console.WriteLine($"      Збіг у полях: {matchedFields}");
                    matches++;
                }
            }

            if (matches == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 104));
                Console.WriteLine($"Знайдено записів: {matches}.");
            }
        }

        static void SearchByPriceRange(
            int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] dirIds, string[] dirNames, int dirCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            double from = ReadDouble("Нижня межа ціни (тис. $, від 1 до 500): ", 1, 500);
            double to = ReadDouble("Верхня межа ціни (тис. $, від 1 до 500): ", 1, 500);

            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                return;
            }

            int matches = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (!headerPrinted)
                    {
                        Console.WriteLine($"АВТОМОБІЛІ З ЦІНОЮ ВІД {from:F2} ДО {to:F2} ТИС. $");
                        PrintCarsTableHeader();
                        headerPrinted = true;
                    }
                    PrintCarRow(ids[i], vins[i], brands[i], modelCodes[i], years[i], mileages[i], colors[i], prices[i], isSold[i], dirIds, dirNames, dirCount);
                    matches++;
                }
            }

            if (matches == 0)
            {
                Console.WriteLine($"Автомобілів у діапазоні цін [{from:F2}..{to:F2}] не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 104));
                Console.WriteLine($"Знайдено записів: {matches}.");
            }
        }

        static double CalculateAveragePrice(double[] prices, int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            double sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
            }

            return sum / count;
        }

        static int CountSoldCars(bool[] isSold, int count)
        {
            int soldCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (isSold[i])
                {
                    soldCount++;
                }
            }
            return soldCount;
        }

        static void PrintCarsTable(
            int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] dirIds, string[] dirNames, int dirCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("КАТАЛОГ АВТОМОБІЛІВ АВТОСАЛОНУ");
            PrintCarsTableHeader();

            for (int i = 0; i < count; i++)
            {
                PrintCarRow(ids[i], vins[i], brands[i], modelCodes[i], years[i], mileages[i], colors[i], prices[i], isSold[i], dirIds, dirNames, dirCount);
            }

            Console.WriteLine(new string('-', 104));

            double averagePrice = CalculateAveragePrice(prices, count);
            int soldCars = CountSoldCars(isSold, count);

            Console.WriteLine($"Записів: {count}.");
            Console.WriteLine($"Середня ціна автомобіля: {averagePrice:F2} тис. $");
            Console.WriteLine($"Кількість проданих авто: {soldCars} шт.");
        }

        static bool AddCar(
            string currentRole, int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity,
            int[] dirIds, string[] dirNames, bool[] dirActive, int dirCount)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return false;
            }

            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return false;
            }

            Console.WriteLine("ДОДАВАННЯ НОВОГО АВТОМОБІЛЯ");
            string vin = ReadVinField("VIN-код (наприклад, WBA123456789): ");
            if (HasDuplicateVin(vins, count, vin))
            {
                Console.WriteLine($"Помилка! Автомобіль із VIN-кодом «{vin}» уже зареєстрований у базі.");
                return false;
            }

            string brand = ReadNameField("Марка авто (2..50 символів, наприклад, BMW, Toyota): ", 2, 50);
            int modelCode = SelectActiveModelCode(dirIds, dirNames, dirActive, dirCount);
            int year = ReadInt("Рік випуску (від 1990 до 2026): ", 1990, 2026);
            if (HasDuplicateCarSignature(brands, modelCodes, years, count, brand, modelCode, year))
            {
                Console.WriteLine("Помилка! Дублікат за комбінацією (Марка + Модель + Рік) уже є в базі.");
                return false;
            }

            int mileage = ReadInt("Пробіг у тис. км (від 0 до 1000): ", 0, 1000);
            string color = ReadNameField("Колір кузова (2..50 символів): ", 2, 50);
            double price = ReadDouble("Ціна в тис. $ (від 1 до 500): ", 1, 500);
            bool sold = ReadBool("Чи проданий автомобіль? (так/ні): ");

            ids[count] = nextId;
            vins[count] = vin;
            brands[count] = brand;
            modelCodes[count] = modelCode;
            years[count] = year;
            mileages[count] = mileage;
            colors[count] = color;
            prices[count] = price;
            isSold[count] = sold;

            count++;
            nextId++;

            Console.WriteLine($"\nУспішно додано автомобіль №{ids[count - 1]}.");
            return true;
        }

        static bool SeedSampleCars(
            string currentRole, int[] ids, string[] vins, string[] brands, int[] modelCodes,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return false;
            }

            string[] sampleVins = { "WBA3A5C51DF102938", "JTDKB20U893481204", "WAUZZZ8K9DA194821", "1HGCM82633A004352", "WDD2050401R112233", "5YJ3E1EA7JF049182" };
            string[] sampleBrands = { "BMW", "Toyota", "Audi", "Honda", "Mercedes", "Tesla" };
            int[] sampleModels = { 1, 2, 1, 3, 2, 6 };
            int[] sampleYears = { 2021, 2019, 2022, 2018, 2023, 2024 };
            int[] sampleMileages = { 45, 78, 30, 112, 18, 9 };
            string[] sampleColors = { "Чорний", "Білий", "Сірий", "Синій", "Сріблястий", "Червоний" };
            double[] samplePrices = { 34.50, 21.00, 38.20, 16.80, 46.00, 41.50 };
            bool[] sampleSold = { true, false, true, false, true, false };

            int added = 0;
            for (int i = 0; i < sampleVins.Length; i++)
            {
                if (count == capacity)
                {
                    Console.WriteLine("Сховище заповнене! Додано лише частину тестових записів.");
                    break;
                }

                if (HasDuplicateVin(vins, count, sampleVins[i]))
                {
                    continue;
                }

                ids[count] = nextId;
                vins[count] = sampleVins[i];
                brands[count] = sampleBrands[i];
                modelCodes[count] = sampleModels[i];
                years[count] = sampleYears[i];
                mileages[count] = sampleMileages[i];
                colors[count] = sampleColors[i];
                prices[count] = samplePrices[i];
                isSold[count] = sampleSold[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Успішно додано тестових записів: {added}. Загалом у базі: {count}.");
            return added > 0;
        }

        static string ReadNameField(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine());
                if (normalized.Contains(";"))
                {
                    Console.WriteLine("Помилка! Символ «;» заборонений.");
                    continue;
                }
                if (normalized.Length < minLength)
                {
                    Console.WriteLine($"Помилка! Треба щонайменше {minLength} символи.");
                    continue;
                }
                if (normalized.Length > maxLength)
                {
                    Console.WriteLine($"Помилка! Не більше {maxLength} символів.");
                    continue;
                }
                if (!LooksLikeName(normalized))
                {
                    Console.WriteLine("Помилка! Дозволено лише літери, пробіли, дефіс і апостроф (щонайменше 2 літери).");
                    continue;
                }
                return normalized;
            }
        }

        static string ReadVinField(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine()).ToUpper();
                if (!LooksLikeVin(normalized))
                {
                    Console.WriteLine("Помилка! VIN-код має містити від 5 до 25 літер, цифр або дефісів.");
                    continue;
                }
                return normalized;
            }
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine());
                if (normalized.Length > 0)
                {
                    return normalized;
                }
                Console.WriteLine("Помилка! Поле не може бути порожнім.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine()).ToLower();
                if (normalized == "так" || normalized == "yes" || normalized == "1")
                {
                    return true;
                }
                if (normalized == "ні" || normalized == "no" || normalized == "0")
                {
                    return false;
                }
                Console.WriteLine("Помилка! Введіть «так» або «ні».");
            }
        }

        static void TryChangeValueType(int mileage)
        {
            mileage += 50000;
            Console.WriteLine($"  [Усередині TryChangeValueType] пробіг = {mileage}");
        }

        static void ChangeReferenceElement(double[] prices)
        {
            prices[0] += 10.0;
            Console.WriteLine($"  [Усередині ChangeReferenceElement] ціна[0] = {prices[0]:F2}");
        }

        static void RunTypesExperiment()
        {
            Console.WriteLine("ДОСЛІД: ЗНАЧИМИЙ ПРОТИ ПОСИЛАЛЬНОГО ТИПУ");

            int testMileage = 10000;
            Console.WriteLine("1. Значимий тип (int):");
            Console.WriteLine($"  До виклику методу: testMileage = {testMileage}");
            TryChangeValueType(testMileage);
            Console.WriteLine($"  Після виклику методу: testMileage = {testMileage}\n");

            double[] testPrices = { 25.0, 30.0 };
            Console.WriteLine("2. Посилальний тип (масив double[]):");
            Console.WriteLine($"  До виклику методу: testPrices[0] = {testPrices[0]:F2}");
            ChangeReferenceElement(testPrices);
            Console.WriteLine($"  Після виклику методу: testPrices[0] = {testPrices[0]:F2}");
        }

        static bool AddPrice(string currentRole, double[] values, ref int count, double newValue, int capacity)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return false;
            }

            if (count == capacity)
            {
                Console.WriteLine("Помилка: масив заповнений, місця більше немає.");
                return false;
            }
            values[count] = newValue;
            count++;
            Console.WriteLine("Ціну успішно додано.");
            return true;
        }

        static bool RemoveAt(string currentRole, double[] values, ref int count, int index)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return false;
            }

            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: неправильний номер елемента. Змін не виконано.");
                return false;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            values[count - 1] = 0;
            count--;
            Console.WriteLine($"Запис №{index + 1} успішно видалено.");
            return true;
        }

        static void PrintPricesTable(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("База цін порожня. Немає даних для виведення.");
                return;
            }

            Console.WriteLine("ПЕРЕЛІК ЦІН АВТОМОБІЛІВ");
            Console.WriteLine($"{"№",5} | {"Ціна, тис.$",15}");
            Console.WriteLine(new string('-', 23));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,5} | {values[i],15:F2}");
            }
        }

        static void FindMaxPrice(double[] values, int count, out double maxValue, out int maxNumber)
        {
            if (count <= 0)
            {
                maxValue = 0;
                maxNumber = 0;
                return;
            }

            maxValue = values[0];
            maxNumber = 1;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxNumber = i + 1;
                }
            }
        }

        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }
            average = count > 0 ? sum / count : 0;
        }

        static void ShowAbout()
        {
            Console.WriteLine("ДОВІДКА ПРО ПРОГРАМУ");
            Console.WriteLine("Тема проекту: 16. Автосалон");
            Console.WriteLine("Головна сутність: Автомобіль");
            Console.WriteLine("Перелік полів:");
            Console.WriteLine("VIN - string");
            Console.WriteLine("Марка - string");
            Console.WriteLine("Код моделі - int");
            Console.WriteLine("Рік випуску - int");
            Console.WriteLine("Пробіг - int");
            Console.WriteLine("Колір - string");
            Console.WriteLine("Ціна - double");
            Console.WriteLine("Чи проданий - bool");
            Console.WriteLine("Підсумкова величина: середня ціна за марками та кількість проданих авто за місяць.");
        }

        static int ReadInt(string prompt, int min, int max)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (int.TryParse(input, out value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка! Введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (double.TryParse(input, out value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка! Введіть число від {min} до {max}.");
            }
        }

        static double CalculatePrice(double initialPrice, double km)
        {
            return initialPrice * Math.Exp(-0.0048 * km);
        }

        static void CalculateAndPrintCostTable(double from, double to, double step)
        {
            Console.WriteLine("ТАБУЛЮВАННЯ ЦІНИ АВТОМОБІЛЯ");
            Console.WriteLine($"{"Пробіг, тис.км",15} | {"Ціна, тис.$",12}");
            Console.WriteLine(new string('-', 30));

            double initialPrice = 35.0;

            for (double km = from; km <= to + 1e-9; km += step)
            {
                double price = CalculatePrice(initialPrice, km);
                Console.WriteLine($"{km,15:F1} | {price,12:F2}");
            }
        }

        static void ShowCostTable()
        {
            double from = ReadDouble("Введіть початковий пробіг (від 0 до 50): ", 0, 50);
            double to = ReadDouble("Введіть кінцевий пробіг (від 50 до 150): ", 50, 150);
            double step = ReadDouble("Введіть крок табулювання (від 5 до 50): ", 5, 50);
            Console.WriteLine();

            CalculateAndPrintCostTable(from, to, step);
        }

        static void ShowWorkloadTable()
        {
            int rows = ReadInt("Введіть кількість рядків (від 1 до 5): ", 1, 5);
            int cols = ReadInt("Введіть кількість стовпців (від 1 до 5): ", 1, 5);

            Console.WriteLine("\nЗВЕДЕНА ТАБЛИЦЯ ПРОДАЖУ ТА ПІДСУМКИ");
            Console.Write($"{"Модель",10}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{'М' + col.ToString(),10}");
            }
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 10 + (cols + 1) * 10));

            int totalSum = 0;
            for (int r = 1; r <= rows; r++)
            {
                Console.Write($"{"Серія " + r,10}");
                int rowSum = 0;
                for (int c = 1; c <= cols; c++)
                {
                    int soldCount = r * c;
                    rowSum += soldCount;
                    Console.Write($"{soldCount,10}");
                }

                totalSum += rowSum;
                Console.WriteLine($"{rowSum,10}");
            }

            Console.WriteLine(new string('-', 10 + (cols + 1) * 10));
            Console.WriteLine($"Загалом продано машин: {totalSum}");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження.");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
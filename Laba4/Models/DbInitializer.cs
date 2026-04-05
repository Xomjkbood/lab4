namespace Laba4.Models;

public static class DbInitializer
{
    public static void Initialize(PharmacyContext db)
    {
        db.Database.EnsureCreated();

        if (db.Categories.Any())
            return;

        var random = new Random(42);

        // --- Categories ---
        string[] categoryNames = ["Антибиотики", "Анальгетики", "Антисептики", "Витамины", "Антигистаминные",
                                   "Сердечно-сосудистые", "Противовирусные", "Противогрибковые", "Гормональные", "Гастроэнтерологические"];
        string[] categoryDescriptions = [
            "Лекарства для борьбы с бактериальными инфекциями",
            "Обезболивающие препараты",
            "Препараты для дезинфекции и обеззараживания",
            "Витаминные комплексы и добавки",
            "Препараты от аллергических реакций",
            "Препараты для лечения сердца и сосудов",
            "Препараты для борьбы с вирусными инфекциями",
            "Препараты от грибковых заболеваний",
            "Гормональные препараты",
            "Препараты для лечения ЖКТ"
        ];

        var categories = categoryNames.Select((name, i) => new Category
        {
            Name = name,
            Description = categoryDescriptions[i]
        }).ToList();

        db.Categories.AddRange(categories);
        db.SaveChanges();

        // --- Manufacturers ---
        string[] mfrNames = ["Фармстандарт", "Сановель", "Байер", "Пфайзер", "Новартис",
                              "Гедеон Рихтер", "АстраЗенека", "Тева", "Сандоз", "Рош"];
        string[] mfrCountries = ["Россия", "Турция", "Германия", "США", "Швейцария",
                                  "Венгрия", "Великобритания", "Израиль", "Швейцария", "Швейцария"];
        string[] mfrAddresses = [
            "г. Москва, ул. Моховая, 10", "г. Стамбул, пр. Ататюрка, 5",
            "г. Берлин, ул. Байер, 1", "г. Нью-Йорк, Пятая авеню, 100",
            "г. Базель, ул. Новартис, 3", "г. Будапешт, ул. Рихтера, 7",
            "г. Лондон, ул. Паддингтон, 15", "г. Тель-Авив, ул. Тева, 8",
            "г. Базель, ул. Сандоза, 4", "г. Базель, ул. Рош, 2"
        ];

        var manufacturers = mfrNames.Select((name, i) => new Manufacturer
        {
            Name = name,
            Country = mfrCountries[i],
            Address = mfrAddresses[i]
        }).ToList();

        db.Manufacturers.AddRange(manufacturers);
        db.SaveChanges();

        // --- Medicines ---
        string[] medicineNames = [
            "Амоксициллин", "Ципрофлоксацин", "Азитромицин", "Доксициклин", "Метронидазол",
            "Парацетамол", "Ибупрофен", "Аспирин", "Диклофенак", "Кетопрофен",
            "Хлоргексидин", "Мирамистин", "Йодинол", "Перекись водорода", "Фурацилин",
            "Витамин C", "Витамин D3", "Витамин B12", "Поливитамины Алфавит", "Витрум",
            "Лоратадин", "Цетиризин", "Супрастин", "Кларитин", "Эриус",
            "Эналаприл", "Лозартан", "Амлодипин", "Бисопролол", "Каптоприл",
            "Осельтамивир", "Ремантадин", "Арбидол", "Ацикловир", "Амантадин",
            "Флуконазол", "Клотримазол", "Нистатин", "Тербинафин", "Кетоконазол",
            "Преднизолон", "Гидрокортизон", "Дексаметазон", "Беклометазон", "Будесонид",
            "Омепразол", "Ранитидин", "Метоклопрамид", "Симетикон", "Лоперамид"
        ];
        string[] dosages = ["250мг", "500мг", "1г", "100мг", "200мг", "5мл/5мг", "10мг"];

        var medicines = medicineNames.Select((name, i) => new Medicine
        {
            Name = name,
            ManufacturerID = manufacturers[random.Next(manufacturers.Count)].ManufacturerID,
            CategoryID = categories[i / 5].CategoryID,
            Dosage = dosages[random.Next(dosages.Length)],
            Price = Math.Round((decimal)(random.NextDouble() * 900 + 50), 2),
            ExpiryDate = DateTime.Today.AddDays(random.Next(-30, 730)),
            RequiresPrescription = random.Next(2) == 1
        }).ToList();

        db.Medicines.AddRange(medicines);
        db.SaveChanges();

        // --- Stock ---
        for (int i = 0; i < 100; i++)
        {
            db.Stocks.Add(new Stock
            {
                MedicineID = medicines[random.Next(medicines.Count)].MedicineID,
                Quantity = random.Next(5, 500),
                ReceiptDate = DateTime.Today.AddDays(-random.Next(1, 180))
            });
        }
        db.SaveChanges();

        // --- Sales ---
        string[] pharmacists = ["Иванова А.В.", "Петров С.Н.", "Сидорова О.П.", "Козлов Д.М.", "Новикова Т.Л."];
        for (int i = 1; i <= 200; i++)
        {
            var qty = random.Next(1, 10);
            var med = medicines[random.Next(medicines.Count)];
            db.Sales.Add(new Sale
            {
                Date = DateTime.Today.AddDays(-random.Next(0, 60)),
                Receipt = $"ЧЕК-{i:D5}",
                MedicineID = med.MedicineID,
                Quantity = qty,
                Amount = Math.Round(med.Price * qty, 2),
                Pharmacist = pharmacists[random.Next(pharmacists.Length)]
            });
        }
        db.SaveChanges();
    }
}

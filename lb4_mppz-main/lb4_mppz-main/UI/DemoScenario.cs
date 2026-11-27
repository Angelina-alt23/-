using StoreSystem.Data;
using StoreSystem.Infrastructure;
using StoreSystem.Models;
using StoreSystem.Rules;
using StoreSystem.Services;
using StoreSystem.UseCases;

namespace StoreSystem.UI;

public static class DemoScenario
{
    public static void Run(StoreRepository repository, StoreInfoService info, UseCaseCatalog uc, FileAuditLog log)
    {
        StoreInfoService.PrintHeader("UC-01. Переглянути товари за категорією (категорія: Кава)");
        ConsoleMenu.PrintProducts(uc.ViewProductsByCategory.Execute(1));

        StoreInfoService.PrintHeader("UC-03. Переглянути профіль покупця (Id = 1)");
        ConsoleMenu.PrintProfile(uc.ViewCustomerProfile.Execute(1));

        StoreInfoService.PrintHeader("UC-05, UC-06, UC-09. Створити замовлення (Раф x3, Салямі x1)");
        var newOrder = uc.CreateOrder.Execute(customerId: 2, employeeId: 1, date: new DateTime(2026, 11, 16),
            items: new List<(int, int)> { (1, 3), (3, 1) });
        info.PrintOrder(newOrder);
        Console.WriteLine($"Залишок товару \"Раф\" на складі: {repository.GetProductById(1)!.StockQuantity}");

        StoreInfoService.PrintHeader("BR-03, UC-09. Спроба замовити 100 курок (на складі 10)");
        TryRun(log, () => uc.CheckProductStock.Execute(productId: 4, quantity: 100));

        StoreInfoService.PrintHeader($"BR-02. Спроба додати 101 одиницю товару (ліміт {BusinessRules.MaxQuantityPerItem})");
        TryRun(log, () => uc.AddProductToOrder.Execute(orderId: 4, productId: 2, quantity: 101));

        StoreInfoService.PrintHeader($"BR-01. Спроба видати картку зі знижкою 50% (ліміт {BusinessRules.MaxDiscountPercent}%)");
        TryRun(log, () => repository.AddLoyaltyCard(new LoyaltyCard
            { Id = 3, CardNumber = "CARD-0003", DiscountPercent = 50, CustomerId = 3 }));

        StoreInfoService.PrintHeader("UC-07, UC-08. Оплатити замовлення (знижка за карткою лояльності)");
        var receipt = uc.PayOrder.Execute(newOrder.Id, PaymentMethod.Card, new DateTime(2026, 11, 16));
        ConsoleMenu.PrintReceipt(receipt);

        StoreInfoService.PrintHeader("BR-04. Спроба змінити оплачене замовлення");
        TryRun(log, () => uc.AddProductToOrder.Execute(newOrder.Id, productId: 2, quantity: 1));

        StoreInfoService.PrintHeader($"S-02. Журнал аудиту ({Path.GetFileName(log.Path_)})");
        foreach (var line in log.ReadAll())
            Console.WriteLine(line);
    }

    private static void TryRun(FileAuditLog log, Action action)
    {
        try
        {
            action();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            log.Error(ex.Message);
        }
    }
}

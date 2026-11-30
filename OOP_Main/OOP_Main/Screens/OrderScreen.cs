using OOP_Main.Builders;
using OOP_Main.Bundles;
using OOP_Main.Comparers;
using OOP_Main.Entities;
using OOP_Main.FileIO;
using OOP_Main.Handlers;
using OOP_Main.Repositories;
using OOP_Main.Utilities;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static OOP_Main.Utilities.Exceptions;

namespace OOP_Main.Screens {
    public class OrderScreen: BaseScreen, IScreen {
        public OrderScreen(Data appData): base(appData) { }

        public string Show() {
            if (_appData.CurrentUser.IsEmpty()) {
                DefaultErrorOutput($"The access is forbidden");
                return BackToMenuPrompt(
                    MenuOptionExtensions.GetDescription(MenuOption.SignUp)
                );
            }

            ShowHeader("Orders");

            var sortOption = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Choose sorting option:")
                    .AddChoices("By ID (default)", "By total price (from the cheapest)")
            );

            var orders = AuthHelper.CheckIfUserIsAdmin(_appData.CurrentUser) ?
                _appData.Orders :
                _appData.GetOrdersFromUser(_appData.CurrentUser.Value.Id);

            List<Order> ordersToSort = new List<Order>(orders);

            switch (sortOption) {
                case "By ID (default)":
                    ordersToSort.Sort(new OrderIDComparer());
                    break;
                case "By total price (from the cheapest)":
                    ordersToSort.Sort(new OrderPriceComparer());
                    break;
            }
            return ShowListScreen("Orders", ordersToSort, extraErrorMessage: "You can create it.");
        }

        private void RenderCurrentOrderState(IEnumerable<Product> catalog) {
            if (!Tools.ValidateArray(catalog)) {
                DefaultMarkupOutput("[grey]Current order is empty (0 items).[/]\n");
                return;
            }

            var groupedItems = catalog
                .GroupBy(p => p.Article)
                .Select(g => {
                    var first = g.First();
                    int count = g.Count();
                    double groupTotal = first.Price * count;
                    return $"* {first.Name} * {count} ([green]{PriceTools.GetCurrencyOutput(groupTotal)}[/])";
                });


            var itemsList = string.Join("\n", groupedItems);
            double rawTotal = catalog.Sum(item => item.Price);

            StringBuilder panelContent = new StringBuilder();

            panelContent.Append($"{itemsList}\n\n");
            panelContent.Append($"[bold]Items count:[/] {catalog.Count()}\n");
            panelContent.Append($"[bold]Raw total:[/] {PriceTools.GetCurrencyOutput(rawTotal)}\n");

            var panel = new Panel(new Markup(panelContent.ToString())) {
                Header = new PanelHeader($"[blue] New order [/]").Centered(),
                Border = BoxBorder.DashedWide,
                BorderStyle = new Style(Color.Blue)
            };

            AnsiConsole.Write(panel);
            AnsiConsole.WriteLine();
        }

        private void RemoveProductFromOrder(ProductCatalogCollection products, List<Product> availableProducts) {
            ShowHeader("Removing product from order");

            const string cancelOption = "Cancel";
            var bundleItemNames = products.Select(p => p.Name).ToHashSet();
            bundleItemNames.Add(cancelOption);

            var removePrompt = new SelectionPrompt<string>()
                .Title("Select [bold green]product[/] to remove from order")
                .PageSize(15)
                .AddChoices(bundleItemNames);

            var itemToRemoveName = AnsiConsole.Prompt(removePrompt);

            if (itemToRemoveName == cancelOption) {
                return;
            }

            var productToRemove = products.FirstOrDefault(p => p.Name == itemToRemoveName);
            if (productToRemove != null) {
                var itemsToRemove = products.Where(p => p.Article == productToRemove.Article).ToList();
                foreach (var item in itemsToRemove) {   
                    products.Remove(item);
                }

                if (!availableProducts.Any(p => p.Article == productToRemove.Article)) {
                    availableProducts.Add(productToRemove);
                }
            }
        }

        public string Create() {
            ShowHeader("Creating order");

            if (!Tools.ValidateArray(_appData.Products)) {
                DefaultErrorOutput("No products found. Call the admin to fix this issue.");
                return BackToMenuPrompt();
            }

            const string exitOption = "Exit";
            const string removeOption = "Remove product from order";

            ProductCatalogCollection catalog = new ProductCatalogCollection();

            var availableProducts = new List<Product>(_appData.Products);

            var productNames = _appData.Products.Select(p => $"{p.Name} - {p.Price.GetCurrencyOutput()}").ToList();

            productNames.Add(exitOption);

            bool isChosenExit = false;

            while (!isChosenExit) {
                List<string> categoriesList;

                try {
                    categoriesList = availableProducts.GetCategoriesList().ToList();
                }
                catch (NullReferenceException ex) when (!Tools.ValidateArray(catalog)) {
                    DefaultErrorOutput(ex.Message);
                    return BackToMenuPrompt();
                }
                catch (NullReferenceException) {
                    categoriesList = new List<string>();
                }

                if (catalog.Count > 0) {
                    RenderCurrentOrderState(catalog);
                }

                var categoryPrompt = new SelectionPrompt<string>()
                    .Title("Choose [green]product category[/]:")
                    .UseConverter(c => c == null ? exitOption : c.AddSpacesBetweenCapitalizedWords())
                    .AddChoices(categoriesList);

                if (catalog.Count > 0) {
                    categoryPrompt.AddChoices(removeOption);
                }

                categoryPrompt.AddChoices((string)null);

                var selectedCategory = AnsiConsole.Prompt(categoryPrompt);

                if (selectedCategory == null) {
                    isChosenExit = true;
                    continue;
                }

                if (selectedCategory == removeOption) {
                    RemoveProductFromOrder(catalog, availableProducts);
                    ShowHeader("Creating order");
                    continue;
                }

                var filteredProducts = availableProducts.FilterByCategory(selectedCategory);

                var prompt = new SelectionPrompt<Product>()
                    .Title("Select [green]product[/] to order")
                    .PageSize(15)
                    .UseConverter(p => p == null ? exitOption : $"{p.Name} - {p.Price.GetCurrencyOutput()}")
                    .AddChoices(filteredProducts);

                var productChoice = AnsiConsole.Prompt(prompt);

                if (productChoice == null) {
                    DefaultErrorOutput($"Sorry, we didn't found this product. Try again");
                    isChosenExit = true;
                    continue;
                }

                int amount = DefaultTextPrompt<int>("Enter [green]amount[/] of this product");
                    
                if (amount <= 0) {
                    DefaultErrorOutput($"Amount should be more than 0. Try again");
                    continue;
                }

                for (int i = 0; i < amount; i++) {
                    catalog.Add(productChoice);
                }

                availableProducts.Remove(productChoice);

                ShowHeader("Creating order");
            }

            if (catalog.Count == 0) return BackToMenuPrompt();

            int userId = _appData.CurrentUser.Value.Id;

            var director = new Director();
            var builder = new OrderBuilder();
            director.Builder = builder;
            director.BuildValidationOrder(catalog.ToList());
            Order tempOrder = builder.GetOrder();

            var validationPipeline = new EmptyOrderValidationHandler();
            validationPipeline
                .SetNext(new UserAccountStatusHandler())
                .SetNext(new StockAvailabilityHandler())
                .SetNext(new InsufficientFundsHandler())
                .SetNext(new OrderAmountLimitHandler(maxOrderLimit: 5000.0));

            if (!validationPipeline.Handle(tempOrder, _appData.CurrentUser.Value, out string validationError)) {
                DefaultErrorOutput(validationError);
                return BackToMenuPrompt();
            }

            double totalPrice = tempOrder.GetTotalPrice();

            bool acceptOrder = DefaultConfirm($"The order costs {totalPrice.GetCurrencyOutput()}. Would you like to pay for it?");

            if (!acceptOrder) return BackToMenuPrompt();

            int? newOrderID = null;
            bool moneyTaken = false;

            try {
                _appData.CurrentUser.Value.TakeMoney(totalPrice);
                moneyTaken = true;

                _appData.AddOrder(userId, catalog.ToList());

                DefaultSuccessOutput($"New transaction: -{totalPrice.GetCurrencyOutput()}");

                Order newOrder = _appData.GetOrdersFromUser(userId).LastOrDefault() ?? 
                    throw new ECommerceException("Order was not saved properly.");

                newOrderID = newOrder.OrderId;

                newOrder.Pay();


                _appData.OrderQueue?.EnqueueOrder(newOrder);

                string orderReciept = ReceiptGenerator.BuildOrderReceipt(newOrder, _appData.CurrentUser.Value);
                DefaultMarkupOutput($"[bold green rapidblink]YOUR NEW ORDER[/]");
                var panel = new Panel(orderReciept)
                    .BorderColor(Color.Blue)
                    .DoubleBorder()
                    .Padding(4, 2);

                AnsiConsole.Write(panel);

                string username = _appData.CurrentUser.MapValue(user => user.Username).GetValueOrElse(newOrder.BuyerId.ToString());
                string savePath = $"DataStorage/receipt_order_{newOrderID}_from_{username}.txt";

                ReceiptGenerator.SaveReceipt(
                    orderReciept, 
                    savePath, 
                    new TextStorageAdapter(new TextStorage())
                );

                DefaultMarkupOutput($"[blue]Receipt was saved in file:[/] [yellow]{savePath}[/]");
            }
            catch (InsufficientFundsException ex) {
                DefaultErrorOutput(ex.Message);
                if (moneyTaken) {
                    _appData.CurrentUser.Value.TopUpAccount(totalPrice);
                }
                if (newOrderID.HasValue) {
                    _appData.DeleteOrder(newOrderID.Value);
                }
            }
            catch (ArgumentException ex) {
                DefaultErrorOutput(ex.Message);
                if (moneyTaken) {
                    _appData.CurrentUser.Value.TopUpAccount(totalPrice);
                }
                if (newOrderID.HasValue) {
                    _appData.DeleteOrder(newOrderID.Value);
                }
            }
            catch (ECommerceException) {
                if (newOrderID.HasValue) {
                    _appData.DeleteOrder(newOrderID.Value);
                }
            }

            return BackToMenuPrompt();
        }

        public string Delete() => DeleteObjectScreen<Order, int>(
            _appData.Orders,
            _appData.DeleteOrder,
            order => $"[red]\"({order.OrderId}) from {order.BuyerId}\"[/]"
        );

        public string Edit() => this.EditObjectScreen(_appData.Orders);
    }
}

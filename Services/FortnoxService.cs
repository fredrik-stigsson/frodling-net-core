using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Options;
using Annytab.Frodling.Models;
using Annytab.Frodling.Fortnox;
using Annytab.Frodling.Helpers;

namespace Annytab.Frodling.Services;

// This class handles fortnox
public class FortnoxService {

    #region Variables

    private readonly FortnoxClient FortnoxClient;
    private readonly ShopOptions ShopOptions;
    private readonly IWebHostEnvironment HostingEnvironment;
    private readonly string LogFile;

    #endregion

    #region Constructors

    // Creates a new instance
    public FortnoxService(FortnoxClient fortnoxClient, IOptionsSnapshot<ShopOptions> shopOptions, IWebHostEnvironment hostingEnvironment) {

        // Set values for instance variables
        this.FortnoxClient = fortnoxClient;
        this.ShopOptions = shopOptions.Value;
        this.HostingEnvironment = hostingEnvironment;
        this.LogFile = this.HostingEnvironment.WebRootPath + "/logs/fortnox.log";

    } // End of the constructor

    #endregion

    #region Get lists

    // Get currencies
    public async Task<CurrenciesRoot?> GetCurrencies() {

        // Get the root
        FortnoxResponse<CurrenciesRoot> fr = await this.FortnoxClient.Get<CurrenciesRoot>($"currencies");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Return the post
        return fr.model;

    } // End of the GetCurrencies method

    #endregion
    
    #region Registers

    // Add a term of delivery if it does not exists
    public async Task<TermsOfDeliveryRoot?> AddTermsOfDelivery(string term_of_delivery) {
        
        // Make sure that the input not is an empty string
        if (term_of_delivery == "") {
            return null;
        }
            
        // Get the root
        FortnoxResponse<TermsOfDeliveryRoot> fr = await this.FortnoxClient.Get<TermsOfDeliveryRoot>($"termsofdeliveries/{term_of_delivery}");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Add the post if it does not exist
        if (fr.model == null) {

            // Create a new post
            fr.model = new TermsOfDeliveryRoot {

                TermsOfDelivery = new TermsOfDelivery {
                    Code = term_of_delivery,
                    Description = term_of_delivery
                }
            };
            
            // Add the post
            fr = await this.FortnoxClient.Add<TermsOfDeliveryRoot>(fr.model, $"termsofdeliveries");

            // Log error
            await this.Log("[ERR]", fr.error);
        }

        // Return the post
        return fr.model;

    } // End of the AddTermsOfDelivery method

    // Add a term of payment if it does not exist
    public async Task<TermsOfPaymentRoot?> AddTermsOfPayment(string term_of_payment) {

        // Make sure that the input not is an empty string
        if (term_of_payment == "") {
            return null;
        }
            
        // Get the root
        FortnoxResponse<TermsOfPaymentRoot> fr = await this.FortnoxClient.Get<TermsOfPaymentRoot>($"termsofpayments/{term_of_payment}");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Add the post if it does not exist
        if (fr.model == null) {

            // Create a new post
            fr.model = new TermsOfPaymentRoot {
                TermsOfPayment = new TermsOfPayment {
                    Code = term_of_payment,
                    Description = term_of_payment
                }
            };

            // Add the post
            fr = await this.FortnoxClient.Add<TermsOfPaymentRoot>(fr.model, $"termsofpayments");

            // Log error
            await this.Log("[ERR]", fr.error);
        }

        // Return the post
        return fr.model;

    } // End of the AddTermsOfPayment method

    // Add a mode of payment if it does not exist
    public async Task<ModeOfPaymentRoot?> AddModeOfPayment(string mode_of_payment) {

        // Make sure that the input not is an empty string
        if (mode_of_payment == "") {
            return null;
        }
            
        // Get the root
        FortnoxResponse<ModeOfPaymentRoot> fr = await this.FortnoxClient.Get<ModeOfPaymentRoot>($"modesofpayments/{mode_of_payment}");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Add the post if it does not exist
        if (fr.model == null) {

            // Create a new post
            fr.model = new ModeOfPaymentRoot {
                ModeOfPayment = new ModeOfPayment {
                    Code = mode_of_payment,
                    Description = mode_of_payment.Length > 1 ?  mode_of_payment[0] + mode_of_payment.Substring(1).ToLower() : mode_of_payment,
                    AccountNumber = this.GetPaymentAccountNumber(mode_of_payment)
                }
            };

            // Add the post
            fr = await this.FortnoxClient.Add<ModeOfPaymentRoot>(fr.model, $"modesofpayments");

            // Log error
            await this.Log("[ERR]", fr.error);
        }

        // Return the post
        return fr.model;

    } // End of the AddModeOfPayment method

    // Add a way of delivery if it does not exist
    public async Task<WayOfDeliveryRoot?> AddWayOfDelivery(string way_of_delivery) {

        // Make sure that the input not is an empty string
        if (way_of_delivery == "") {
            return null;
        }

        // Get the root
        FortnoxResponse<WayOfDeliveryRoot> fr = await this.FortnoxClient.Get<WayOfDeliveryRoot>($"wayofdeliveries/{way_of_delivery}");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Add the post if it does not exist
        if (fr.model == null) {

            // Create a new post
            fr.model = new WayOfDeliveryRoot {
                WayOfDelivery = new WayOfDelivery {
                    Code = way_of_delivery,
                    Description = way_of_delivery
                }
            };

            // Add the post
            fr = await this.FortnoxClient.Add<WayOfDeliveryRoot>(fr.model, $"wayofdeliveries");

            // Log error
            await this.Log("[ERR]", fr.error);
        }

        // Return the post
        return fr.model;

    } // End of the AddWayOfDelivery method

    // Add a currency if it does not exists
    public async Task<CurrencyRoot?> AddCurrency(string currency_code) {

        // Make sure that the input not is an empty string
        if (currency_code == "") {
            return null;
        }

        // Get the root
        FortnoxResponse<CurrencyRoot> fr = await this.FortnoxClient.Get<CurrencyRoot>($"currencies/{currency_code}");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Add the currency if it does not exist
        if (fr.model == null) {

            // Create a new post
            fr.model = new CurrencyRoot {
                Currency = new Currency {
                    Code = currency_code
                }
            };

            // Add the post
            fr = await this.FortnoxClient.Add<CurrencyRoot>(fr.model, $"currencies");

            // Log errors
            await this.Log("[ERR]", fr.error);
        }

        // Return the post
        return fr.model;

    } // End of the AddCurrency method

    // Add a unit if it does not exist
    public async Task<UnitRoot?> AddUnit(string unit_code) {

        // Get the root
        FortnoxResponse<UnitRoot> fr = await this.FortnoxClient.Get<UnitRoot>($"units/{unit_code}");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Add the unit if it does not exist
        if (fr.model == null) {

            // Create a new post
            fr.model = new UnitRoot {
                Unit = new Unit {
                    Code = unit_code,
                    Description = unit_code
                }
            };

            // Add a unit
            fr = await this.FortnoxClient.Add<UnitRoot>(fr.model, $"units");

            // Log error
            await this.Log("[ERR]", fr.error);
        }

        // Return the post
        return fr.model;

    } // End of the AddUnit method

    // Add a price list if it does not exists
    public async Task<PriceListRoot?> AddPriceList(string code) {

        // Get the root
        FortnoxResponse<PriceListRoot> fr = await this.FortnoxClient.Get<PriceListRoot>($"pricelists/{code}");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Add the price list if it does not exist
        if (fr.model == null) {

            // Create a new post
            fr.model = new PriceListRoot {
                PriceList = new PriceList {
                    Code = code,
                    Description = code
                }
            };

            // Add a price list
            fr = await this.FortnoxClient.Add<PriceListRoot>(fr.model, $"pricelists");

            // Log error
            await this.Log("[ERR]", fr.error);
        }

        // Return the post
        return fr.model;

    } // End of the AddPriceList method

    // Add an account if it does not exist
    public async Task<AccountRoot?> AddAccount(int account_number) {

        // Get the root
        FortnoxResponse<AccountRoot> fr = await this.FortnoxClient.Get<AccountRoot>($"accounts/{account_number}");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Add the account if it does not exist
        if (fr.model == null) {
            
            // Create a new post
            fr.model = new AccountRoot {
                Account = new Account {
                    Number = Convert.ToInt32(account_number),
                    Description = account_number.ToString()
                }
            };

            // Add an account
            fr = await this.FortnoxClient.Add<AccountRoot>(fr.model, $"accounts");

            // Log error
            await this.Log("[ERR]", fr.error);
        }

        // Return the post
        return fr.model;

    } // End of the AddAccount method

    // Add or update an article
    public async Task<ArticleRoot?> UpsertArticle(OrderItemModel item) {

        // Unit
        if(!string.IsNullOrEmpty(item.UnitCode)) {
            item.UnitCode = this.ConvertToAlphanumeric(item.UnitCode, 20).ToLower();
            await this.AddUnit(item.UnitCode);
        }

        // Create a reference to an article root
        FortnoxResponse<ArticleRoot> fr = new FortnoxResponse<ArticleRoot>();

        // Keep track of the existance of a product
        bool productExist = false;

        // Make sure that the product code only consists of alphanumeric characters
        item.ProductCode = !string.IsNullOrEmpty(item.ProductCode) ? this.ConvertToAlphanumeric(item.ProductCode, 50) : null;

        // Check if the item exists
        if(!string.IsNullOrEmpty(item.ProductCode)) {
            
            // Get an article
            fr = await this.FortnoxClient.Get<ArticleRoot>($"articles/{item.ProductCode}");

            // Log error
            await this.Log("[ERR]", fr.error);
        }

        // Check if the product exists
        if(fr.model != null) {
            productExist = true;
        }
        else {
            fr.model = new ArticleRoot();
            fr.model.Article = new Article();
            fr.model.Article!.ArticleNumber = item.ProductCode;
        }

        // Update the product
        fr.model.Article!.ConstructionAccount = Convert.ToInt32(this.ShopOptions.FortnoxOptions!.SalesAccountSEREVERSEDVAT.GetValueOrDefault(1000));
        fr.model.Article!.Description = this.ConvertToValidCharacters(item.ProductName.GetValueOrDefault(), 200);
        fr.model.Article!.EAN = item.Gtin;
        fr.model.Article!.EUAccount = this.ShopOptions.FortnoxOptions!.SalesAccountEUREVERSEDVAT.GetValueOrDefault(1000);
        fr.model.Article!.EUVATAccount = this.ShopOptions.FortnoxOptions!.SalesAccountEUVAT.GetValueOrDefault(1000);
        fr.model.Article!.ExportAccount = this.ShopOptions.FortnoxOptions!.SalesAccountEXPORT.GetValueOrDefault(1000);
        fr.model.Article!.ManufacturerArticleNumber = item.ManufacturerCode;
        fr.model.Article!.PurchaseAccount = this.ShopOptions.FortnoxOptions!.PurchaseAccount.GetValueOrDefault(1000);
        fr.model.Article!.SalesAccount = this.GetArticleSalesAccount(item.VatRate.GetValueOrDefault(0M));
        fr.model.Article!.StockAccount = this.ShopOptions.FortnoxOptions!.StockAccount.GetValueOrDefault(1000);
        fr.model.Article!.StockChangeAccount = this.ShopOptions.FortnoxOptions!.StockChangeAccount.GetValueOrDefault(1000);
        fr.model.Article!.Weight = Convert.ToInt32(item.WeightInGram);
        if(productExist == false) {
            fr.model.Article!.StockGoods = false;
            fr.model.Article!.Unit = !string.IsNullOrEmpty(item.UnitCode) ? item.UnitCode : null;
        }

        // Add or update the article
        if(productExist == true) {

            // Update article
            fr = await this.FortnoxClient.Update<ArticleRoot>(fr.model, $"articles/{fr.model.Article.ArticleNumber}");

            // Log error
            await this.Log("[ERR]", fr.error);
        }
        else {

            // Add article
            fr = await this.FortnoxClient.Add<ArticleRoot>(fr.model, "articles");

            // Log error
            await this.Log("[ERR]", fr.error);

            // Add a default price
            if (fr.model != null) {
                
                // Create a price
                PriceRoot price = new PriceRoot {
                    Price = new Price {
                        ArticleNumber = fr.model.Article!.ArticleNumber,
                        PriceList = this.ShopOptions.FortnoxOptions!.PriceList,
                        FromQuantity = 0,
                        Amount = item.OrdinaryPrice
                    }
                };

                // Add a price
                FortnoxResponse<PriceRoot> fr_price = await this.FortnoxClient.Add<PriceRoot>(price, "prices");

                // Log error
                await this.Log("[ERR]", fr.error);
            }     
        }

        // Return the post
        return fr.model;

    } // End of the AddArticle method

    // Add or update a customer
    public async Task<CustomerRoot?> UpsertCustomer(OrderModel order) {

        // Create variables
        FortnoxResponse<CustomerRoot> fr = new FortnoxResponse<CustomerRoot>();

        // Keep track of the existance of a customer
        bool customerExist = false;

        // Find customers on email
        FortnoxResponse<CustomersRoot> fr_page = await this.FortnoxClient.Get<CustomersRoot>($"customers?email={order.CustomerEmail.GetValueOrDefault()}");

        // Log error
        await this.Log("[ERR]", fr_page.error);

        // Make sure that at least one customer was found
        if (fr_page.model != null && fr_page.model.Customers != null && fr_page.model.Customers.Count > 0) {

            // Get a customer
            fr = await this.FortnoxClient.Get<CustomerRoot>($"customers/{fr_page.model.Customers[0].CustomerNumber}");

            // Log error
            await this.Log("[ERR]", fr.error);
        }

        // Check if the customer exist
        if (fr.model != null) {
            customerExist = true;
        }
        else {
            fr.model = new CustomerRoot { Customer = new Customer() };
        }

        // Update the customer: ONLY SET VAT TYPE, ACCOUNT IS SET IN ARTICLE
        fr.model.Customer!.Email = order.CustomerEmail;
        fr.model.Customer.OrganisationNumber = !string.IsNullOrEmpty(order.CustomerPersonId) ? order.CustomerPersonId : fr.model.Customer.OrganisationNumber;
        fr.model.Customer.VATNumber = !string.IsNullOrEmpty(order.CustomerVatNumber) ? order.CustomerVatNumber : fr.model.Customer.VATNumber;
        fr.model.Customer.YourReference = !string.IsNullOrEmpty(order.CustomerName) ? order.CustomerName : fr.model.Customer.YourReference;
        fr.model.Customer.Phone1 = !string.IsNullOrEmpty(order.CustomerPhone) ? order.CustomerPhone : fr.model.Customer.Phone1;
        if(order.InvoiceAddress != null) {
            fr.model.Customer.Name = !string.IsNullOrEmpty(order.InvoiceAddress.Name) ? order.InvoiceAddress.Name : fr.model.Customer.Name;
            fr.model.Customer.Address1 = !string.IsNullOrEmpty(order.InvoiceAddress.Line1) ? order.InvoiceAddress.Line1 : fr.model.Customer.Address1;
            fr.model.Customer.Address2 = !string.IsNullOrEmpty(order.InvoiceAddress.Line2) ? order.InvoiceAddress.Line2 : fr.model.Customer.Address2;
            fr.model.Customer.ZipCode = !string.IsNullOrEmpty(order.InvoiceAddress.PostCode)? order.InvoiceAddress.PostCode : fr.model.Customer.ZipCode;
            fr.model.Customer.City = !string.IsNullOrEmpty(order.InvoiceAddress.City) ? order.InvoiceAddress.City : fr.model.Customer.City;
            fr.model.Customer.CountryCode = !string.IsNullOrEmpty(order.InvoiceAddress.CountryCode) ? order.InvoiceAddress.CountryCode : fr.model.Customer.CountryCode;
        }
        if(order.DeliveryAddress != null) {
            fr.model.Customer.DeliveryName = !string.IsNullOrEmpty(order.DeliveryAddress.Name) ? order.DeliveryAddress.Name : fr.model.Customer.DeliveryName;
            fr.model.Customer.DeliveryPhone1 = !string.IsNullOrEmpty(order.CustomerPhone) ? order.CustomerPhone : fr.model.Customer.DeliveryPhone1;
            fr.model.Customer.DeliveryAddress1 = !string.IsNullOrEmpty(order.DeliveryAddress.Line1) ? order.DeliveryAddress.Line1 : fr.model.Customer.DeliveryAddress1;
            fr.model.Customer.DeliveryAddress2 = !string.IsNullOrEmpty(order.DeliveryAddress.Line2) ? order.DeliveryAddress.Line2 : fr.model.Customer.DeliveryAddress2;
            fr.model.Customer.DeliveryZipCode = !string.IsNullOrEmpty(order.DeliveryAddress.PostCode) == false ? order.DeliveryAddress.PostCode : fr.model.Customer.DeliveryZipCode;
            fr.model.Customer.DeliveryCity = !string.IsNullOrEmpty(order.DeliveryAddress.City) ? order.DeliveryAddress.City : fr.model.Customer.DeliveryCity;
            fr.model.Customer.DeliveryCountryCode = !string.IsNullOrEmpty(order.DeliveryAddress.CountryCode) ? order.DeliveryAddress.CountryCode : fr.model.Customer.DeliveryCountryCode;           
        }
        fr.model.Customer.EmailOffer = string.IsNullOrEmpty(fr.model.Customer.EmailOffer) ? order.CustomerEmail : fr.model.Customer.EmailOffer;
        fr.model.Customer.EmailOrder = string.IsNullOrEmpty(fr.model.Customer.EmailOrder) ? order.CustomerEmail : fr.model.Customer.EmailOrder;
        fr.model.Customer.EmailInvoice = string.IsNullOrEmpty(fr.model.Customer.EmailInvoice) ? order.CustomerEmail : fr.model.Customer.EmailInvoice;
        fr.model.Customer.Currency = !string.IsNullOrEmpty(order.CurrencyCode) ? order.CurrencyCode : fr.model.Customer.Currency;
        fr.model.Customer.TermsOfDelivery = string.IsNullOrEmpty(order.TermsOfDelivery) == false ? order.TermsOfDelivery : fr.model.Customer.TermsOfDelivery;
        fr.model.Customer.TermsOfPayment = string.IsNullOrEmpty(order.TermsOfPayment) == false ? order.TermsOfPayment : fr.model.Customer.TermsOfPayment;
        fr.model.Customer.VATType = this.GetCustomerVatType(fr.model.Customer);
        fr.model.Customer.WayOfDelivery = string.IsNullOrEmpty(order.ModeOfDelivery) == false ? order.ModeOfDelivery : fr.model.Customer.WayOfDelivery;
        fr.model.Customer.Type = !string.IsNullOrEmpty(order.CustomerType) && order.CustomerType == "Private Individual" ? "PRIVATE" : "COMPANY";
        fr.model.Customer.PriceList = string.IsNullOrEmpty(fr.model.Customer.PriceList) == true ? this.ShopOptions.FortnoxOptions!.PriceList : fr.model.Customer.PriceList;

        // Add or update the customer
        if (customerExist == true) {
            fr = await this.FortnoxClient.Update<CustomerRoot>(fr.model, $"customers/{fr.model.Customer.CustomerNumber}");
        }
        else {
            fr = await this.FortnoxClient.Add<CustomerRoot>(fr.model, "customers");
        }

        // Log error
        await this.Log("[ERR]", fr.error);

        // Return the post
        return fr.model;

    } // End of the UpsertCustomer method

    #endregion

    #region Documents

    public async Task<bool> AddDefaultValues() {

        // Create a list with accounts
        IList<int> accounts = new List<int> { 
            this.ShopOptions.FortnoxOptions!.SalesAccountSE25.GetValueOrDefault(1000), 
            this.ShopOptions.FortnoxOptions!.SalesAccountSE12.GetValueOrDefault(1000), 
            this.ShopOptions.FortnoxOptions!.SalesAccountSE6.GetValueOrDefault(1000), 
            this.ShopOptions.FortnoxOptions!.SalesAccountSE0.GetValueOrDefault(1000), 
            this.ShopOptions.FortnoxOptions!.SalesAccountEUREVERSEDVAT.GetValueOrDefault(1000), 
            this.ShopOptions.FortnoxOptions!.SalesAccountEUVAT.GetValueOrDefault(1000), 
            this.ShopOptions.FortnoxOptions!.SalesAccountEXPORT.GetValueOrDefault(1000), 
            this.ShopOptions.FortnoxOptions!.SalesAccountSEREVERSEDVAT.GetValueOrDefault(1000), 
            this.ShopOptions.FortnoxOptions!.PurchaseAccount.GetValueOrDefault(1000),
            this.ShopOptions.FortnoxOptions!.StockAccount.GetValueOrDefault(1000),
            this.ShopOptions.FortnoxOptions!.StockChangeAccount.GetValueOrDefault(1000),
        };

        // Add accounts
        foreach(int account in accounts) {
            await this.AddAccount(account);
        }

        // Add a price list
        if (string.IsNullOrEmpty(this.ShopOptions.FortnoxOptions!.PriceList) == false) {

            this.ShopOptions.FortnoxOptions!.PriceList = this.ShopOptions.FortnoxOptions!.PriceList.ToUpper();
            await this.AddPriceList(this.ShopOptions.FortnoxOptions!.PriceList);
        }

        // Return success
        return true;

    } // End of the AddDefaultValues method

    // Add an order
    public async Task<OrderRoot?> AddOrder(OrderModel order) {

        // Terms of delivery
        if(!string.IsNullOrEmpty(order.TermsOfDelivery)) {
            order.TermsOfDelivery = this.ConvertToAlphanumeric(order.TermsOfDelivery, 20).ToUpper();
            await AddTermsOfDelivery(order.TermsOfDelivery);
        }

        // Terms of payment
        if(!string.IsNullOrEmpty(order.TermsOfPayment)) {
            order.TermsOfPayment = this.ConvertToAlphanumeric(order.TermsOfPayment, 20).ToUpper().Replace("-", "");
            await AddTermsOfPayment(order.TermsOfPayment);
        }

        // Way of delivery
        if(!string.IsNullOrEmpty(order.ModeOfDelivery)) {
            order.ModeOfDelivery = this.ConvertToAlphanumeric(order.ModeOfDelivery, 20).ToUpper();
            await AddWayOfDelivery(order.ModeOfDelivery);
        }

        // Mode of payment
        if(!string.IsNullOrEmpty(order.PaymentMethod)) {
            order.PaymentMethod = this.ConvertToAlphanumeric(order.PaymentMethod, 20).ToUpper();
            await AddModeOfPayment(order.PaymentMethod);
        }

        // Currency
        if(!string.IsNullOrEmpty(order.CurrencyCode)) {
            order.CurrencyCode = order.CurrencyCode.ToUpper();
            await AddCurrency(order.CurrencyCode);
        }

        // Upsert the customer
        CustomerRoot? customerRoot = await UpsertCustomer(order);

        // Return if the customer is null
        if (customerRoot == null || customerRoot.Customer == null) {
            return null;
        }

        // Add order rows
        IList<OrderRow> rows = new List<OrderRow>();
        if (order.OrderItems != null) {

            // Add freight
            if(order.FreightSpecification != null && order.FreightSpecification.Count > 0) {
                CultureInfo CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));
                foreach(KeyValuePair<decimal, decimal> Entry in order.FreightSpecification) {
                    
                    order.OrderItems.Add(new OrderItemModel {
                        ProductCode = "FRAKT" + (Entry.Key * 100).ToString("##.##", CurrentCulture),
                        ProductName = "Frakt " + (Entry.Key * 100).ToString("##.##", CurrentCulture) + " % ",
                        UnitPrice = Entry.Value,
                        Quantity = 1M,
                        UnitCode = "st",
                        VatRate = Entry.Key
                    });
                }
            }

            await AddOrderRows(order.OrderItems, rows, customerRoot.Customer);
        }

        // Create an order
        OrderRoot root = new OrderRoot {

            Order = new Order {
                CustomerNumber = customerRoot.Customer.CustomerNumber,
                OrderDate = order.IssueDate != null ? order.IssueDate.GetValueOrDefault().ToString("yyyy-MM-dd") : null,
                DeliveryDate = order.IssueDate != null ? order.IssueDate.GetValueOrDefault().ToString("yyyy-MM-dd") : null,
                ExternalInvoiceReference1 = "FR-" + order.Id.GetValueOrDefault(),
                ExternalInvoiceReference2 = order.Id.GetValueOrDefault(),
                Comments = order.Comment,
                OrderRows = rows,
                Currency = order.CurrencyCode,
                VATIncluded = false
            }
        };

        // Add the order
        FortnoxResponse<OrderRoot> fr = await this.FortnoxClient.Add<OrderRoot>(root, "orders");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Return the order
        return fr.model;

    } // End of the AddOrder method

    // Create an invoice
    public async Task<OrderRoot?> CreateInvoice(string id) {

        // Create an invoice (WHY ORDER COMING BACK)
        FortnoxResponse<OrderRoot> fr = await this.FortnoxClient.Action<OrderRoot>($"orders/{id}/createinvoice");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Return the invoice
        return fr.model;

    } // End of the CreateInvoice method

    // Bookkeep an invoice
    public async Task<InvoiceRoot?> BookkeepInvoice(string id) {

        // Create an invoice
        FortnoxResponse<InvoiceRoot> fr = await this.FortnoxClient.Action<InvoiceRoot>($"invoices/{id}/bookkeep");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Return the invoice
        return fr.model;

    } // End of the BookkeepInvoice method

    // Add a payment for an invoice
    public async Task<InvoicePaymentRoot?> AddInvoicePayment(InvoiceRoot root, string payment_method) {

        // Create a post
        InvoicePaymentRoot post = new InvoicePaymentRoot();
        post.InvoicePayment = new InvoicePayment();
        post.InvoicePayment.InvoiceNumber = Convert.ToInt32(root.Invoice!.DocumentNumber.GetValueOrDefault());
        post.InvoicePayment.Amount = root.Invoice.TotalToPay.GetValueOrDefault(0M);
        post.InvoicePayment.ModeOfPaymentAccount = 1930;
        
        if(payment_method == "Payson") {

            // Set account
            post.InvoicePayment.ModeOfPaymentAccount = 1942;

            // Calculate payson fee
            decimal fee = root.Invoice.TotalToPay.GetValueOrDefault(0M) * 0.0285M;
            fee = fee < 4.5M ? 4.5M : Math.Round(fee, 2, MidpointRounding.ToEven);
            decimal vat = Math.Round(fee * 0.25M, 2, MidpointRounding.ToEven);
            post.InvoicePayment.Amount = root.Invoice.TotalToPay.GetValueOrDefault(0M) - fee - vat;

            // Add write offs
            post.InvoicePayment.WriteOffs = new List<WriteOff> {
                new WriteOff {
                    AccountNumber = 2641,
                    Amount = vat
                },
                new WriteOff {
                    AccountNumber = 6570,
                    Amount = fee
                }
            };
        }
        else if (payment_method == "PayPal") {

            // Set account
            post.InvoicePayment.ModeOfPaymentAccount = 1941;

            // Calculate paypal fee
            decimal fee = (root.Invoice.TotalToPay.GetValueOrDefault(0M) * 0.034M) + 3.25M;
            fee = Math.Round(fee, 2, MidpointRounding.ToEven);
            post.InvoicePayment.Amount = root.Invoice.TotalToPay.GetValueOrDefault(0M) - fee;

            // Add write offs
            post.InvoicePayment.WriteOffs = new List<WriteOff> {
                new WriteOff {
                    AccountNumber = 6570,
                    Amount = fee
                }
            };
        }

        // Add the post
        FortnoxResponse<InvoicePaymentRoot> fr = await this.FortnoxClient.Add<InvoicePaymentRoot>(post, "invoicepayments");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Return the invoice
        return fr.model;

    } // End of the AddInvoicePayment method

    // Bookkeep an invoice payment
    public async Task<InvoicePaymentRoot?> BookkeepInvoicePayment(int id) {

        // Create an invoice
        FortnoxResponse<InvoicePaymentRoot> fr = await this.FortnoxClient.Action<InvoicePaymentRoot>($"invoicepayments/{id.ToString()}/bookkeep");

        // Log error
        await this.Log("[ERR]", fr.error);

        // Return the invoice
        return fr.model;

    } // End of the BookkeepInvoicePayment method

    #endregion

    #region Document rows

    // Add order rows recursively
    private async Task AddOrderRows(IList<OrderItemModel> product_rows, IList<OrderRow> order_rows, Customer customer) {

        // Loop product rows
        foreach (OrderItemModel row in product_rows) {

            // Article, upsert if there is an unique identifier
            ArticleRoot? article_root = null;
            if (!string.IsNullOrEmpty(row.ProductCode)) {
                article_root = await UpsertArticle(row);
            }

            // Add a order row
            order_rows.Add(new OrderRow {

                AccountNumber = row.VatRate != null ? this.GetRevenueAccount(row.VatRate, customer) : this.GetRevenueAccount(0M, customer),
                ArticleNumber = article_root != null && article_root.Article != null ? article_root.Article.ArticleNumber : null,
                Description = this.ConvertToValidName(row.ProductName.GetValueOrDefault(), 50),
                OrderedQuantity = row.Quantity.GetValueOrDefault(0M),
                DeliveredQuantity = row.Quantity.GetValueOrDefault(0M),
                Price = row.UnitPrice.GetValueOrDefault(0M),
                Unit = article_root != null && article_root.Article != null ? article_root.Article.Unit : null
            });

            // Check if there is sub rows
            if (row.SubRows != null && row.SubRows.Count > 0) {
                await AddOrderRows(row.SubRows, order_rows, customer);
            }
        }

    } // End of the AddOrderRows method

    #endregion

    #region Helpers

    // Get an account number
    private int GetPaymentAccountNumber(string modeOfPayment) {

        if(modeOfPayment == "PAYSON") {
            return 1942;
        }
        else if(modeOfPayment == "PAYPAL") {
            return 1941;
        }
        else {
            return 1930;
        }

    } // End of the GetPaymentAccountNumber method

    // Get customer vat type
    private string GetCustomerVatType(Customer customer) {

        // Customer country codes
        string invoice_country_code = string.IsNullOrEmpty(customer.CountryCode) == false ? customer.CountryCode : "SE";
        string delivery_country_code = string.IsNullOrEmpty(customer.DeliveryCountryCode) == false ? customer.DeliveryCountryCode : invoice_country_code;

        // Create the vat type to return
        string vat_type = "";

        if (invoice_country_code == "SE" && delivery_country_code == "SE") {

            if (customer.VATType == "SEREVERSEDVAT") {
                vat_type = "SEREVERSEDVAT";
            }
            else if (customer.VATType == "SEVAT") {
                vat_type = "SEVAT";
            }
            else {
                vat_type = this.ShopOptions.FortnoxOptions!.SalesVatTypeSE.GetValueOrDefault();
            }
        }
        else if (customer.VATNumber != null && this.IsCountryCodeEU(invoice_country_code) && this.IsCountryCodeEU(delivery_country_code)) {
            vat_type = "EUREVERSEDVAT";
        }
        else if (customer.VATNumber == null && this.IsCountryCodeEU(invoice_country_code) && this.IsCountryCodeEU(delivery_country_code)) {
            vat_type = "EUVAT";
        }
        else {
            vat_type = "EXPORT";
        }

        // Return the vat type
        return vat_type;

    } // End of the GetCustomerVatType method

    // Get a default sales account for an article
    private int GetArticleSalesAccount(decimal? vat_rate) {

        // Create the account to return
        int account = this.ShopOptions.FortnoxOptions!.SalesAccountSE0.GetValueOrDefault();

        if (vat_rate == 0.25M) {
            account = this.ShopOptions.FortnoxOptions!.SalesAccountSE25.GetValueOrDefault();
        }
        else if (vat_rate == 0.12M) {
            account = this.ShopOptions.FortnoxOptions!.SalesAccountSE12.GetValueOrDefault();
        }
        else if (vat_rate == 0.06M) {
            account = this.ShopOptions.FortnoxOptions!.SalesAccountSE6.GetValueOrDefault();
        }

        // Return the account
        return account;

    } // End of the GetArticleSalesAccount method

    // Get a revenue account
    private int GetRevenueAccount(decimal? vat_rate, Customer customer) {

        // Customer country codes
        string invoice_country_code = string.IsNullOrEmpty(customer.CountryCode) == false ? customer.CountryCode : "SE";
        string delivery_country_code = string.IsNullOrEmpty(customer.DeliveryCountryCode) == false ? customer.DeliveryCountryCode : invoice_country_code;

        // Create a swedish account to return
        int account = this.ShopOptions.FortnoxOptions!.SalesAccountSE0.GetValueOrDefault(1000);
        if (vat_rate == 0.25M) {
            account = this.ShopOptions.FortnoxOptions!.SalesAccountSE25.GetValueOrDefault(1000);
        }
        else if (vat_rate == 0.12M) {
            account = this.ShopOptions.FortnoxOptions!.SalesAccountSE12.GetValueOrDefault(1000);
        }
        else if (vat_rate == 0.06M) {
            account = this.ShopOptions.FortnoxOptions!.SalesAccountSE6.GetValueOrDefault(1000);
        }

        // Check if we should use another account
        if (vat_rate == 0.00M && delivery_country_code != "SE" && this.IsCountryCodeEU(delivery_country_code)) {
            account = this.ShopOptions.FortnoxOptions!.SalesAccountEUREVERSEDVAT.GetValueOrDefault(1000);
        }
        else if (vat_rate == 0.00M && delivery_country_code != "SE" && !this.IsCountryCodeEU(delivery_country_code)) {
            account = this.ShopOptions.FortnoxOptions!.SalesAccountEXPORT.GetValueOrDefault(1000);
        }

        // Return an account
        return account;

    } // End of the getRevenueAccount method

    // Check if the country code represents a EU-country
    private bool IsCountryCodeEU(string country_code) {

        if (country_code == "BE") { return true; }
        if (country_code == "BG") { return true; }
        if (country_code == "CZ") { return true; }
        if (country_code == "DK") { return true; }
        if (country_code == "DE") { return true; }
        if (country_code == "EE") { return true; }
        if (country_code == "IE") { return true; }
        if (country_code == "EL") { return true; }
        if (country_code == "ES") { return true; }
        if (country_code == "FR") { return true; }
        if (country_code == "HR") { return true; }
        if (country_code == "IT") { return true; }
        if (country_code == "CY") { return true; }
        if (country_code == "LV") { return true; }
        if (country_code == "LT") { return true; }
        if (country_code == "LU") { return true; }
        if (country_code == "HU") { return true; }
        if (country_code == "MT") { return true; }
        if (country_code == "NL") { return true; }
        if (country_code == "AT") { return true; }
        if (country_code == "PL") { return true; }
        if (country_code == "PT") { return true; }
        if (country_code == "RO") { return true; }
        if (country_code == "SI") { return true; }
        if (country_code == "SK") { return true; }
        if (country_code == "FI") { return true; }
        if (country_code == "SE") { return true; }
        else { return false; }

    } // End of the IsCountryCodeEU method

    // Convert a word to alpha numeric characters
    private string ConvertToAlphanumeric(string word, int maxLength) {

        // Check if we should truncate the string
        word = word.Length > maxLength ? word.Substring(0, maxLength): word;

        // Turn the word into latin characters
        word = word.Unidecode();

        // Modify the word
        word = word.Replace("å", "a");
        word = word.Replace("ä", "a");
        word = word.Replace("ö", "o");
        word = word.Replace("à", "a");
        word = word.Replace("á", "a");
        word = word.Replace("é", "e");
        word = word.Replace("Å", "A");
        word = word.Replace("Ä", "A");
        word = word.Replace("Ö", "O");
        word = word.Replace("À", "A");
        word = word.Replace("Á", "A");
        word = word.Replace("É", "E");
        word = Regex.Replace(word, "[^0-9a-zA-Z-]+", "-");

        // Return the word
        return word;

    } // End of the ConvertToAlphanumeric method

    private string ConvertToValidCharacters(string word, int maxLength) {

        // Get valid characters
        word = Regex.Replace(word, @"[^\p{L}’\\\{0308}\{030a}a-zåäöéáœæøüA-ZÅÄÖÉÁÜŒÆØ0-9 –:\.`´’,;\^¤#%§£$€¢¥©™°&\/\(\)=\+\-\*_\!?²³®½\@\{00a0}\n\r]+", "");

        return word.Length > maxLength ? word.Substring(0, maxLength): word;

    } // End of the ConvertToValidCharacters method

    // Convert a text to a valid name
    private string ConvertToValidName(string word, int maxLength) {

        // Get avalid name
        word = Regex.Replace(word, "[^0-9a-zA-Z-,()åäöÅÄÖ]+", "");

        return word.Length > maxLength ? word.Substring(0, maxLength): word;

    } // End of the ConvertToValidName method

    #endregion

    #region Logging

    // Clear log
    public void ClearLog() {

        if(System.IO.File.Exists(this.LogFile)) {
            System.IO.File.Delete(this.LogFile);
        }

    } // End of the ClearLog method

    // Get log
    public async Task<string> GetLog() {

        string log = "";
        if(System.IO.File.Exists(this.LogFile)) {
            log =  await System.IO.File.ReadAllTextAsync(this.LogFile, Encoding.UTF8);
        }
        
        // Return log
        return log;
        
    } // End of the GetLog method

    // Append a log line
    // [START], [DBG], [INF], [WRN], [ERR], [END]
    public async Task Log(string type = "[DBG]", string? message = null) {

        if(!string.IsNullOrEmpty(message)) {
            await System.IO.File.AppendAllTextAsync(this.LogFile, DateTime.UtcNow.ToString("o") + $" {type} " + message + Environment.NewLine);
        }
        
    } // End of the LogError method

    #endregion

} // End of the class
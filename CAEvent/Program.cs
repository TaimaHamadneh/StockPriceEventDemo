
var stock = new Stock("Amazon");
stock.Price = 100;

stock.onPriceChanged += (Stock stock, decimal oldPrice)=>
{
    string result = "";
    if (stock.Price > oldPrice)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        result = "up";

    }
    else if (oldPrice > stock.Price)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        result = "down";
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        result = "no changes";

    }
    Console.WriteLine($"${stock.Name}  :  ${stock.Price}   => {result}");
    Console.ResetColor();

};


Console.WriteLine($"Stock before changing: ${stock.Price}");
stock.ChangeStockPriceBy(0.10m);
stock.ChangeStockPriceBy(0m);
stock.ChangeStockPriceBy(-0.05m);
Console.WriteLine($"Final stock price: ${stock.Price}");


public delegate void StockPriceChangeHandler(Stock stock, decimal oldPrice);

public class Stock
{
    private string name;
    private decimal price;

    public event StockPriceChangeHandler onPriceChanged;// declaration 

    public string Name => this.name;

    public decimal Price { get => this.price; set=> this.price = value; }

    public Stock(string stockname)
    {
        this.name = stockname;
    }
    public void ChangeStockPriceBy(decimal percent)
    {
        decimal oldPrice = this.price;
        this.price += Math.Round(this.Price * percent, 2);
        if(onPriceChanged != null)// make sure there is subsicribers
        {
            onPriceChanged(this, oldPrice);//Firing Event/ Puplishing Event;
        }
    }
}
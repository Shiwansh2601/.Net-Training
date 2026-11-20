public interface IPrinter  //   Our Target interface
{
    void Print();
}
public class OldPrinter   // Adaptee
{
    public void PrintDocument()
    {
        Console.WriteLine("Printing document...");
    }
}
public class PrinterAdapter : IPrinter  // Adapter
{
    private OldPrinter printer;

    public PrinterAdapter(OldPrinter printer)
    {
        this.printer = printer;
    }

    public void Print()
    {
        printer.PrintDocument();
    }
}
class Program  // Client
{
    static void Main()
    {
        OldPrinter oldPrinter = new OldPrinter();

        IPrinter printer = new PrinterAdapter(oldPrinter);

        printer.Print();
    }
}
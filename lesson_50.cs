namespace lesson_50;
class BankAccount
{
    private int balance=1000;

    public void ShowModel()
    {
        Console.WriteLine(balance);
    }

    protected string secretCode = "A23L45R";
}

class Money : BankAccount
{
    public void ShowCode()
    {
        Console.WriteLine(secretCode);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Access Modifiers
        
        BankAccount myMoney = new BankAccount();
        myMoney.ShowModel();
        
        Money code = new Money();   
        code.ShowCode();
        
        
        
    }
    
    //public
    //private
    //protected
    //internal
    //protected-internal
    //private-protected
}
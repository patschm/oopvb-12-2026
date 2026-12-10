using TheFirm;

namespace CSVErsion;

internal class Program
{
    static void Main(string[] args)
    {
        ACME acme = new ACME();
        Brian brian = new Brian();
        Erik erik = new Erik();
        acme.Hire(brian);
        acme.Hire(erik);

        acme.StartProducing();
    }
}

using SRJ.DVDCentral.UIConsole;

public class Program
{
    private static void Main(string[] args)
    {
        string user = "Steven J.";
        string hubAddress = "https://fvtcdp.azurewebsites.net/Bingohub";
        hubAddress = "https://localhost:7140/dvdcentralhub";

        string operation = DrawMenu();

        var signalRClient = new SignalRClient(hubAddress);

        while (operation != "x")
        {
            switch (operation)
            {
                case "c":
                    signalRClient.ConnectToChannel(user);
                    break;
                case "s":
                    Console.WriteLine("Message?");
                    string message = Console.ReadLine();
                    signalRClient.SendMessageToChannel(user, message);
                    break;
                default:
                    Console.WriteLine("Invalid operation.");
                    break;
            }
            operation = DrawMenu();
        }
        signalRClient.Stop();
    }

    private static string DrawMenu()
    {
        Console.WriteLine("Which operation do you wish to perform?");
        Console.WriteLine("Connect to Channel (c)");
        Console.WriteLine("Send a message to Channel (s)");
        Console.WriteLine("Exit (x)");

        return Console.ReadLine();
    }
}
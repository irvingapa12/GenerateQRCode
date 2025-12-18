using QRCoder;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Windows.Forms;

public class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        string programName = "Generate QR Code";
        Console.WriteLine($"{programName} App!");

        try
        {
            string validatedInputLink = ReadValidUrl();
            string filePath = SetPathLocation();

            GenerateQRCode(validatedInputLink, filePath);

            Console.WriteLine($"QR Code generated successfully at: {filePath}");
        }
        catch (OperationCanceledException ex)
        {
            Console.WriteLine("Operation canceled by user.");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("Access denied.");
            Console.WriteLine(ex.Message);
        }
        catch (IOException ex)
        {
            Console.WriteLine("File system error.");
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected error:");
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }

    public static string ReadValidUrl()
    {
        while (true)
        {
            Console.WriteLine("Enter the Web Site URL to generate the QR Code:");
            string userInputLink = Console.ReadLine() ?? string.Empty;

            if (!Uri.TryCreate(userInputLink, UriKind.Absolute, out Uri? validatedInputLink))
                throw new ArgumentException("Invalid URL format.");

            return validatedInputLink.ToString().Trim();
        }
    }
    public static void GenerateQRCode(string validatedInputLink, string filePath)
    {
        using QRCodeGenerator generator = new QRCodeGenerator();
        using QRCodeData qrCodeData = generator.CreateQrCode(validatedInputLink, QRCodeGenerator.ECCLevel.Q);
        using PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);

        byte[] qrCodeBytes = qrCode.GetGraphic(30);
        File.WriteAllBytes(filePath, qrCodeBytes);
    }
    public static string SetPathLocation()
    {
        using SaveFileDialog dialog = new SaveFileDialog
        {
            Title = "QR Code",
            Filter = "PNG Image (*.png)|*.png",
            FileName = "QR_Code.png",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            throw new OperationCanceledException("User canceled file selection.");

        return dialog.FileName;

    }
}
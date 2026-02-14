namespace VMS_Controller
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // Enable test mode with --test argument
            if (args.Length > 0 && args[0] == "--test")
            {
                RunTests();
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }

        static void RunTests()
        {
            try
            {
                Console.WriteLine("VMS Controller - Format Tests\n");
                
                // Run MBI converter tests
                Tests.MbiConverterTest.TestRoundTrip();
                Tests.MbiConverterTest.TestFileOperations();
                
                // Run AnimationBuilder tests
                Tests.AnimationBuilderTest.RunAllTests();
                
                Console.WriteLine("\n✓ All tests passed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Test failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                Environment.Exit(1);
            }
        }
    }
}

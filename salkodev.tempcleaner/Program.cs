namespace salkodev.tempcleaner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Temp folder clean-up utility");

			try
			{
				var temp = Environment.GetEnvironmentVariable("TEMP");
				if(string.IsNullOrEmpty(temp) )
				{
					return;
				}

				var cleaner = new TempCleaner();
				cleaner.Perform(temp);

			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
			}

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace salkodev.tempcleaner
{
	class TempCleaner
	{
		public const string DONT_REMOVE_FILE= "salkodev.tempcleaner.dont_remove_this_folder";

		public const int DAYS_AGE = 7;

		public const string REPORT_FILE_NAME = "salkodev.tempcleaner.report.txt";

		public TempCleaner() 
		{ 
		}

		public void Perform(string tempFolder)
		{
			//знайти всі файли, та папки, старіше за 7 днів та видалити, крім тих,
			//де всередині буде файл-сигнал "do_not_remove"

			var now = DateTime.Now;

			var files = Directory.GetFiles(tempFolder);

			int deletedFiles = 0;
			int deletedFolders = 0;

			foreach (var fn in files)
			{
				var fi = new FileInfo(fn);
				var diff = now - fi.LastWriteTime;
				if (diff.TotalDays > DAYS_AGE)
				{
					if (_DeleteFile(fn))
						deletedFiles++;
				}
			}

			var dirs = Directory.GetDirectories(tempFolder);
			foreach (var dir in dirs)
			{
				var dirInfo = new DirectoryInfo(dir);
				var diff = now - dirInfo.CreationTime;
				
				if(diff.TotalDays > DAYS_AGE)
				{
					if (_DeleteFolder(dir))
					{
						deletedFolders++;
					}
				}
			}

			_WriteReport(tempFolder, deletedFiles, deletedFolders);


		}//Perform

		void _WriteReport(string tempFolder, int deletedFiles, int deletedFolders)
		{
			var lines = new List<string>();
			lines.Add($"SalkoDev.Temp Cleaner utility");
			lines.Add($"{DateTime.Now}");

			bool somethingDeleted = false;

			if (deletedFiles > 0)
			{
				lines.Add($"Removed temp files: {deletedFiles}");
				somethingDeleted = true;
			}

			if (deletedFolders > 0)
			{
				lines.Add($"Removed temp folders: {deletedFolders}");
				somethingDeleted = true;
			}

			if (!somethingDeleted)
			{
				lines.Add($"Nothing to remove in {tempFolder}");
			}

			var reportFileName = Path.Combine(tempFolder, REPORT_FILE_NAME);

			File.WriteAllLines(reportFileName, lines.ToArray());
		}

		bool _DontRemove(string folder)
		{
			var fn = Path.Combine(folder, DONT_REMOVE_FILE);
			if (File.Exists(fn))
				return true;

			return false;
		}

		bool _DeleteFolder(string dir)
		{
			try
			{
				//перевірка чи є там маячок щоб не видаляти
				if (_DontRemove(dir))
					return false;

				Directory.Delete(dir, true);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		bool _DeleteFile(string fileName)
		{
			try
			{
				File.Delete(fileName);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}

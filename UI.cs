using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileDownloader
{
    class UI
    {
        public void ShowDownloadCompleteMessage(string fileName)
        {
            Console.WriteLine($"Download of {fileName} completed!");
        }
    }
}

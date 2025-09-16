using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileDownloader
{
    class FileDownloader
    {

        //1. Declare a delegate
        public delegate void DownloadCompletedHandler(string fileName);

        //2. Declare an event of the delegate type
        public event DownloadCompletedHandler DownloadCompleted;

        public void StartDownload(string fileName)
        {
            // Simulate download process
            Console.WriteLine($"Downloading {fileName}...");
            Thread.Sleep(2000); // Simulate download
            // 3. Raise the event
            OnDownloadCompleted(fileName);

        }

        protected virtual void OnDownloadCompleted(string fileName)
        {
            DownloadCompleted?.Invoke(fileName);
        }
    }
}

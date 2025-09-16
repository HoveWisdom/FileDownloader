using System.Data;

namespace FileDownloader
{
    class Program
    {
        static void Main()
        {
            FileDownloader downloader = new FileDownloader();
            UI ui = new UI();

            //4. Subscribe to the event
            downloader.DownloadCompleted += ui.ShowDownloadCompleteMessage;

        }
    }

}

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Media.Imaging;

namespace ImageViewer
{
    public class ImageItem
    {
        public string Name { get; set; } = "";
        public BitmapImage Image { get; set; } = null!;
    }

    public record LoadProgress(int LoadedCount, int TotalCount, ImageItem? Img);

    public static class ImageLoader
    {
        private static readonly string[] ACCEPTED_FILE_EXTENSIONS = { ".png", ".jpg", ".jpeg" } ;

        public static async Task<List<ImageItem>> LoadImagesAsync(string folderPath, IProgress<LoadProgress>? progress = null)
        {
            if (!Directory.Exists(folderPath))
                return [];

            List<string> files = [];
            foreach (var file in Directory.EnumerateFiles(folderPath))
            {
                if (ACCEPTED_FILE_EXTENSIONS.Contains(Path.GetExtension(file)))
                    files.Add(file);
            }
            int total = files.Count;

            var results = new ConcurrentBag<ImageItem>();
            int counter = 0;

            await Parallel.ForEachAsync(files, async (file, token) =>
            {
                if (token.IsCancellationRequested)
                    return;

                ImageItem? image = LoadImage(file);
                if (image != null)
                {
                    results.Add(image);
                }
                int c = Interlocked.Increment(ref counter);
                progress?.Report(new LoadProgress(c, total, image));
            });

            return [.. results];
        }

        public static ImageItem? LoadImage(string fileName)
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(fileName);
                bitmap.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
                bitmap.EndInit();
                bitmap.Freeze();

                return new ImageItem
                {
                    Name = Path.GetFileName(fileName),
                    Image = bitmap
                };
            }
            catch
            {
                return null;
            }
        }
    }
}

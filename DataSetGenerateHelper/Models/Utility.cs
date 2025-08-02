using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using OpenCvSharp.WpfExtensions;



namespace DataSetGenerateHelper.Models
{
    public class Utility
    {
        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static bool ShowOKorCancelBox(string message)
        {
            MessageBoxResult result = MessageBox.Show(message, "確認", MessageBoxButton.OKCancel);

            if (result == MessageBoxResult.OK)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public static BitmapImage ConvertMatToBitmapImage(Mat mat)
        {
            // MatをBitmapSourceに変換
            var bitmapSource = mat.ToBitmapSource();

            // BitmapSourceをBitmapImageに変換
            BitmapImage bitmapImage = BitmapSourceToBitmapImage(bitmapSource);

            return bitmapImage;
        }


        public static BitmapImage BitmapSourceToBitmapImage(System.Windows.Media.Imaging.BitmapSource bitmapSource)
        {
            using (System.IO.MemoryStream memoryStream = new System.IO.MemoryStream())
            {
                // BitmapSourceをストリームに保存
                PngBitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
                encoder.Save(memoryStream);

                // ストリームをBitmapImageに変換
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memoryStream;
                bitmapImage.EndInit();

                return bitmapImage;
            }
        }


    }
}

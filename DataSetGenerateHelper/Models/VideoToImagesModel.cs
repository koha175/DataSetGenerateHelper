using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.IO;
using System.Diagnostics;
using Reactive.Bindings;
using System.Windows.Controls;
using System.Windows.Threading;
using System;
using System.Windows.Media;
using System.Windows;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Media.Media3D;
using System.Reactive.Concurrency;
using MS.WindowsAPICodePack.Internal;
using System.Runtime.CompilerServices;
using Emgu.CV;
using Emgu.CV.CvEnum;
using DataSetGenerateHelper.Models;
using OpenCvSharp.WpfExtensions;
using DataSetGenerateHelper.Views;



namespace DataSetGenerateHelper.Models
{
    public class VideoToImagesModel : BindableBase
    {
        private static readonly VideoToImagesModel videoToImagesModelInstance = new VideoToImagesModel();
        public static VideoToImagesModel VideoToImagesModelInstance { get { return videoToImagesModelInstance; } }


        private BitmapSource _displayImage;
        public BitmapSource DisplayImage
        {
            get { return _displayImage; }
            set { SetProperty(ref _displayImage, value); }
        }

        private VideoCapture _currentVideoCapture;
        private List<TrimmableData> _trimmableDataList;

        private double _fps;
        public double Fps
        {
            get { return _fps; }
            set { SetProperty(ref _fps, value); }
        }

        private double _frameCount;
        public double FrameCount
        {
            get { return _frameCount; }
            set { SetProperty(ref _frameCount, value); }
        }

        private double _frameWidth;
        public double FrameWidth
        {
            get { return _frameWidth; }
            set { SetProperty(ref _frameWidth, value); }
        }

        private double _frameHeight;
        public double FrameHeight
        {
            get { return _frameHeight; }
            set { SetProperty(ref _frameHeight, value); }
        }

        private string _videoFilePath;
        public string VideoFilePath
        {
            get { return this._videoFilePath; }
            set 
            { 
                SetProperty(ref this._videoFilePath, value);
                if (this._videoFilePath != "" && this.OutputFolderPath != "")
                {
                    this.CanExecute = true;
                }
            }
        }

        private string _outputFolderPath;
        public string OutputFolderPath
        {
            get { return this._outputFolderPath; }
            set 
            { 
                SetProperty(ref _outputFolderPath, value);
                if (this._videoFilePath != "" && this.OutputFolderPath != "")
                {
                    this.CanExecute = true;
                }
            }
        }

        private int _beginFrameID;

        public int BeginFrameID
        {
            get { return this._beginFrameID; }
            set { SetProperty(ref _beginFrameID, value); }
        }

        private int _endFrameID;
        public int EndFrameID
        {
            get { return this._endFrameID; }
            set { SetProperty(ref _endFrameID, value); }
        }

        private int _sliderCurrentID;
        public int SliderCurrentID
        {
            get { return this._sliderCurrentID; }
            set
            {
                SetProperty(ref _sliderCurrentID, value);
                if (this.VideoFilePath != "")
                {
                    UpdateLoadFrame(this.SliderCurrentID);
                }
            }
        }

        private int _frameInterval;
        public int FrameInterval
        {
            get { return this._frameInterval; }
            set 
            {
                SetProperty(ref _frameInterval, value); 
            }
        }

        private CancellationTokenSource _cancellationToken;

        private bool _useGPU;
        public bool UseGPU
        {
            get { return _useGPU; }
            set 
            { 
                SetProperty(ref _useGPU, value);
                if (_useGPU)
                {
                    this.GPUText = "あり";
                }
                else
                {
                    this.GPUText = "なし";
                }
            }
        }

        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        private bool _canSetVideoPath;
        public bool CanSetVideoPath
        {
            get { return _canSetVideoPath; }
            set { SetProperty(ref _canSetVideoPath, value); }
        }

        private bool _canSetFolderPath;
        public bool CanSetFolderPath
        {
            get { return _canSetFolderPath; }
            set { SetProperty(ref _canSetFolderPath, value); }
        }

        private string _gpuText;
        public string GPUText
        {
            get { return _gpuText; }
            set { SetProperty(ref _gpuText, value); }
        }

        private Process _executeProcess;
        public Process ExecuteProcess { get { return _executeProcess; } }

        public bool IsInterruput { get; set; }

        public VideoToImagesModel()
        {
            this._outputFolderPath = "";
            this._videoFilePath = "";
            this._sliderCurrentID = 0;
            this._currentVideoCapture = new VideoCapture();
            this._trimmableDataList = new List<TrimmableData>();
            this._cancellationToken = new CancellationTokenSource();
            this._useGPU = true;
            this._executeProcess = new Process();
            this.IsInterruput = false;
            this._canExecute = false;
            this.CanSetVideoPath = true;
            this.CanSetFolderPath = true;
            this._frameInterval = 10;
            this._fps = 0;
            this._frameCount = 0;
            this._frameWidth = 0;
            this._frameHeight = 0;
            this.GPUText = "あり";
        }


        public async void ReadVideoPath()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Video Files (*.mp4;*.mkv;*.avi)|*.mp4;*.mkv;*.avi|All Files (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string absolutePath = dialog.FileName;
                    this.VideoFilePath = Path.GetFullPath(absolutePath);
                    this._currentVideoCapture = new VideoCapture(absolutePath);
                    if (_currentVideoCapture == null)
                        throw new Exception("ビデオにアクセスできません");
                    ReadVideoProperty();
                    int firstID = 0;
                    await UpdateLoadFrame(firstID);
                }
                catch (Exception ex)
                {
                    Utility.ShowError(ex.Message);
                }

            }
        }

        private void ReadVideoProperty()
        {
            if (!this._currentVideoCapture.IsOpened)
            {
                Utility.ShowError("動画にアクセスできませんでした。");
            }
            this._currentVideoCapture.Set(CapProp.PosFrames, 0);
            this.Fps = this._currentVideoCapture.Get(CapProp.Fps);
            this.FrameCount = this._currentVideoCapture.Get(CapProp.FrameCount);
            this.FrameWidth = this._currentVideoCapture.Get(CapProp.FrameWidth);
            this.FrameHeight = this._currentVideoCapture.Get(CapProp.FrameHeight);
            this.BeginFrameID = 0;
            this.EndFrameID = (int)this.FrameCount - 1;

            for (int i = 0; i < this.FrameCount; i++)
            {
                TrimmableData data = new TrimmableData();
                data.ID = i;
                data.TrimmingWidth = this.FrameWidth;
                data.TrimmingHeight = this.FrameHeight;
                this._trimmableDataList.Add(data);
            }

        }

        private async Task<bool> UpdateLoadFrame(int currentID)
        {
            this._currentVideoCapture.Set(CapProp.PosFrames, currentID);
            using (Mat mat = new Mat())
            {
                if (!_currentVideoCapture.Read(mat) || mat.IsEmpty) // フレームが読めなかった場合
                {
                    return false;
                }
                Bitmap bitmap = mat.ToBitmap();
                if (bitmap == null)
                    return false;
                BitmapSource bitmapSource = bitmap.ToBitmapSource();
                this.DisplayImage = bitmapSource;
            }
            return true;
        }

        public void ReadOutputFolderPath()
        {
            OpenFolderDialog dialog = new OpenFolderDialog();
            dialog.Title = "出力先フォルダを選択してください";
            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                this.OutputFolderPath = dialog.FolderName;
            }
            else if (result == null)
            {
                Utility.ShowError("フォルダが参照できませんでした");
            }
            else
            {
            }

        }

        public void AddFrame()
        {
            if (SliderCurrentID + 1 > this.EndFrameID)
                return;
            this.SliderCurrentID++;
        }
        public void SubFrame()
        {
            if (this.SliderCurrentID - 1! < 0)
                return;
            this.SliderCurrentID--;

        }

        public async void ExecuteVideoToImage()
        {
            bool userResult = Utility.ShowOKorCancelBox("実行してもよろしいですか");
            if (userResult == true)
            {
                ProgressWindow progressWindow = new ProgressWindow();
                progressWindow.Show();

                this.CanExecute = false;
                this.CanSetVideoPath = false;
                this.CanSetFolderPath = false;

                bool executeResult = await ExtractFrames(this.VideoFilePath, this.OutputFolderPath, (int)(this.Fps/this.FrameInterval), this._cancellationToken.Token);
                
                if (executeResult == true && this.IsInterruput == false)
                {
                    progressWindow.Close();
                    Utility.ShowInfo("フレームの切り出しに成功しました");
                }
                else if(executeResult == false) 
                {
                    progressWindow.Close();
                    Utility.ShowError("フレームの切り出しに失敗しました");
                    this._cancellationToken.Cancel();
                }
                else
                {
                    progressWindow.Close();
                    Utility.ShowInfo("フレームの切り出しを中断しました");
                    this.IsInterruput = false;
                }
                this.CanExecute = true;
                this.CanSetVideoPath = true;
                this.CanSetFolderPath = true;
            }
            else
            {
                Utility.ShowInfo("実行を中断しました");
            }

        }


        public async Task<bool> ExtractFrames(string videoPath, string outputDir, int fps, CancellationToken cancellationToken)
        {
            // ffmpeg.exeの相対パス
            string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");

            if (!File.Exists(ffmpegPath))
            {
                Console.WriteLine("ffmpeg.exe が見つかりません。");
                Utility.ShowError("ffmpeg.exe が見つかりません。");
                return false;
            }

            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            // FFmpegの引数設定
            string arguments = $"-i \"{videoPath}\" -vf fps={fps} -threads 2 \"{Path.Combine(outputDir, "frame_%03d.png")}\"";
            
            if (this.UseGPU == true)
            {
                arguments = $"-hwaccel cuda  -i \"{videoPath}\" -vf \"fps={fps}\" -threads 2  \"{outputDir}\\frame_%03d.png\"";
            }


            // プロセスの設定
            var startInfo = new ProcessStartInfo
            {
                FileName = ffmpegPath,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            this._executeProcess = new Process();
            this._executeProcess.StartInfo = startInfo;
            this._executeProcess.Start();

            Task<string> errorOutputTask = this._executeProcess.StandardError.ReadToEndAsync();

            //プロセス終了を待機するtaskを開始
            Task waitForExitTask = Task.Run(() =>
            {
                this._executeProcess.WaitForExit();
            });

            //キャンセル要求が発生した際の処理
            Task cancellationTask = Task.Run(() =>
            {
                cancellationToken.WaitHandle.WaitOne();
                if (!this._executeProcess.HasExited)
                {
                    this._executeProcess.Kill();
                }
            });

            await Task.WhenAny(waitForExitTask, cancellationTask);

            if (cancellationToken.IsCancellationRequested)
            {
                Utility.ShowInfo("処理がキャンセルされました");
                return false;
            }

            string output = await errorOutputTask; // FFmpegの出力を取得
            return true;
            
        }


    }


    //Windowに表示する画像用のデータクラス
    public class TrimmableData
    {
        public int ID { get; set; }
        public double TrimmingWidth { get; set; }
        public double TrimmingHeight { get; set; }
    }

}

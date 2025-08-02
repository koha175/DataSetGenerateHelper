using Reactive.Bindings;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using DataSetGenerateHelper.Models;
using Reactive.Bindings.Extensions;
using Emgu.CV.PhaseUnwrapping;

namespace DataSetGenerateHelper.ViewModels
{
    public class VideoToImagesViewModel
    {

        public ReactivePropertySlim<BitmapSource> DisplayImage {  get; set; }

        public ReactiveProperty<string> VideoPath { get; set; }
        public ReactiveProperty<string> FolderPath { get; set; }
        public ReactivePropertySlim<int> CurrentSliderValue {  get; set; }
        public ReactiveProperty<int> EndFrameID { get; set; }
        public ReactiveProperty<int> FrameInterval { get; set; }

        public ReactivePropertySlim<bool> CanExecute { get; set; }

        public ReactivePropertySlim<bool> CanSetVideoPath { get; set; }
        public ReactivePropertySlim<bool> CanSetFolderPath { get; set; }
        public ReactivePropertySlim<double> FPS {  get; set; }

        public ReactivePropertySlim<double> FrameCount { get; set; }

        public ReactivePropertySlim<bool> IsUseGPU { get; set; }

        public ReactivePropertySlim<string> GPUText { get; set; }

        public ReactiveCommand ReadVideoCommand { get; set; }
        public ReactiveCommand OutputFolderCommand { get; set; }

        public ReactiveCommand RightRowCommand { get; set; }
        public ReactiveCommand LeftRowCommand { get; set; }

        public ReactiveCommand ExecuteVideoToImageCommand { get; set; }


        public VideoToImagesViewModel()
        {
            VideoToImagesModel videoToImagesModel = VideoToImagesModel.VideoToImagesModelInstance;
            this.DisplayImage = new ReactivePropertySlim<BitmapSource>();
            this.DisplayImage = videoToImagesModel.ToReactivePropertySlimAsSynchronized(x=> x.DisplayImage);

            this.VideoPath = new ReactiveProperty<string>();
            this.VideoPath = videoToImagesModel.ToReactivePropertyAsSynchronized(x=> x.VideoFilePath);

            this.FolderPath = new ReactiveProperty<string>();
            this.FolderPath = videoToImagesModel.ToReactivePropertyAsSynchronized(x => x.OutputFolderPath);

            this.CurrentSliderValue = new ReactivePropertySlim<int>();
            this.CurrentSliderValue = videoToImagesModel.ToReactivePropertySlimAsSynchronized(x=>x.SliderCurrentID);

            this.EndFrameID = new ReactiveProperty<int>();
            this.EndFrameID = videoToImagesModel.ToReactivePropertyAsSynchronized(x=> x.EndFrameID);

            this.FrameInterval = new ReactiveProperty<int>();
            this.FrameInterval = videoToImagesModel.ToReactivePropertyAsSynchronized(x => x.FrameInterval);

            this.CanExecute = new ReactivePropertySlim<bool>();
            this.CanExecute = videoToImagesModel.ToReactivePropertySlimAsSynchronized(x => x.CanExecute);

            this.CanSetVideoPath = new ReactivePropertySlim<bool>();
            this.CanSetVideoPath = videoToImagesModel.ToReactivePropertySlimAsSynchronized(x => x.CanSetVideoPath);

            this.CanSetFolderPath = new ReactivePropertySlim<bool>();
            this.CanSetFolderPath = videoToImagesModel.ToReactivePropertySlimAsSynchronized(x => x.CanSetFolderPath);
            
            this.IsUseGPU = new ReactivePropertySlim<bool>();
            this.IsUseGPU = videoToImagesModel.ToReactivePropertySlimAsSynchronized(x => x.UseGPU);

            this.GPUText = new ReactivePropertySlim<string>();
            this.GPUText = videoToImagesModel.ToReactivePropertySlimAsSynchronized(x => x.GPUText);

            this.FPS = new ReactivePropertySlim<double>();
            this.FPS = videoToImagesModel.ToReactivePropertySlimAsSynchronized(x => x.Fps);

            this.FrameCount = new ReactivePropertySlim<double>();
            this.FrameCount = videoToImagesModel.ToReactivePropertySlimAsSynchronized(x => x.FrameCount);

            //コマンド
            this.ReadVideoCommand = new ReactiveCommand();
            this.ReadVideoCommand.Subscribe(_ =>videoToImagesModel.ReadVideoPath());
            
            this.OutputFolderCommand = new ReactiveCommand();
            this.OutputFolderCommand.Subscribe(_=> videoToImagesModel.ReadOutputFolderPath());

            this.RightRowCommand = new ReactiveCommand();
            this.RightRowCommand.Subscribe(_ => videoToImagesModel.AddFrame());

            this.LeftRowCommand = new ReactiveCommand();
            this.LeftRowCommand.Subscribe(_=> videoToImagesModel.SubFrame());

            this.ExecuteVideoToImageCommand = new ReactiveCommand();
            this.ExecuteVideoToImageCommand.Subscribe(_=> videoToImagesModel.ExecuteVideoToImage()); 

        }

    }
}

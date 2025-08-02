using Reactive.Bindings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DataSetGenerateHelper.ViewModels
{
    public class MainViewModel
    {
        public SequenceFileNameViewModel SequenceFileNameVM { get; set; }

        public VideoToImagesViewModel VideoToImagesVM { get; set; }

        public ReactiveProperty<string> VersionTitle { get; set; }

        public MainViewModel()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            Version version = assembly.GetName().Version;
            this.VersionTitle = new ReactiveProperty<string>("DataSetGenerateHelper " + version.ToString());

            this.SequenceFileNameVM = new SequenceFileNameViewModel();
            this.VideoToImagesVM = new VideoToImagesViewModel();

        }
    }
}

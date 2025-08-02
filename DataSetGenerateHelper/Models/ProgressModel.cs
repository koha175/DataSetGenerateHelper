using DataSetGenerateHelper.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataSetGenerateHelper.Models
{
    public class ProgressModel
    {
        private ProgressWindow _progressWindow;

        public ProgressModel(ProgressWindow progressWindow)
        {
            _progressWindow = progressWindow;
        }

        public void Interruption()
        {
            VideoToImagesModel videoToImagesModel = VideoToImagesModel.VideoToImagesModelInstance;
            videoToImagesModel.ExecuteProcess.Kill();
            videoToImagesModel.IsInterruput = true;
            this._progressWindow.Close();
        }
    }
}

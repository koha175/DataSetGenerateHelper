using DataSetGenerateHelper.Models;
using DataSetGenerateHelper.Views;
using Reactive.Bindings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataSetGenerateHelper.ViewModels
{
    public class ProgressViewModel
    {
        public ReactiveCommand InterruptionCommand { get; set; }
        private ProgressModel progressModel;

        public ProgressViewModel(ProgressWindow progressWindow)
        {
            progressModel = new ProgressModel(progressWindow);
            this.InterruptionCommand = new ReactiveCommand();
            this.InterruptionCommand.Subscribe(_ => progressModel.Interruption());
        }
    }
}

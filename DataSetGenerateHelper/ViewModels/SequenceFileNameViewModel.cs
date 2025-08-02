using Reactive.Bindings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataSetGenerateHelper.Models;
using Reactive.Bindings.Extensions;

namespace DataSetGenerateHelper.ViewModels
{
    public class SequenceFileNameViewModel
    {
        public ReactiveProperty<string> DirectoryPath { get; set; }
        public ReactiveProperty<string> NumberOfExistFiles { get; set; }
        public ReactiveProperty<int> StartIndex { get; set; }
        public ReactiveProperty<int> CopyStartIndex { get; set; }

        public ReactiveProperty<bool> CanExecute { get; set; }

        public ReactiveProperty<bool> CanSetIndex { get; set; }

        public ReactiveCommand ReferenceFolderCommand {  get; set; }
        public ReactiveCommand ExecuteSequencialFileNumberCommand {  get; set; }
        public ReactiveCommand SetStartIndexCommand { get; set; }


        public SequenceFileNameViewModel()
        {
            SequenceFileNameModel sequenceFileNameModel = new SequenceFileNameModel();

            this.DirectoryPath = new ReactiveProperty<string>();
            this.DirectoryPath = sequenceFileNameModel.ToReactivePropertyAsSynchronized(x => x.DirectoryPath);
            this.NumberOfExistFiles = new ReactiveProperty<string>();
            this.NumberOfExistFiles = sequenceFileNameModel.ToReactivePropertyAsSynchronized(x => x.NumberOfExistFiles);

            this.StartIndex= new ReactiveProperty<int>();
            this.StartIndex = sequenceFileNameModel.ToReactivePropertyAsSynchronized(x=> x.StartIndex);
            this.CopyStartIndex = new ReactiveProperty<int>();
            this.CopyStartIndex = sequenceFileNameModel.ToReactivePropertyAsSynchronized(x=> x.CopyStartIndex);

            this.CanExecute = new ReactiveProperty<bool>();
            this.CanExecute = sequenceFileNameModel.ToReactivePropertyAsSynchronized(x=> x.CanExecute);
            this.CanSetIndex = new ReactiveProperty<bool>();
            this.CanSetIndex = sequenceFileNameModel.ToReactivePropertyAsSynchronized(x => x.CanSetIndex);


            this.ReferenceFolderCommand = new ReactiveCommand();
            this.ReferenceFolderCommand.Subscribe(_ => sequenceFileNameModel.DirectorySetting());

            this.ExecuteSequencialFileNumberCommand = new ReactiveCommand();
            this.ExecuteSequencialFileNumberCommand.Subscribe(_ => sequenceFileNameModel.Execute());

            this.SetStartIndexCommand = new ReactiveCommand();
            this.SetStartIndexCommand.Subscribe(_=>sequenceFileNameModel.SetStartIndex());
        }

    }
}

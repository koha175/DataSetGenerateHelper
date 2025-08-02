using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Reactive.Bindings;
using Microsoft.Win32;
using WindowsAPICodePack.Dialogs;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace DataSetGenerateHelper.Models
{
    class SequenceFileNameModel : BindableBase
    {
        private string _directoryPath;
        public string DirectoryPath
        {
            get { return _directoryPath; }
            set { SetProperty(ref _directoryPath, value); }
        }

        private string _numberOfExistFiles;
        public string NumberOfExistFiles
        {
            get { return _numberOfExistFiles; }
            set { SetProperty(ref _numberOfExistFiles, value); }
        }

        private bool _canExecute;
        public bool CanExecute
        {
            get { return _canExecute; }
            set { SetProperty(ref _canExecute, value); }
        }

        private bool _canSetIndex;
        public bool CanSetIndex
        {
            get { return _canSetIndex; }
            set { SetProperty(ref _canSetIndex, value); }
        }

        private int _startIndex;
        public int StartIndex
        {
            get { return _startIndex; }
            set
            {
                SetProperty(ref _startIndex, value);
            } 
        }

        private int _copyStartIndex;
        public int CopyStartIndex
        {
            get { return _copyStartIndex; }
            set { SetProperty(ref _copyStartIndex, value); }
        }

        public SequenceFileNameModel()
        {
            this.DirectoryPath = "";
            this.NumberOfExistFiles = "0";
            this.CanExecute = false;
            this.StartIndex = 0;
        }


        public void DirectorySetting()
        {
            OpenFolderDialog dialog = new OpenFolderDialog();
            dialog.Title = "フォルダを選択してください";

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                this.DirectoryPath = dialog.FolderName;
                var files = Directory.GetFiles(this.DirectoryPath);
                NumberOfExistFiles = files.Length.ToString();
                this.CanSetIndex = true;
                this.CanExecute = true;
            }
            else if (result == null)
            {
                Utility.ShowError("フォルダが参照できませんでした");
            }
            else
            {
            }
        }

        public async void Execute()
        {
            bool result = Utility.ShowOKorCancelBox("実行してもよろしいですか");

            if (result == true)
            {
                bool executeResult =  await CreateSequenceFileName();

                if (executeResult == true)
                {
                    Utility.ShowInfo("連番実行完了");
                }
                else
                {
                    Utility.ShowError("連番実行エラー");
                }
            }
            else
            {
                Utility.ShowInfo("実行を中断しました");
            }



        }

        public async Task<bool> CreateSequenceFileName()
        {
            string folderPath = this.DirectoryPath;
            var imageExtensions = new[] { ".jpg", "jpeg", ".png", "tiff" };

            try
            {
                //ファイル名等の設定
                var files = Directory.GetFiles(folderPath);
                var imageFiles = files.Where(file => imageExtensions.Contains(Path.GetExtension(file).ToLower())).ToList();
                var textFiles = files.Where(file => Path.GetExtension(file).ToLower() == ".txt").ToList();
                int startIndex = this.StartIndex;

                //最初に一時的な名前を付ける
                foreach (var imgfile in imageFiles)
                {
                    string tempImageFileName = Path.Combine(folderPath, "temp_" + startIndex.ToString("D3") + Path.GetExtension(imgfile));
                    File.Move(imgfile, tempImageFileName);
                    startIndex++;
                }
                startIndex = this.StartIndex;

                foreach (var txtfile in textFiles)
                {
                    string tempTextFileName = Path.Combine(folderPath, "temp_" + startIndex.ToString("D3") + Path.GetExtension(txtfile));
                    File.Move(txtfile, tempTextFileName);
                    startIndex++;
                }

                //再度取得してリスト更新
                startIndex = this.StartIndex;
                files = Directory.GetFiles(folderPath);
                imageFiles = files.Where(file => imageExtensions.Contains(Path.GetExtension(file).ToLower()) && Path.GetFileName(file).StartsWith("temp_")).ToList();
                textFiles = files.Where(file => Path.GetExtension(file).ToLower() == ".txt" && Path.GetFileName(file).StartsWith("temp_")).ToList();

                foreach (var imgfile in imageFiles)
                {
                    string baseName = Path.GetFileNameWithoutExtension(imgfile);
                    var textFile = textFiles.FirstOrDefault(file => Path.GetFileNameWithoutExtension(file).Equals(baseName, StringComparison.OrdinalIgnoreCase));

                    if (textFile != null)
                    {
                        string newImageFileName = Path.Combine(folderPath, startIndex.ToString("D3") + Path.GetExtension(imgfile));
                        string newTextFileName = Path.Combine(folderPath, startIndex.ToString("D3") + Path.GetExtension(textFile));

                        File.Move(imgfile, newImageFileName);
                        File.Move(textFile, newTextFileName);
                        startIndex++;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    

        public void SetStartIndex()
        {
            try
            {
                if (this.StartIndex > 100)
                {
                    throw new Exception("開始番号は0以上100以下にしてください");
                }
                else if (this.StartIndex < 0)
                {
                    throw new Exception("開始番号は0以上100以下にしてください");
                }
                else
                {
                    this.CopyStartIndex = this.StartIndex;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowError(ex.Message);
            }
        }
    }
}

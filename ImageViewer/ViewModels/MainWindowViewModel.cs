using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace ImageViewer.ViewModels
{

    public class MainWindowViewModel : BaseViewModel
    {
        private string _folderPath = "";
        private RelayCommand? m_searchPress;

        private int _totalImages;
        private int _loadedImages;
        private double _progressPercent;

        public int TotalImages
        {
            get => _totalImages;
            set
            {
                _totalImages = value;
                OnPropertyChanged();
            }
        }
        public int LoadedImages
        {
            get => _loadedImages;
            set
            {
                _loadedImages = value;
                OnPropertyChanged();
            }
        }
        public double ProgressPercent
        {
            get => _progressPercent;
            set
            {
                _progressPercent = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ImageItem> Images { get; } = [];

        public string FolderPath
        {
            get => _folderPath;
            set
            {
                if (value == _folderPath)
                    return;

                _folderPath = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand OnSearchPress => m_searchPress ??= new RelayCommand(async obj =>
        {
            var progress = new Progress<LoadProgress>(progress =>
            {
                if (progress.Img != null)
                {
                    Images.Add(progress.Img);

                    if (progress.TotalCount < TotalImages)
                        return;

                    TotalImages = progress.TotalCount;
                    LoadedImages = progress.LoadedCount;
                    ProgressPercent = LoadedImages == 0 ? 0.0 : ((double)LoadedImages*100) / TotalImages;
                }
            });

            Clear();
            await ImageLoader.LoadImagesAsync(FolderPath, progress);
        }, null);

        public void Clear()
        {
            Images.Clear();
            TotalImages = 0;
            LoadedImages = 0;
            ProgressPercent = 0.0;
        }
    }
}

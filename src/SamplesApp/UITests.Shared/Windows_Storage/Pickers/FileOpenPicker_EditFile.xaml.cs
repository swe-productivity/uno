using System;
using System.Linq;
using Uno.UI.Samples.Controls;
using Uno.UI.Samples.UITests.Helpers;
using Windows.Storage;
using Windows.Storage.Pickers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace UITests.Shared.Windows_Storage.Pickers
{
	[Sample("Windows.Storage", Name = "FileOpenPicker_EditFile", ViewModelType = typeof(FileOpenPicker_EditFileViewModel), IsManualTest = true,
		Description = "Add a manual test sample that lets the user pick a file using FileOpenPicker and modify it using FileIO.")]
	public sealed partial class FileOpenPicker_EditFile : Page
	{
		public FileOpenPicker_EditFile()
		{
			this.InitializeComponent();
			this.DataContextChanged += FileOpenPicker_EditFile_DataContextChanged;
		}

		private void FileOpenPicker_EditFile_DataContextChanged(DependencyObject sender, DataContextChangedEventArgs args)
		{
			if (args.NewValue is FileOpenPicker_EditFileViewModel viewModel)
			{
				ViewModel = viewModel;
			}
		}

		internal FileOpenPicker_EditFileViewModel ViewModel { get; private set; }
	}

	internal class FileOpenPicker_EditFileViewModel : ViewModelBase
	{
		private string _errorMessage = string.Empty;
		private string _statusMessage = string.Empty;
		private StorageFile _pickedFile = null;

		public FileOpenPicker_EditFileViewModel(Private.Infrastructure.UnitTestDispatcherCompat dispatcher) : base(dispatcher)
		{
		}

		public StorageFile PickedFile
		{
			get => _pickedFile;
			set
			{
				_pickedFile = value;
				RaisePropertyChanged();
				RaisePropertyChanged(nameof(IsFilePicked));
			}
		}

		public bool IsFilePicked => PickedFile != null;

		public string ErrorMessage
		{
			get => _errorMessage;
			set
			{
				_errorMessage = value;
				RaisePropertyChanged();
			}
		}

		public string StatusMessage
		{
			get => _statusMessage;
			set
			{
				_statusMessage = value;
				RaisePropertyChanged();
			}
		}

		public async void PickFile()
		{
			ErrorMessage = string.Empty;
			StatusMessage = string.Empty;
			try
			{
				var filePicker = new FileOpenPicker
				{
					SuggestedStartLocation = PickerLocationId.ComputerFolder,
					ViewMode = PickerViewMode.List,
				};
				filePicker.FileTypeFilter.Add("*");

				var pickedFile = await filePicker.PickSingleFileAsync();
				if (pickedFile != null)
				{
					StatusMessage = "File picked successfully.";
					PickedFile = pickedFile;
				}
				else
				{
					StatusMessage = "No file picked";
					PickedFile = null;
				}
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Exception occurred: {ex.Message}";
			}
		}

		public async void AppendText()
		{
			if (PickedFile == null) return;

			ErrorMessage = string.Empty;
			StatusMessage = "Appending text...";

			try
			{
				string textToAppend = $"\nModified by Uno Platform at {DateTime.Now}";
				await FileIO.AppendTextAsync(PickedFile, textToAppend);
				StatusMessage = $"Successfully appended text to {PickedFile.Name}. Please verify in File Explorer.";
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Exception occurred while writing: {ex.Message}";
			}
		}
	}
}

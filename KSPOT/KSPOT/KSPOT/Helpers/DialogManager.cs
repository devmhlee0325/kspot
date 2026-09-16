using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Windows.Forms;
using KSPOT.Models;

namespace KSPOT.Helpers
{
    class DialogManager
    {
        internal static string loadDialogFolderPath()
        {
            //CommonOpenFileDialog
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                if (folderDialog.ShowDialog() == DialogResult.OK)
                    return folderDialog.SelectedPath;
                return string.Empty;
            }
        }

        internal static string[] loadDialogEnviHeaderPaths()
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Multiselect = true;

            // 필터링할 파일 형식 지정
            //fileDialog.Filter = "Envi File(*.hdr)|*.hdr"; // Envi 파일만 등록
            //fileDialog.Filter = "Envi File(*.hdr)|*.hdr|Map File(*.map)|*.map"; // Envi 파일 우선 등록
            fileDialog.Filter = "Map File(*.map)|*.map"; // MAP 파일만 등록
            //fileDialog.Filter = "Map File(*.map)|*.map|Envi File(*.hdr)|*.hdr"; // Map 파일 우선 등록
            fileDialog.InitialDirectory = initDirectory();

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                bool isLoad = true;
                string[] arrEnviHeaderPaths = new string[] { };

                try
                {
                    DevExpressHelper.Loading.Open();
                    DevExpressHelper.Loading.Text("Open Files");

                    // hdr 파일 선택하여 dat 파일경로 가져옴
                    string[] filePaths = fileDialog.FileNames;
                    foreach (var item in filePaths)
                    {
                        //string hdrPath = item.Replace(".dat", ".hdr");
                        //string datPath = item.Replace(".hdr", ".dat");
                        string hdrPath = string.Empty;
                        string datPath = string.Empty;
                        if (Path.GetExtension(item).ToLower().Equals(".map".ToLower()))
                        {
                            hdrPath = item;
                            datPath = item;
                        }
                        if (Path.GetExtension(item).ToLower().Equals(".hdr".ToLower()) || Path.GetExtension(item).ToLower().Equals(".dat".ToLower()))
                        {
                            hdrPath = item.Replace(".dat", ".hdr");
                            datPath = item.Replace(".hdr", ".dat");
                        }

                        // 파일 없는경우 예외처리
                        if (File.Exists(hdrPath) == false) { isLoad = false; }
                        if (File.Exists(datPath) == false) { isLoad = false; }

                        // envi header path 추가
                        Array.Resize(ref arrEnviHeaderPaths, arrEnviHeaderPaths.Length + 1);
                        arrEnviHeaderPaths[arrEnviHeaderPaths.Length - 1] = hdrPath;
                    }
                }
                catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Error, LogNumber.DialogManager.ToInteger(), ex); }
                finally { DevExpressHelper.Loading.Close(); }

                if (isLoad == true)
                    return arrEnviHeaderPaths;
                else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Envi header (.hdr) or data (.dat) file does not exist", "notice");
            }
            return null;
        }
        internal static bool openEnviDialog(string projectSeq, string fileSeq)
        {
            SampleInfoModel models = new SampleInfoModel();
            VisualPrintModel modelv = new VisualPrintModel();
            int fileIdx = Convert.ToInt32(fileSeq) - 1;

            string[] arrEnviHeaderPath = loadDialogEnviHeaderPaths();
            if (arrEnviHeaderPath != null)
            {
                int fileCount = modelv.loadFileMaxIndex(GlobalVariable.dataSeq);
                int maxFileCount = Helpers.License.LicenseAuthManager.loadMaxFileCount();
                foreach (var item in arrEnviHeaderPath)
                {
                    if (++fileCount > maxFileCount)
                    {
                        // 추가 파일의 최대 한도를 초과했습니다. 최대 10개의 파일을 추가할 수 있습니다.
                        DevExpress.XtraEditors.XtraMessageBox.Show($"You have exceeded the maximum limit for additional files. You can add up to a maximum of {maxFileCount} files.", "notice");
                        return true;
                    }

                    string filePath = Path.GetDirectoryName(item);
                    string fileName = Path.GetFileNameWithoutExtension(item);
                    //string hdrPath = Path.Combine(filePath, fileName + ".hdr");
                    //string datPath = Path.Combine(filePath, fileName + ".dat");
                    string hdrFilePath = new DataFileManager().findHdrFilePath(filePath, fileName);
                    string datFilePath = new DataFileManager().findDatFilePath(filePath, fileName);

                    // 경로 설정
                    setFilePath(hdrFilePath, datFilePath, fileIdx);

                    // 데이터베이스 저장
                    string[] arr = { projectSeq, (fileIdx + 1).ToString(), Path.GetFileNameWithoutExtension(hdrFilePath), Path.GetDirectoryName(hdrFilePath) };
                    models.saveFileInfo(arr);

                    fileIdx++;
                }
                return true;
            }
            return false;
        }
        private static void setFilePath(string hdrPath, string datPath, int fileIdx)
        {
            //int fileIdx = Convert.ToInt32(fileSeq) - 1;
            //Helpers.EnviManager.hdrFilePath[fileIdx] = hdrPath;
            //Helpers.EnviManager.dataFilePath[fileIdx] = dataPath;
            DataFileManager.headerFilePath.Add(hdrPath);
            DataFileManager.dataFilePath.Add(datPath);
        }

        public static OpenFileDialog openCSVDialog()
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Filter = "csv files (*.csv)|*.csv";
                fileDialog.InitialDirectory = initDirectory();
                //fileDialog.FilterIndex = 2;
                fileDialog.RestoreDirectory = true;
                fileDialog.Multiselect = true;
                return fileDialog;
            }
        }
        public static OpenFileDialog openImageDialog()
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                //fileDialog.Filter = "Photographic Experts Group(*.jpg)|*.jpg|Portable Network Graphic(*.png)|*.png";
                fileDialog.Filter = "Picture Files(*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png";
                fileDialog.InitialDirectory = initDirectory();
                fileDialog.Multiselect = false;
                return fileDialog;
            }
        }
        public static OpenFileDialog openLicenseDialog()
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                //fileDialog.Filter = "License File(*.skm)|*.skm";
                fileDialog.Filter = "Text File(*.txt)|*.txt";
                fileDialog.InitialDirectory = initDirectory();
                fileDialog.Multiselect = false;
                return fileDialog;
            }
        }

        internal static SaveFileDialog saveImageDialog()
        {
            using (SaveFileDialog fileDialog = new SaveFileDialog())
            {
                fileDialog.Filter = "Portable Network Graphic(*.png)|*.png";
                fileDialog.InitialDirectory = initDirectory();
                return fileDialog;
            }
        }
        internal static SaveFileDialog saveCSVDialog()
        {
            using (SaveFileDialog fileDialog = new SaveFileDialog())
            {
                fileDialog.Filter = "Comma-Separated Variables(*.csv)|*.csv";
                fileDialog.InitialDirectory = initDirectory();
                return fileDialog;
            }
        }
        internal static SaveFileDialog saveExcelDialog()
        {
            using (SaveFileDialog fileDialog = new SaveFileDialog())
            {
                fileDialog.Filter = "Excel File(*.xlsx)|*.xlsx";
                fileDialog.InitialDirectory = initDirectory();
                return fileDialog;
            }
        }

        private static string initDirectory()
        {
            return new PreferenceModel().loadPreferenceData(PreferenceModel.Environment.Module, PreferenceModel.Environment.CurrentFolder, PreferenceModel.Environment.CurrentFolder_Default);
        }

        internal static void createDirectory(string directoryPath)
        {
            // 특정 경로에 폴더가 있는 지 확인
            System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(directoryPath);
            // 폴더가 없으면 생성
            if (di.Exists == false)
                di.Create();
        }
        internal static void createDirectory(string directoryPath, string subFolder)
        {
            string folder = System.IO.Path.Combine(directoryPath, subFolder);

            // 특정 경로에 폴더가 있는 지 확인
            System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(folder);
            // 폴더가 없으면 생성
            if (di.Exists == false)
                di.Create();
        }

        internal static void deleteDirectory(string directoryPath)
        {
            // 폴더의 하위 모든 디렉토리 삭제
            string folder = System.IO.Path.Combine(directoryPath);
            if (System.IO.Directory.Exists(folder))
                System.IO.Directory.Delete(folder, true);
        }
        internal static void deleteDirectory(string directoryPath, string subFolder)
        {
            // 폴더의 하위 모든 디렉토리 삭제
            string folder = System.IO.Path.Combine(directoryPath, subFolder);
            if (System.IO.Directory.Exists(folder))
                System.IO.Directory.Delete(folder, true);
        }

        internal static void deleteImageFile(string directoryPath, string subFolder, string fileName)
        {
            if (fileName.Contains(".") == false)
                fileName += ".png";

            string filePath = System.IO.Path.Combine(directoryPath, subFolder, fileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}

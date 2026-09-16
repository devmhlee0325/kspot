using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Helpers
{
    class LibraryManager
    {
        LogSingleton logger;
        private int _logNumber = LogNumber.LibraryManager.ToInteger();
        private string _directoryPath = "";

        public LibraryManager()
        {
            Setup();
        }

        private void Setup()
        {
            logger = LogSingleton.Instance;

            _directoryPath = Environment.CurrentDirectory + "../../../Python/data/library";
        }

        public void CreateDir(string dirName)
        {
            try
            {
                string path = Path.Combine(_directoryPath, dirName);

                // 디렉토리가 이미 존재하는지 확인하고 없으면 생성합니다.
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
            }
            catch { }
        }

        public void RemoveDir(string dirName)
        {
            try
            {
                string path = Path.Combine(_directoryPath, dirName);

                // 디렉토리가 존재하는지 확인하고 있으면 삭제합니다.
                if (Directory.Exists(path))
                    Directory.Delete(path);
            }
            catch { }
        }

        public void CopyFile(string[] curPath, string dirName)
        {
            try
            {
                string path = Path.Combine(_directoryPath, dirName);

                // 대상 디렉토리가 존재하지 않으면 생성합니다.
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                // 각 파일을 대상 디렉토리로 복사합니다.
                foreach (string file in curPath)
                {
                    string fileName = Path.GetFileName(file);
                    string destFile = Path.Combine(path, fileName);
                    File.Copy(file, destFile, true);
                }

            }
            catch { }
        }
    }
}

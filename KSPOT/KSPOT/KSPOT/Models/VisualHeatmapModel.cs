using KSPOT.Helpers;
using KSPOT.Helpers.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Models
{
    class VisualHeatmapModel
    {
        private PythonExecute pyDotNet;
        private SQLiteSingleton instance;

        public VisualHeatmapModel()
        {
            Setup();
        }

        private void Setup()
        {
            pyDotNet = PythonExecute.Instance;
            instance = SQLiteSingleton.Instance;
        }

        #region Python
        //public Python.Runtime.PyList loadEnviData(string fileSeq)
        //{
        //    int fileIdx = Convert.ToInt32(fileSeq) - 1;

        //    //return pyDotNet.pyEnviData(Helpers.EnviManager.hdrFilePath[fileIdx], Helpers.EnviManager.dataFilePath[fileIdx], fileSeq);

        //    // 배열 처리
        //    if (pyDotNet.envi3DDatas.Length <= fileIdx)
        //        Array.Resize(ref pyDotNet.envi3DDatas, pyDotNet.envi3DDatas.Length + 1);
        //    pyDotNet.envi3DDatas[fileIdx] = pyDotNet.pyEnviData(Helpers.EnviManager.hdrFilePath[fileIdx], Helpers.EnviManager.dataFilePath[fileIdx], fileSeq);
        //    return pyDotNet.envi3DDatas[fileIdx];
        //}
        #endregion

    }
}

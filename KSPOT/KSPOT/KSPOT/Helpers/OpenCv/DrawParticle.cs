using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

using OpenCvSharp;
using OpenCvSharp.Extensions;

using KSPOT.Views.Abstract;
using System.Drawing;
using DevExpress.CodeParser;

namespace KSPOT.Helpers.OpenCv
{
    class DrawParticle
    {
        Scalar[] hexs;

        public Mat drawBlank(string fileSeq)
        {
            // envi 관련
            EnviHeaderStruct _enviStruct = DataFileManager.getEnviStruct(fileSeq);
            int _enviWidth = Convert.ToInt32(_enviStruct.samples);
            int _enviHeight = Convert.ToInt32(_enviStruct.lines);

            // mosaic image 관련
            OpenCvSharp.Mat mosaicMat = new OpenCvSharp.Mat(new OpenCvSharp.Size(_enviWidth, _enviHeight), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));
            mosaicMat = new DataFileManager().loadMapImageMat(_enviStruct, GlobalVariable.dataSeq, fileSeq);

            //return new Mat(new OpenCvSharp.Size(mosaicMat.Width, mosaicMat.Height), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));
            return new Mat(new OpenCvSharp.Size(_enviStruct.image_width, _enviStruct.image_height), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));
        }

        public Mat drawMosaic(string fileSeq)
        {
            // envi 관련
            EnviHeaderStruct _enviStruct = DataFileManager.getEnviStruct(fileSeq);
            int _enviWidth = Convert.ToInt32(_enviStruct.samples);
            int _enviHeight = Convert.ToInt32(_enviStruct.lines);

            // mosaic image 관련
            OpenCvSharp.Mat mosaicMat = new OpenCvSharp.Mat(new OpenCvSharp.Size(_enviWidth, _enviHeight), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));
            mosaicMat = new DataFileManager().loadMapImageMat(_enviStruct, GlobalVariable.dataSeq, fileSeq);

            // resize image 관련
            OpenCvSharp.Mat resizeMat = new Helpers.OpenCv.DrawHeatmap().ResizeMat(mosaicMat, _enviStruct);
            return resizeMat.Clone();
        }

        public void drawParticle(IOpenCvPanel _view, OpenCvSharp.Mat image, string[] particleSeqs, double alpha)
        {
            DetectAndBlurParticles(_view, image, particleSeqs, alpha);
        }

        private void DetectAndBlurParticles(IOpenCvPanel _view, OpenCvSharp.Mat image, string[] particleSeqs, double alpha)
        {
            // 입자 감지
            OpenCvSharp.Point[] particlePositions = DetectParticles(_view, particleSeqs);

            // 입자 크기 설정
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(_view.fileSeq);
            int particleSizeX = (int)(structs.image_width / structs.samples) + 1;
            int particleSizeY = (int)(structs.image_height / structs.lines) + 1;

            // 입자 그리기 위한 템프 이미지 준비
            OpenCvSharp.Mat tempImage = image.Clone(); // 한 번만 복사

            // 입자 위치 그리기
            int row = 0;
            foreach (OpenCvSharp.Point position in particlePositions)
            {
                // 입자 위치 조정
                OpenCvSharp.Point drawPosition = new DrawHeatmap().drawPosition(structs, position);

                // 입자 크기와 위치 설정
                Cv2.Rectangle(tempImage, new Rect(drawPosition, new OpenCvSharp.Size(particleSizeX, particleSizeY)), hexs[row++], -1);
            }

            // 알파 블렌딩
            Cv2.AddWeighted(tempImage, alpha / 255.0, image, 1.0 - alpha / 255.0, 0, image);

            // 사용 후 tempImage 객체 삭제 (메모리 해제)
            tempImage.Dispose();
        }

        private OpenCvSharp.Point[] DetectParticles(IOpenCvPanel _view, string[] particleSeqs = null)
        {
            // 데이터베이스에서 좌표 로드
            Models.AnalysisDataModel _model = new Models.AnalysisDataModel();
            DataTable particleData;
            if (particleSeqs == null)
                particleData = _model.loadSpot(_view.fileSeq, _view.anlySeq, _view.analyzeType, _view.materialName);
            else
                particleData = _model.loadSpots(_view.fileSeq, _view.anlySeq, _view.analyzeType, particleSeqs);

            //EnviHeaderStruct structs = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);
            //EnviHeaderStruct structs = new DataFileManager().loadEnviStruct(_view.fileSeq);
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(_view.fileSeq);
            int rows = Convert.ToInt32(structs.lines);

            // point 배열 초기화
            OpenCvSharp.Point[] positions = new OpenCvSharp.Point[particleData.Rows.Count];
            hexs = new Scalar[particleData.Rows.Count];

            for (int row = 0; row < particleData.Rows.Count; row++)
            {
                string coordinate = particleData.Rows[row]["COORDINATES"].ToString();
                coordinate = coordinate.Replace("(", "").Replace(")", "");
                string[] coordinates = coordinate.Split(',');

                int pointX = Convert.ToInt32(coordinates[1]);
                int pointY = rows - Convert.ToInt32(coordinates[0]);
                positions[row] = new OpenCvSharp.Point(pointX, pointY);
                hexs[row] = new ChartHelper().convertHexToScalar(particleData.Rows[row]["HEX_CD"].ToString());
            }
            return positions;
        }
    }
}

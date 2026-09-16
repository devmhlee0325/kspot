
using KSPOT.Views.Abstract;
using System.Collections.Generic;


namespace KSPOT.Helpers.OpenCv.Zoom
{
    class ZoomAngleNavigate
    { 
        public void Home(Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS)
        {
            zoomBackDS.Clear();
            zoomForwardDS.Clear();
        }
        public ZoomAngle Back(Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS) 
        {
            zoomForwardDS.Push(zoomBackDS.Pop());
            return zoomBackDS.Peek();

        }
        public ZoomAngle Forward(Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS) 
        {
            zoomBackDS.Push(zoomForwardDS.Pop());
            return zoomBackDS.Peek();
        }
    }
}

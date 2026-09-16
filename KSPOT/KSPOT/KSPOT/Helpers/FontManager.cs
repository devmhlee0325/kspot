using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Reflection;

namespace KSPOT.Helpers
{
    class FontManager
    {
        private static FontManager instance = new FontManager();
        public PrivateFontCollection privateFont = new PrivateFontCollection();
        public static FontFamily[] fontFamilys
        {
            get
            {
                return instance.privateFont.Families;
            }
        }

        public FontManager()
        {
            AddFontFromMemory();
        }

        private void AddFontFromMemory()
        {
            //List<byte[]> fonts = new List<byte[]>();
            //fonts.Add(Properties.Resources.PretendardVariable); // 외부폰트 추가
            //foreach (byte[] font in fonts)
            //{
            //    IntPtr fontBuffer = Marshal.AllocCoTaskMem(font.Length);
            //    Marshal.Copy(font, 0, fontBuffer, font.Length);
            //    privateFont.AddMemoryFont(fontBuffer, font.Length);
            //    Marshal.FreeHGlobal(fontBuffer); // 메모리 해제
            //}

            // 폰트 적용 방법
            // 1 폰트를 프로젝트 루트에 복사
            // 2 출력 디렉터리에 복사 설정(새 버전이면 복사)
            privateFont.AddFontFile("font/PretendardVariable.ttf");
        }

        public static Font customSystemFont(float size = 9.75f)
        {
            FontFamily font = fontFamilys[(int)ExtFontStyle.Default];
            return new Font(font, size, FontStyle.Regular, GraphicsUnit.Point, ((byte)(129)));
        }

        public static Font customFont(ExtFontStyle style = ExtFontStyle.Medium)
        {
            FontFamily font = fontFamilys[(int)style];
            float size = 9.75f;
            return new Font(font, size, FontStyle.Regular, GraphicsUnit.Point, ((byte)(129)));
        }
        public static Font customFont(float size = 9.75f, ExtFontStyle style = ExtFontStyle.Medium)
        {
            FontFamily font = fontFamilys[(int)style];
            return new Font(font, size, FontStyle.Regular, GraphicsUnit.Point, ((byte)(129)));
        }
        public static Font customRibbonFont(float size = 10f)
        {
            FontFamily font = fontFamilys[(int)ExtFontStyle.SemiBold];
            return new Font(font, size, FontStyle.Regular, GraphicsUnit.Point, ((byte)(129)));
        }
        public static Font customBarFont(float size = 9f)
        {
            FontFamily font = fontFamilys[(int)ExtFontStyle.SemiBold];
            return new Font(font, size, FontStyle.Regular, GraphicsUnit.Point, ((byte)(129)));
        }
    }


    // SvgPalette
    public enum ExtFontStyle
    {
        [Description("Pretendard Variable")] Default=0,
        [Description("Pretendard Variable Black")] Black=1,
        [Description("Pretendard Variable ExtraBold")] ExtraBold=2,
        [Description("Pretendard Variable ExtraLight")] ExtraLight=3,
        [Description("Pretendard Variable Light")] Light=4,
        [Description("Pretendard Variable Medium")] Medium=5,
        [Description("Pretendard Variable SemiBold")] SemiBold=6,
        [Description("Pretendard Variable Thin")] Thin=7,
    }
}

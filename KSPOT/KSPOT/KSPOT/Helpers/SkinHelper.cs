using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;
using System.Drawing;
using DevExpress.Skins;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Svg;

namespace KSPOT.Helpers
{
    class SkinHelper
    {
        //public static Color getSkinColor()
        //{
        //    var commonSkin = DevExpress.Skins.CommonSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default);
        //    DevExpress.Utils.Svg.SvgPalette svgPallette = commonSkin.SvgPalettes[DevExpress.Skins.Skin.DefaultSkinPaletteName];
        //    return svgPallette["Key Paint"].Value;
        //}
        public static Color getSkinColor(SkinColorType colorName)
        {
            var commonSkin = DevExpress.Skins.CommonSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default);
            DevExpress.Utils.Svg.SvgPalette svgPallette = commonSkin.SvgPalettes[DevExpress.Skins.Skin.DefaultSkinPaletteName];
            Color colors = svgPallette[colorName.ToDescription()].Value;
            return colors;
        }
    }

    // SvgPalette
    public enum SkinColorType
    {
        [Description("Paint")] Paint,
        [Description("Paint High")] Paint_High,
        [Description("Paint Shadow")] Paint_Shadow,
        [Description("Paint Deep Shadow")] Paint_Deep_Shadow,
        [Description("Brush")] Brush,
        [Description("Brush Light")] Brush_Light,
        [Description("Brush High")] Brush_High,
        [Description("Brush Major")] Brush_Major,
        [Description("Brush Minor")] Brush_Minor,
        [Description("Accent Paint")] Accent_Paint,
        [Description("Accent Paint Light")] Accent_Paint_Light,
        [Description("Accent Brush")] Accent_Brush,
        [Description("Accent Brush Light")] Accent_Brush_Light,
        [Description("Key Paint")] Key_Paint,
        [Description("Key Brush")] Key_Brush,
        [Description("Key Brush Light")] Key_Brush_Light,
        [Description("Red")] Red,
        [Description("Green")] Green,
        [Description("Blue")] Blue,
        [Description("Yellow")] Yellow,
        [Description("Black")] Black,
        [Description("Gray")] Gray,
        [Description("White")] White,
        [Description("altRed")] altRed,
        [Description("altGreen")] altGreen,
        [Description("altBlue")] altBlue,
        [Description("altYellow")] altYellow,
        [Description("altBlack")] altBlack,
        [Description("altWhite")] altWhite,
    }
}

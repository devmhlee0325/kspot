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
using System.Reflection;

namespace KSPOT_LICENSE.Helpers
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

public static class Utils
{
    // 확장메서드 사용
    public static string ToDescription(this Enum source)
    {
        // Get the Description attribute value for the enum value
        //FieldInfo fi = value.GetType().GetField(value.ToString());
        //DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
        //return (attributes.Length > 0) ? attributes[0].Description : value.ToString();

        FieldInfo fi = source.GetType().GetField(source.ToString());
        var att = (DescriptionAttribute)fi.GetCustomAttribute(typeof(DescriptionAttribute));
        if (att != null)
            return att.Description;
        else
            return source.ToString();
    }
    public static int ToInteger(this Enum source)
    {
        FieldInfo fi = source.GetType().GetField(source.ToString());
        var att = (DescriptionAttribute)fi.GetCustomAttribute(typeof(DescriptionAttribute));
        if (att != null)
            return Convert.ToInt32(att.Description);
        else
            return Convert.ToInt32(source.ToString());
    }
}
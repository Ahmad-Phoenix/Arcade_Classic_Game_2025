using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_Game_Arcade
{
    internal static class clsShaps
    {
        public static void GenerateARectangleShape(Graphics e, string Text, string FontStyle, short FontSize, Brush brushType, ref float PointFLeftRight, ref float PointFUpBottom, Pen penColor, short ShapeWidth, short ShapeHeight)
        {
            e.DrawString(Text, new Font(FontStyle, FontSize), brushType, new PointF(PointFLeftRight, PointFUpBottom));
            e.DrawRectangle(penColor, PointFLeftRight, PointFUpBottom, ShapeWidth, ShapeHeight);
        }

        public static void GenerateAShape(LineCap CapStyleStart, LineCap CapStyleEnd, float ShapeLength, Graphics e, Color Color, float Width, ref float ShapeX, ref float ShapeY)
        {
            Color red = Color;
            Pen pen = new Pen(red);
            pen.Width = Width;

            pen.StartCap = CapStyleStart;
            pen.EndCap = CapStyleEnd;

            float startX = ShapeX;
            float endX = ShapeX;

            float startY = ShapeY;
            float endY = ShapeY + ShapeLength;

            e.DrawLine(pen, startX, startY, endX, endY);
        }

    }

}

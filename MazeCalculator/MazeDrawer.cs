using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging;

namespace MazeCalculator
{
    public class MazeDrawer
    {
        public struct Surrounding
        {
            public int topy;
            public int bottomy;
            public int leftx;
            public int rightx;
        }
        
        public const int PixelsPerCell = 20;
        public const int PenWidth = 3;
        public const int edgemarge = 3;
        
        public readonly Maze MyMaze;

        private Surrounding CellSurrounding(int i, int j)
        {
            Surrounding MyResult;

            MyResult.leftx = (i * PixelsPerCell) + edgemarge;
            MyResult.rightx = MyResult.leftx + PixelsPerCell;
            MyResult.bottomy = ((this.MyMaze.MazeHeight - j) * PixelsPerCell) + edgemarge;
            MyResult.topy = MyResult.bottomy - PixelsPerCell;

            return MyResult;
        }

        public MazeDrawer(Maze pMaze)
        {
            this.MyMaze = pMaze;
        }


        
        public void SaveMazeAsImage(string pFileName)
        {
            //Color BackgroundColor = Color.FromArgb(174, 250, 65);
            //Color WallColor = Color.FromArgb(158, 112, 41);
            Color BackgroundColor = Color.White;
            Color WallColor = Color.Black;


            int w = (MyMaze.MazeWidth * PixelsPerCell) + (edgemarge * 2);
            int h = (MyMaze.MazeHeight * PixelsPerCell) + (edgemarge * 2);

            Bitmap MyBitmap;
            Graphics g;

            MyBitmap = new Bitmap(w, h);
            g = Graphics.FromImage(MyBitmap);

            Rectangle fullrect = new Rectangle(0, 0, w, h);
            SolidBrush backgroundColorBrush = new SolidBrush(BackgroundColor);
            g.FillRectangle(backgroundColorBrush, fullrect);

            Pen blackPen = new Pen(WallColor, PenWidth);

            g.DrawLine(blackPen, edgemarge, edgemarge, edgemarge, h - edgemarge);
            g.DrawLine(blackPen, edgemarge, h- edgemarge, w - edgemarge, h - edgemarge);
            g.DrawLine(blackPen, w - edgemarge, edgemarge, w - edgemarge, h - edgemarge);
            g.DrawLine(blackPen, w - edgemarge, edgemarge, edgemarge, edgemarge);

            int i;
            int j;
            
            for (i = 0; i < this.MyMaze.MazeWidth; i++)
            {
                for (j = 0; j < this.MyMaze.MazeHeight; j++)
                {
                    Surrounding MySurrounding = this.CellSurrounding(i, j);

                    if (MyMaze.CellSetColor[i, j] != MarkColor.White)
                    {
                        Rectangle rect = new Rectangle(MySurrounding.leftx + (2 * edgemarge), MySurrounding.topy + (2 * edgemarge), PixelsPerCell - (4 * edgemarge), PixelsPerCell - (4 * edgemarge));

                        SolidBrush somecolorBrush = new SolidBrush(BackgroundColor);

                        switch (MyMaze.CellSetColor[i, j])
                        {
                            case MarkColor.Blue:
                                somecolorBrush.Color = Color.Blue;
                                break;
                            case MarkColor.Red:
                                somecolorBrush.Color = Color.Red;
                                break;
                            case MarkColor.Green:
                                somecolorBrush.Color = Color.Green;
                                break;
                            case MarkColor.Yellow:
                                somecolorBrush.Color = Color.Yellow;
                                break;
                        }


                        g.FillRectangle(somecolorBrush, rect);
                    }
                    if (i < this.MyMaze.MazeWidth - 1)
                    {
                        if (this.MyMaze.MyWallsOfCell[i, j].OpenToRight == false)
                        {
                            g.DrawLine(blackPen, MySurrounding.rightx, MySurrounding.bottomy, MySurrounding.rightx, MySurrounding.topy);
                        }
                    }
                    if (j < this.MyMaze.MazeHeight - 1)
                    {
                        if (this.MyMaze.MyWallsOfCell[i, j].OpenToTop == false)
                        {
                            g.DrawLine(blackPen, MySurrounding.leftx, MySurrounding.topy, MySurrounding.rightx, MySurrounding.topy);
                        }
                    }
                }
            }

            MyBitmap.Save(pFileName, ImageFormat.Png);
        }
    }
}

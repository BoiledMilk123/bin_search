using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BinarySearchCourseWork;

public class Visualizer
{

    public void DrawAlgorithm(PictureBox pictureBoxArrayAlgorithm, Condition condition )
    {
        if (condition == null) return;

        Bitmap bmp = new Bitmap(pictureBoxArrayAlgorithm.Width, pictureBoxArrayAlgorithm.Height);
        Graphics g = Graphics.FromImage(bmp);
        Font font = new Font("Arial", 16);
        Pen pen = new Pen(Color.Black, 2);
        string allDigits = "";
        List<SizeF> sizeDigits = new List<SizeF>();
        foreach (var digit in condition._array)
        {
            sizeDigits.Add(g.MeasureString(digit.ToString(), font));
            string elemNumber = (digit).ToString() + "  ";
            allDigits += elemNumber;

        }
        SizeF numberSize = g.MeasureString(allDigits, font);

        //float X = pictureBoxArrayAlgorithm.Width / 2 - numberSize.Width / 2;
        //float Y = pictureBoxArrayAlgorithm.Height / 2;
        //foreach (SizeF sizeF in sizeDigits)
        //{
           // g.DrawRectangle(pen, X, Y, sizeF.Width + 3, 30);
           // X += sizeF.Width + g.MeasureString(" ", font).Width / 2 + 1;
        //}

        float x = pictureBoxArrayAlgorithm.Width / 2 - numberSize.Width / 2;
        for(int i = 0; i < condition._array.Count; i++)
        {
            string elemNumber = (condition._array[i]).ToString();
            g.DrawRectangle(pen, x, pictureBoxArrayAlgorithm.Height / 2, g.MeasureString(elemNumber, font).Width, 30);
            if(condition._leftBorder == i || condition._rightBorder == i ) g.DrawString(elemNumber, font, Brushes.Blue, x, pictureBoxArrayAlgorithm.Height / 2);
            else if(condition._currentElem == i) g.DrawString(elemNumber, font, Brushes.Green, x, pictureBoxArrayAlgorithm.Height / 2);
            else if(condition._currentElem == -i) g.DrawString(elemNumber, font, Brushes.Red, x, pictureBoxArrayAlgorithm.Height / 2);
            else g.DrawString(elemNumber, font, Brushes.Black, x, pictureBoxArrayAlgorithm.Height / 2);
            x += g.MeasureString(elemNumber + " ", font).Width;

            
        }
        
        pictureBoxArrayAlgorithm.Image = bmp;
    }

    public void DrawArray(PictureBox pictureBoxArray, List<int> _array)
    {
        Bitmap bmp = new Bitmap(pictureBoxArray.Width, pictureBoxArray.Height);
        Graphics g = Graphics.FromImage(bmp);
        Font font = new Font("Arial", 16);
        Pen pen = new Pen(Color.Black, 2);
        string allDigits = "";
        List<SizeF> sizeDigits = new List<SizeF>();

        foreach (var digit in _array)
        {
            sizeDigits.Add(g.MeasureString(digit.ToString(), font));
            string elemNumber = (digit).ToString() + "  ";
            allDigits += elemNumber;

        }
        SizeF numberSize = g.MeasureString(allDigits, font);
        g.DrawString(allDigits, font, Brushes.Black, pictureBoxArray.Width / 2 - numberSize.Width / 2, pictureBoxArray.Height / 2);
        float X = pictureBoxArray.Width / 2 - numberSize.Width / 2;
        float Y = pictureBoxArray.Height / 2;
        foreach (SizeF sizeF in sizeDigits)
        {
            g.DrawRectangle(pen, X, Y, sizeF.Width + 3, 30);
            X += sizeF.Width + g.MeasureString(" ", font).Width / 2 + 1;
        }
        pictureBoxArray.Image = bmp;
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsAppOop69
{
    internal class TextShape
    {

        // Properties
        public double width { get; set; }
        public double height { get; set; }
        public string letter { get; set; }
        public string result { get; set; }

        // Constructors
        public TextShape()
        {
            this.letter = "A";
            this.width = 0;
            this.height = 0;
        }
        public TextShape(double Width, double Height,string Letter)
        {
            this.letter = Letter;
            this.width = Width;
            this.height = Height;
        }

        //methods
        public void DrawTriangle() //สร้างรูปสามเหลี่ยม
        {
            result = "";
            for (int i = 0; i <= height; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    result += this.letter;
                }
                result += Environment.NewLine;
            }
        }
        
        public void DrawRectangle() //สร้างรูปสี่เหลี่ยมผืนผ้า
        {
            result = "";
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    result += this.letter;
                }
                result += Environment.NewLine;
            }
        }


    }

}
    
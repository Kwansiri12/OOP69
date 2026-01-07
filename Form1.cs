using WinFormsAppOop69;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TextShape triangle = new TextShape(0,9,"Y");
           // triangle.letter = "X";
            triangle.DrawTriangle();
            textBox1.Text = triangle.result;
        }

        private void button2_Click(object sender, EventArgs e)
        {
           TextShape rectangle = new TextShape(10,10,"Z");
              // rectangle.letter = "O";
                rectangle.DrawRectangle();
                textBox1.Text = rectangle.result;
        }
    }
}

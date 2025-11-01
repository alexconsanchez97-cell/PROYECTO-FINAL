using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO_FINAL
{
    public partial class EL1 : Form
    {
        tresportres1 objTres = new tresportres1();
        Operaciones objCalculos = new Operaciones();
        public double a11, a12, a21, a22;
        public double DetMatriz2x2;
        public double newA11, newA21, newA12, newA22, xT, yT, xxt, yyt;

        private void button2_Click(object sender, EventArgs e)
        {
            a11 = Convert.ToDouble(textBox1.Text);
            a12 = Convert.ToDouble(textBox3.Text);
            a21 = Convert.ToDouble(textBox2.Text);
            a22 = Convert.ToDouble(textBox4.Text);
            objCalculos.casillas(a11, a12, a21, a22);
            DetMatriz2x2 = objCalculos.ReturnDelta();

            //para x1 testada
            newA11 = Convert.ToDouble(C1.Text);
            newA21 = Convert.ToDouble(C2.Text);
            xT = (newA11 * a22) - (newA21 * a12);
            xxt = xT / DetMatriz2x2;


            //para x2 testada
            newA12 = Convert.ToDouble(C1.Text);
            newA22 = Convert.ToDouble(C2.Text);
            yT = (a11 * newA22) - (a21 * newA12);
            yyt = yT / DetMatriz2x2;
            MessageBox.Show("el valor de X1 es: " + xxt + "\n  el valor de X2 es " + yyt);
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            C1.Text = string.Empty;
            C2.Text = string.Empty;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Visible = true;
            panel2.Visible = false;
            txt11.Text = string.Empty;
            txt12.Text = string.Empty;
            txt13.Text = string.Empty;
            txt21.Text = string.Empty;
            txt22.Text = string.Empty;
            txt23.Text = string.Empty;
            txt31.Text = string.Empty;
            txt32.Text = string.Empty;
            txt33.Text = string.Empty;
            txtC2.Text = string.Empty;
            txtC1.Text = string.Empty;
            txtC3.Text = string.Empty;
            //xd
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            C1.Text = string.Empty;
            C2.Text = string.Empty;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel1.Visible = false;
            txt11.Text = string.Empty;
            txt12.Text = string.Empty;
            txt13.Text = string.Empty;
            txt21.Text = string.Empty;
            txt22.Text = string.Empty;
            txt23.Text = string.Empty;
            txt31.Text = string.Empty;
            txt32.Text = string.Empty;
            txt33.Text = string.Empty;
            txtC2.Text = string.Empty;
            txtC1.Text = string.Empty;
            txtC3.Text = string.Empty;
            //xd
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            C1.Text = string.Empty;
            C2.Text = string.Empty;
        }

        //matriz 3x3
        public double b11, b12, b13, b21, b22, b23, b31, b32, b33;
        public EL1()
        {
            InitializeComponent();
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}

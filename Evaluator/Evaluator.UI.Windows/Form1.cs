using Evaluator.Core;

namespace Evaluator.UI.Windows
{
    public partial class Form1 : Form
    {
        private string currentExpression = "";

        public Form1()
        {
            InitializeComponent();
        }

        // Method for numeric buttons and operators
        private void ButtonClick(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string buttonText = button.Text;

            currentExpression += buttonText;
            txtDisplay.Text = currentExpression;
        }

        // Method for the Delete button
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentExpression.Length > 0)
            {
                currentExpression = currentExpression.Substring(0, currentExpression.Length - 1);
                txtDisplay.Text = currentExpression;
            }
        }

        // Method for the Clear button
        private void BtnClear_Click(object sender, EventArgs e)
        {
            currentExpression = "";
            txtDisplay.Text = "";
        }

        // Method for the equal button (=)
        private void BtnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(currentExpression))
                    return;

                double result = ExpressionEvaluator.Evaluate(currentExpression);
                txtDisplay.Text = currentExpression + "=" + result.ToString();
                currentExpression = "";
            }
            catch (Exception ex)
            {
                txtDisplay.Text = "Error: " + ex.Message;
                currentExpression = "";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btnPow_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btnOpenParen_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btnCloseParen_Click(object sender, EventArgs e)
        {
            ButtonClick(sender, e);
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            BtnDelete_Click(sender, e);
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            BtnClear_Click(sender, e);
        }

        private void btnEqual_Click_1(object sender, EventArgs e)
        {
            BtnEqual_Click(sender, e);
        }
    }
}
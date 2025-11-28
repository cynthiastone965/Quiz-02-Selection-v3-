namespace Quiz_02_Selection_v3_
{
    public partial class Form1 : Form
    {
        int q4Variable;
        int q3Variable;
        public Form1()
        {
            InitializeComponent();
        }

        private void bonusButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Else if's can be much more usedul than just using a chain of ifs \n\n Lets say you were trying to do something where you were trying to figure out if something was >10, and then follow that by checking if that same thing was >5. If you were using two ifs, and the number was 11, both statements would be true which would break the code, but if you use an else if, it's a chain so the last statement wouldn't run; solving the issue");
        }

        private void q1Button_Click_1(object sender, EventArgs e)
        {
            if ((q1TextBox.Text == "Carney") || (q1TextBox.Text == "carney"))
            {
                q1OutputLabel.Text = "CORRECT!!!";
            }
            else
            {
                q1OutputLabel.Text = "Try again";
            }
        }
        private void q2Button_Click_1(object sender, EventArgs e)
        {
            if ((q2TextBox.Text == "y") || (q2TextBox.Text == "Y"))
            {
                q2OutputLabel.Text = "LET'S GO LEAFS LET'S GO!!!!!!";
            }
            else if ((q2TextBox.Text == "n") || (q2TextBox.Text == "N"))
            {
                q2OutputLabel.Text = "BOOOOOOOOOOOOOOOOOOOOOOO!!!!";
            }
            else
            {
                q2OutputLabel.Text = "Please enter Y/N";
            }
        }
        private void q3Button_Click_1(object sender, EventArgs e)
        {
            try
            {
                q3Variable = Convert.ToInt32(q3TextBox.Text);
                switch (q3Variable)
                {
                    case (< 9):
                        q3OutputLabel.Text = "Invalid";
                        break;
                    case (9):
                        q3OutputLabel.Text = "Freshman";
                        break;
                    case (10):
                        q3OutputLabel.Text = "Sophomore";
                        break;
                    case (11):
                        q3OutputLabel.Text = "Junior";
                        break;
                    case (12):
                        q3OutputLabel.Text = "Senior";
                        break;
                    case (> 12):
                        q3OutputLabel.Text = "Invalid";
                        break;
                }
            }
            catch
            {
                q3OutputLabel.Text = "Please enter an integer";
            }
        }

        private void q4Button_Click_1(object sender, EventArgs e)
        {
            try
            {
                q4Variable = Convert.ToInt32(ageTextBox.Text);

                if (q4Variable > 13)
                {
                    q4OutputLabel.Text = "You are allowed in!";
                }
                else if ((textBox2.Text == "y") && (timeTextBox.Text == "y"))
                {
                    q4OutputLabel.Text = "You are allowed in!";
                }
                else
                {
                    q4OutputLabel.Text = "You are not allowed in :(";
                }
            }
            catch
            {
                q4OutputLabel.Text = "Please enter an integer";
            }
        }
        private void q1Button_Click(object sender, EventArgs e)
        {
        }

        private void q2Button_Click(object sender, EventArgs e)
        {
        }

        private void q3Button_Click(object sender, EventArgs e)
        {
        }

        private void q4Button_Click(object sender, EventArgs e)
        {
        }

        private void q2TextBox_TextChanged(object sender, EventArgs e)
        {
        }
    }
}


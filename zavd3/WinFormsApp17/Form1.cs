namespace WinFormsApp17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sentence = textBoxInput.Text;              
            string[] words = sentence.Split(' ');             

            string result = string.Join(" ", words.Select(word =>
            {
                if (word.EndsWith("ing"))                     
                    return word.Substring(0, word.Length - 3) + "ed";  
                return word;
            }));

            textBoxOutput.Text = result;                      
        }

        private void textBoxOutput_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

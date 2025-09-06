namespace WinFormsApp18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxOutput.ReadOnly = true; 

            this.BeginInvoke(new Action(() =>
            {
                textBoxInput.Focus(); 
            }));
        }

        private void textBoxInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sentence = textBoxInput.Text;
            string[] words = sentence.Split(
                new char[] { ' ', ',', '.', '!', '?', ';', ':', '-' },
                StringSplitOptions.RemoveEmptyEntries
            );

            var symmetricWords = words.Where(IsPalindrome);

            string result = string.Join(" ", symmetricWords);
            textBoxOutput.Text = result;
        }

        private bool IsPalindrome(string word)
        {
            string cleaned = new string(word
                .Where(char.IsLetter)   
                .ToArray())
                .ToLower();            

            if (string.IsNullOrEmpty(cleaned) || cleaned.Length < 2)
                return false;

      
            char[] arr = cleaned.ToCharArray();
            Array.Reverse(arr);
            return cleaned == new string(arr);
        }



        private void textBoxOutput_TextChanged(object sender, EventArgs e)
        {

        }


    }
}

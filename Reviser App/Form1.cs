using System.Text;

namespace Reviser_App
{
    public partial class Form1 : Form
    {
        List<(string Question, string Answer)> qaList = new();
        List<(string Question, string Answer)> remainingQuestions = new();
        List<(string Question, string Answer)> correctQuestions = new();
        List<(string Question, string Answer)> incorrectQuestions = new();
        (string Question, string Answer) currentQuestion;
        Random rng = new Random();
        int c = 0;
        int inc = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Select questions file";
            openFileDialog.Filter = "Text files (*.txt)|*.txt";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                // For now, just test
                MessageBox.Show("Selected file:\n" + filePath);

                LoadQuestions(filePath);
            }
        }

        void LoadQuestions(string path)
        {
            int qC = 0; ;
            int aC = 0;
            // 1️⃣ Read file
            string[] lines = File.ReadAllLines(path);

            // 2️⃣ PARSE / CLEAN the lines  ← PUT IT HERE
            string[] cleanLines = lines
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l => l.Trim())
                .ToArray();

            // 3️⃣ Validate AFTER cleaning
            if (cleanLines.Length % 2 != 0)
            {
                MessageBox.Show("Invalid file format.\nQuestions and answers must be in pairs.");
                return;
            }

            qaList.Clear();

            for (int i = 0; i < cleanLines.Length; i += 2)
            {
                qaList.Add((cleanLines[i], cleanLines[i + 1]));
            }


            remainingQuestions = new List<(string Question, string Answer)>(qaList);

            // 4️⃣ Use cleanLines everywhere below
            questionsAndAnswersTextBox.Clear();

            for (int i = 0; i < cleanLines.Length; i += 2)
            {
                questionsAndAnswersTextBox.AppendText(
                    $"Q: {cleanLines[i]}{Environment.NewLine}" +
                    $"A: {cleanLines[i + 1]}{Environment.NewLine}{Environment.NewLine}"
                );
                qC++;
                aC++;
            }

            questionCountLabel.Text = "Q-COUNT: " + Convert.ToString(qC);
            answersCountLabel.Text = "A-COUNT: " + Convert.ToString(aC);
        }

        private void hideQuestionsAndAnswersCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (hideQuestionsAndAnswersCheckBox.Checked) { questionsAndAnswersTextBox.Visible = false; }
            if (!hideQuestionsAndAnswersCheckBox.Checked) { questionsAndAnswersTextBox.Visible = true; }
        }

        private void startQuizButton_Click(object sender, EventArgs e)
        {
            nextQuestionLogic();
        }

        private void answerLabel_Click(object sender, EventArgs e)
        {
            answerLabel.BackColor = Color.Transparent;
        }

        void nextQuestionLogic()
        {
            if (remainingQuestions.Count == 0)
            {
                questionLabel.Text = "Quiz finished!";
                answerLabel.Text = "";
                return;
            }

            int index = rng.Next(remainingQuestions.Count);
            currentQuestion = remainingQuestions[index];

            questionLabel.Text = currentQuestion.Question;
            answerLabel.Text = currentQuestion.Answer;
            answerLabel.BackColor = Color.Black; // hide answer initially
        }

        private void correctButton_Click(object sender, EventArgs e)
        {
            c++;
            correctCountLabel.Text = c.ToString();

            if (remainingQuestions.Count == 0) return;

            correctQuestions.Add(currentQuestion);
            remainingQuestions.Remove(currentQuestion);

            nextQuestionLogic();
        }

        private void incorrectButton_Click(object sender, EventArgs e)
        {
            inc++;
            incorrectCountLabel.Text = inc.ToString();

            if (remainingQuestions.Count == 0) return;

            incorrectQuestions.Add(currentQuestion);
            remainingQuestions.Remove(currentQuestion);

            nextQuestionLogic();
        }
    }
}

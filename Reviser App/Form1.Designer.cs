namespace Reviser_App
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            questionLabel = new Label();
            label2 = new Label();
            answerLabel = new Label();
            label3 = new Label();
            incorrectButton = new Button();
            correctButton = new Button();
            loadButton = new Button();
            questionsAndAnswersTextBox = new TextBox();
            hideQuestionsAndAnswersCheckBox = new CheckBox();
            restartQuizButton = new Button();
            startQuizButton = new Button();
            questionCountLabel = new Label();
            answersCountLabel = new Label();
            correctCountLabel = new Label();
            incorrectCountLabel = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(657, 79);
            label1.Name = "label1";
            label1.Size = new Size(134, 32);
            label1.TabIndex = 0;
            label1.Text = "QUESTION";
            // 
            // questionLabel
            // 
            questionLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            questionLabel.Location = new Point(366, 153);
            questionLabel.Name = "questionLabel";
            questionLabel.Size = new Size(728, 134);
            questionLabel.TabIndex = 1;
            questionLabel.Text = "question is shown here";
            questionLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(657, 287);
            label2.Name = "label2";
            label2.Size = new Size(116, 32);
            label2.TabIndex = 2;
            label2.Text = "ANSWER";
            // 
            // answerLabel
            // 
            answerLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            answerLabel.Location = new Point(366, 425);
            answerLabel.Name = "answerLabel";
            answerLabel.Size = new Size(728, 216);
            answerLabel.TabIndex = 3;
            answerLabel.Text = "answer is shown here";
            answerLabel.TextAlign = ContentAlignment.MiddleCenter;
            answerLabel.Click += answerLabel_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(621, 319);
            label3.Name = "label3";
            label3.Size = new Size(180, 32);
            label3.TabIndex = 4;
            label3.Text = "click to reveal!";
            // 
            // incorrectButton
            // 
            incorrectButton.BackColor = Color.Red;
            incorrectButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            incorrectButton.ForeColor = SystemColors.ButtonHighlight;
            incorrectButton.Location = new Point(544, 644);
            incorrectButton.Name = "incorrectButton";
            incorrectButton.Size = new Size(145, 75);
            incorrectButton.TabIndex = 5;
            incorrectButton.Text = "INCORRECT";
            incorrectButton.UseVisualStyleBackColor = false;
            incorrectButton.Click += incorrectButton_Click;
            // 
            // correctButton
            // 
            correctButton.BackColor = Color.Green;
            correctButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            correctButton.ForeColor = SystemColors.ButtonHighlight;
            correctButton.Location = new Point(695, 644);
            correctButton.Name = "correctButton";
            correctButton.Size = new Size(145, 75);
            correctButton.TabIndex = 6;
            correctButton.Text = "CORRECT";
            correctButton.UseVisualStyleBackColor = false;
            correctButton.Click += correctButton_Click;
            // 
            // loadButton
            // 
            loadButton.BackColor = Color.FromArgb(128, 128, 255);
            loadButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            loadButton.ForeColor = SystemColors.ButtonHighlight;
            loadButton.Location = new Point(134, 111);
            loadButton.Name = "loadButton";
            loadButton.Size = new Size(115, 61);
            loadButton.TabIndex = 7;
            loadButton.Text = "LOAD";
            loadButton.UseVisualStyleBackColor = false;
            loadButton.Click += loadButton_Click;
            // 
            // questionsAndAnswersTextBox
            // 
            questionsAndAnswersTextBox.Location = new Point(35, 178);
            questionsAndAnswersTextBox.Multiline = true;
            questionsAndAnswersTextBox.Name = "questionsAndAnswersTextBox";
            questionsAndAnswersTextBox.ScrollBars = ScrollBars.Vertical;
            questionsAndAnswersTextBox.Size = new Size(325, 449);
            questionsAndAnswersTextBox.TabIndex = 8;
            // 
            // hideQuestionsAndAnswersCheckBox
            // 
            hideQuestionsAndAnswersCheckBox.AutoSize = true;
            hideQuestionsAndAnswersCheckBox.Location = new Point(277, 153);
            hideQuestionsAndAnswersCheckBox.Name = "hideQuestionsAndAnswersCheckBox";
            hideQuestionsAndAnswersCheckBox.Size = new Size(51, 19);
            hideQuestionsAndAnswersCheckBox.TabIndex = 9;
            hideQuestionsAndAnswersCheckBox.Text = "Hide";
            hideQuestionsAndAnswersCheckBox.UseVisualStyleBackColor = true;
            hideQuestionsAndAnswersCheckBox.CheckedChanged += hideQuestionsAndAnswersCheckBox_CheckedChanged;
            // 
            // restartQuizButton
            // 
            restartQuizButton.BackColor = Color.FromArgb(255, 255, 128);
            restartQuizButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            restartQuizButton.ForeColor = SystemColors.ActiveCaptionText;
            restartQuizButton.Location = new Point(562, 725);
            restartQuizButton.Name = "restartQuizButton";
            restartQuizButton.Size = new Size(115, 61);
            restartQuizButton.TabIndex = 10;
            restartQuizButton.Text = "RESTART";
            restartQuizButton.UseVisualStyleBackColor = false;
            // 
            // startQuizButton
            // 
            startQuizButton.BackColor = Color.FromArgb(255, 255, 128);
            startQuizButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            startQuizButton.ForeColor = SystemColors.ActiveCaptionText;
            startQuizButton.Location = new Point(710, 725);
            startQuizButton.Name = "startQuizButton";
            startQuizButton.Size = new Size(115, 61);
            startQuizButton.TabIndex = 11;
            startQuizButton.Text = "START";
            startQuizButton.UseVisualStyleBackColor = false;
            startQuizButton.Click += startQuizButton_Click;
            // 
            // questionCountLabel
            // 
            questionCountLabel.AutoSize = true;
            questionCountLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            questionCountLabel.Location = new Point(35, 644);
            questionCountLabel.Name = "questionCountLabel";
            questionCountLabel.Size = new Size(139, 32);
            questionCountLabel.TabIndex = 12;
            questionCountLabel.Text = "Q-COUNT: ";
            // 
            // answersCountLabel
            // 
            answersCountLabel.AutoSize = true;
            answersCountLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            answersCountLabel.Location = new Point(35, 686);
            answersCountLabel.Name = "answersCountLabel";
            answersCountLabel.Size = new Size(138, 32);
            answersCountLabel.TabIndex = 13;
            answersCountLabel.Text = "A-COUNT: ";
            // 
            // correctCountLabel
            // 
            correctCountLabel.AutoSize = true;
            correctCountLabel.BackColor = Color.Lime;
            correctCountLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            correctCountLabel.Location = new Point(865, 662);
            correctCountLabel.Name = "correctCountLabel";
            correctCountLabel.Size = new Size(28, 32);
            correctCountLabel.TabIndex = 15;
            correctCountLabel.Text = "0";
            // 
            // incorrectCountLabel
            // 
            incorrectCountLabel.AutoSize = true;
            incorrectCountLabel.BackColor = Color.Red;
            incorrectCountLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            incorrectCountLabel.Location = new Point(489, 662);
            incorrectCountLabel.Name = "incorrectCountLabel";
            incorrectCountLabel.Size = new Size(28, 32);
            incorrectCountLabel.TabIndex = 14;
            incorrectCountLabel.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1106, 834);
            Controls.Add(correctCountLabel);
            Controls.Add(incorrectCountLabel);
            Controls.Add(answersCountLabel);
            Controls.Add(questionCountLabel);
            Controls.Add(startQuizButton);
            Controls.Add(restartQuizButton);
            Controls.Add(hideQuestionsAndAnswersCheckBox);
            Controls.Add(questionsAndAnswersTextBox);
            Controls.Add(loadButton);
            Controls.Add(correctButton);
            Controls.Add(incorrectButton);
            Controls.Add(label3);
            Controls.Add(answerLabel);
            Controls.Add(label2);
            Controls.Add(questionLabel);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Reviser";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label questionLabel;
        private Label label2;
        private Label answerLabel;
        private Label label3;
        private Button incorrectButton;
        private Button correctButton;
        private Button loadButton;
        private TextBox questionsAndAnswersTextBox;
        private CheckBox hideQuestionsAndAnswersCheckBox;
        private Button restartQuizButton;
        private Button startQuizButton;
        private Label questionCountLabel;
        private Label answersCountLabel;
        private Label correctCountLabel;
        private Label incorrectCountLabel;
    }
}

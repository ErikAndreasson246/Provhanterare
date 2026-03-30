namespace Provhanterare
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
            frågeNummer = new Label();
            frågeText = new Label();
            ordetFrågaText = new Label();
            answerTextBox = new TextBox();
            nextQuestionButton = new Button();
            alternativ1Knapp = new Button();
            alternativ2Knapp = new Button();
            alternativ3Knapp = new Button();
            alternativ4Knapp = new Button();
            pointsText = new Label();
            ordetPointsText = new Label();
            dinaSvarText = new Label();
            SuspendLayout();
            // 
            // frågeNummer
            // 
            frågeNummer.AutoSize = true;
            frågeNummer.Location = new Point(394, 40);
            frågeNummer.Name = "frågeNummer";
            frågeNummer.Size = new Size(17, 20);
            frågeNummer.TabIndex = 1;
            frågeNummer.Text = "0";
            // 
            // frågeText
            // 
            frågeText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            frågeText.Location = new Point(12, 76);
            frågeText.Name = "frågeText";
            frågeText.Size = new Size(776, 39);
            frågeText.TabIndex = 2;
            frågeText.Text = "Här står frågan";
            frågeText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ordetFrågaText
            // 
            ordetFrågaText.AutoSize = true;
            ordetFrågaText.Location = new Point(348, 40);
            ordetFrågaText.Name = "ordetFrågaText";
            ordetFrågaText.Size = new Size(49, 20);
            ordetFrågaText.TabIndex = 0;
            ordetFrågaText.Text = "Fråga:";
            // 
            // answerTextBox
            // 
            answerTextBox.Location = new Point(142, 137);
            answerTextBox.Multiline = true;
            answerTextBox.Name = "answerTextBox";
            answerTextBox.Size = new Size(498, 264);
            answerTextBox.TabIndex = 7;
            answerTextBox.Visible = false;
            answerTextBox.TextChanged += answerTextBox_TextChanged;
            // 
            // nextQuestionButton
            // 
            nextQuestionButton.Location = new Point(646, 272);
            nextQuestionButton.Name = "nextQuestionButton";
            nextQuestionButton.Size = new Size(126, 29);
            nextQuestionButton.TabIndex = 8;
            nextQuestionButton.Text = "Next Question";
            nextQuestionButton.UseVisualStyleBackColor = true;
            nextQuestionButton.Click += nextQuestionButton_Click;
            // 
            // alternativ1Knapp
            // 
            alternativ1Knapp.Location = new Point(142, 137);
            alternativ1Knapp.Name = "alternativ1Knapp";
            alternativ1Knapp.Size = new Size(246, 129);
            alternativ1Knapp.TabIndex = 3;
            alternativ1Knapp.Tag = "1";
            alternativ1Knapp.Text = "alternativ1";
            alternativ1Knapp.UseVisualStyleBackColor = true;
            alternativ1Knapp.Click += alternativKnapp_Click;
            // 
            // alternativ2Knapp
            // 
            alternativ2Knapp.Location = new Point(394, 137);
            alternativ2Knapp.Name = "alternativ2Knapp";
            alternativ2Knapp.Size = new Size(246, 129);
            alternativ2Knapp.TabIndex = 9;
            alternativ2Knapp.Tag = "2";
            alternativ2Knapp.Text = "alternativ2";
            alternativ2Knapp.UseVisualStyleBackColor = true;
            alternativ2Knapp.Click += alternativKnapp_Click;
            // 
            // alternativ3Knapp
            // 
            alternativ3Knapp.Location = new Point(142, 272);
            alternativ3Knapp.Name = "alternativ3Knapp";
            alternativ3Knapp.Size = new Size(246, 129);
            alternativ3Knapp.TabIndex = 10;
            alternativ3Knapp.Tag = "3";
            alternativ3Knapp.Text = "alternativ3";
            alternativ3Knapp.UseVisualStyleBackColor = true;
            alternativ3Knapp.Click += alternativKnapp_Click;
            // 
            // alternativ4Knapp
            // 
            alternativ4Knapp.Location = new Point(394, 272);
            alternativ4Knapp.Name = "alternativ4Knapp";
            alternativ4Knapp.Size = new Size(246, 129);
            alternativ4Knapp.TabIndex = 11;
            alternativ4Knapp.Tag = "4";
            alternativ4Knapp.Text = "alternativ4";
            alternativ4Knapp.UseVisualStyleBackColor = true;
            alternativ4Knapp.Click += alternativKnapp_Click;
            // 
            // pointsText
            // 
            pointsText.AutoSize = true;
            pointsText.Location = new Point(69, 9);
            pointsText.Name = "pointsText";
            pointsText.Size = new Size(17, 20);
            pointsText.TabIndex = 12;
            pointsText.Text = "0";
            pointsText.Visible = false;
            // 
            // ordetPointsText
            // 
            ordetPointsText.AutoSize = true;
            ordetPointsText.Location = new Point(12, 9);
            ordetPointsText.Name = "ordetPointsText";
            ordetPointsText.Size = new Size(51, 20);
            ordetPointsText.TabIndex = 13;
            ordetPointsText.Text = "Points:";
            ordetPointsText.Visible = false;
            // 
            // dinaSvarText
            // 
            dinaSvarText.Location = new Point(92, 9);
            dinaSvarText.Name = "dinaSvarText";
            dinaSvarText.Size = new Size(680, 412);
            dinaSvarText.TabIndex = 14;
            dinaSvarText.Text = "Dina Svar";
            dinaSvarText.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dinaSvarText);
            Controls.Add(ordetPointsText);
            Controls.Add(pointsText);
            Controls.Add(alternativ4Knapp);
            Controls.Add(alternativ3Knapp);
            Controls.Add(alternativ2Knapp);
            Controls.Add(nextQuestionButton);
            Controls.Add(answerTextBox);
            Controls.Add(alternativ1Knapp);
            Controls.Add(frågeText);
            Controls.Add(frågeNummer);
            Controls.Add(ordetFrågaText);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label frågeNummer;
        private Label frågeText;
        private Label ordetFrågaText;
        private Button alternativ1Knapp;
        private TextBox answerTextBox;
        private Button nextQuestionButton;
        private Button alternativ2Knapp;
        private Button alternativ3Knapp;
        private Button alternativ4Knapp;
        private Label pointsText;
        private Label ordetPointsText;
        private Label dinaSvarText;
    }
}

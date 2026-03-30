namespace Provhanterare
{
    public partial class Form1 : Form
    {
        //Här står alla frågor

        private string[] questions =
        /*1*/ [ "Vad av följande kan du inte programmera en dator till att göra?",
        /*2*/   "Vad betyder binärkod?",
        /*3*/   "Vad gör en kompilator?",
        /*4*/   "Vad menas det med att ett språk är objektorienterat?",
        /*5*/   "Vad menas med maskininlärning?",
        /*6*/   "När skapades den första programmerbara datorn?",
        /*7*/   "Vilket av följande val beskriver Moores lag?",

        /*8*/   "Kommer Moores lag att följas i framtiden? Motivera!",
        /*9*/   "Ta ställning till följande seriebild xkcd: Tasks, är exemplet utdaterat?",
        /*10*/  "Redogör för vad open-source är samt dess nackdelar och fördelar.",
        /*11*/  "Varför är det viktigt att hålla en konsekvent kodnings stil? Ex variabelnamngivning m.m.",
        /*12*/  "Varför behöver applikationer olika versioner för olika operativsystem?",
        /*13*/  "Hur har AI påverkat programmeringens möjligheter och begränsningar?" ];

        //Här är några viktiga variabler som hjälper till att hålla koll på din progress och används för att hantera dina svar

        private int currentQuestion = 1;

        private int[] correctAlternatives = [3, 2, 1, 4, 2, 1, 2];

        private int points = 0;

        int chosenAlternative = 0;

        List<string> textQuestionAnswers = new List<string>();
      

        //Detta är en dubbel array. Det är en array som innehåller massa andra arrayer och de innehåller
        //i sin tur alla alternativ för varje fråga. Jag tyckte detta sättet var det enklaste eftersom då kan
        //jag koppla alla fyra alternativ för en fråga med ett index som beskriver vilken fråga vi är på.

        private string[][] questionAlternatives =
        /*1*/   [["a) Generera ett svar baserat på vad du frågar.", "b) Förstöra sig själv.",
                "c) Tänka som en människa.", "d) Förutse vädret."],

        /*2*/   ["a) Ett annat ord för JavaScript.", "b) Kod som endast består av 1 och 0.",
                "c) Ett system som omvandlar bokstäver till siffror.", "d) Kod som användes förr men inte längre."],

        /*3*/   ["a) Omvandlar olika kodspråk till binärkod", "b) Optimerar spel innan de släpps.",
                "c) Omvandlar gamla kodspråk till nya kodspråk.", "d) Skannar kod och letar efter fel."],

        /*4*/   ["a) När logik utför all kod.", "b) När det är strukturerat och fint.",
                "c) Ett script som ligger på ett gameobject när du skapar ett spel.", "d) När kod ligger i objekt i stället för logik."],


        /*5*/   ["a) En kurs där man lär sig om maskiner.", "b) När man tränar en AI genom att ge den input om olika ämnen. ",
                "c) En period på ett nytt jobb där du lär dig hur t.ex en grävmaskin funkar.", "d) En kurs för maskiner."],

        /*6*/   ["a) 1941", "b) 1951",
                "c) 1961", "d) 1971"],

        /*7*/   ["a) Att spänning =  resistans x ström (U = R x I)", "b) Att antalet transistorer på ett chip ökar exponentiellt.",
                "c) Storleken på datorer ökar proportionellt med deras prestanda.", "d) När du räknar ut längden på en hypotenusa (a² + b² = c²)"]];

        public Form1()
        {
            InitializeComponent();

            FixQuestion();

            GetAnswerMethod();
        }


        //Denna knapp kör allting som behöver köras när man går till nästa fråga.

        private void nextQuestionButton_Click(object sender, EventArgs e)
        {
            HandleAnswer();

            currentQuestion++;

            FixQuestion();
        }


        //Den här funktionen fixar i ordning nästa fråga genom att först kolla ifall det är
        //en flervalsfråga eller en text fråga.

        private void FixQuestion()
        {
            GetAnswerMethod();

            if (currentQuestion <= 13)
            {
                frågeNummer.Text = currentQuestion.ToString();
                frågeText.Text = questions[currentQuestion - 1];
                answerTextBox.Text = "";
                nextQuestionButton.Visible = false;
            }
        }

        //Denna funktion ger frågan det utseende den behöver för att kunna bli besvarad.
        private void GetAnswerMethod()
        {
            if (currentQuestion <= 7)
            {
                alternativ1Knapp.Text = questionAlternatives[currentQuestion - 1][0];
                alternativ2Knapp.Text = questionAlternatives[currentQuestion - 1][1];
                alternativ3Knapp.Text = questionAlternatives[currentQuestion - 1][2];
                alternativ4Knapp.Text = questionAlternatives[currentQuestion - 1][3];
            }
            else if (currentQuestion <= 13)
            {
                alternativ1Knapp.Visible = false;
                alternativ2Knapp.Visible = false;
                alternativ3Knapp.Visible = false;
                alternativ4Knapp.Visible = false;
                answerTextBox.Visible = true;

                //Denna if sats ändrar texten til Finish istället för next question vid sista frågan då det inte finns någon mer.
                if (currentQuestion == 13)
                {
                    nextQuestionButton.Text = "Finish";
                }
            }

            //Denna körs ifall alla frågor är slut.
            else
            {
                nextQuestionButton.Visible = false;
                frågeText.Visible = false;

                answerTextBox.Visible = false;
                ordetFrågaText.Visible = false;
                frågeNummer.Visible = false;

                ordetPointsText.Visible = true;
                pointsText.Visible = true;

                dinaSvarText.Visible = true;

                FixAnswerList();
            }
        }

        //Detta är en funktion som körs när man klicka på någon utav alternativ knapparna och beroende på knappens tag
        //Sparar den vilket alternativ den tryckte på
        private void alternativKnapp_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                chosenAlternative = Convert.ToInt32(btn.Tag);
            }
            nextQuestionButton.Visible = true;
        }

        //Denna är endast för att när man börjat skriva på en textfråga så kommer nextquestion knappen upp.
        private void answerTextBox_TextChanged(object sender, EventArgs e)
        {
            nextQuestionButton.Visible = true;
        }

        //Denna funktion sparar dina poäng på flervalsfrågorna och den sparar också alla text svar i en lista.
        private void HandleAnswer()
        {
            if (currentQuestion <= 7)
            {
                if (chosenAlternative == correctAlternatives[currentQuestion - 1])
                {
                    points++;
                    pointsText.Text = points.ToString();
                }
            }
            else if (currentQuestion <= 13)
            {
                textQuestionAnswers.Add(answerTextBox.Text);
            }
        }

        //Denna funktion skriver ut listan med alla dina svar efter frågorna är slut.
        private void FixAnswerList()
        {
            dinaSvarText.Text = "";
            for (int i = 0; i < textQuestionAnswers.Count; i++)
            {

                dinaSvarText.Text += (i + 1) + ". " + textQuestionAnswers[i] + "     ";

            }
        }

    }
}

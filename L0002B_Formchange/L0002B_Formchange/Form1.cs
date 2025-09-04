namespace L0002B_Formchange
{
    public partial class Form1 : Form
    {
        // Array med tillgängliga valörer i fallande ordning
        private readonly int[] denominations = { 500, 200, 100, 50, 20, 10, 5, 1 };
        
        public Form1()
        {
            InitializeComponent();
            this.Text = "Växelräknare"; // Sätter fönstrets titel
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Kontrollerar att inmatningen är giltiga heltal
            if (!int.TryParse(textBox2.Text, out int price) || !int.TryParse(textBox1.Text, out int paid))
            {
                MessageBox.Show("Vänligen ange giltiga heltal.", "Fel", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kontrollerar om kunden betalat tillräckligt
            if (paid < price)
            {
                MessageBox.Show($"För lite betalt! Saknas {price - paid} kr", "Fel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Beräknar växelbeloppet
            int change = paid - price;
            
            // Om ingen växel behövs
            if (change == 0)
            {
                MessageBox.Show("Ingen växel behövs!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Bygger upp resultatet med växelspecifikation
            var result = new System.Text.StringBuilder("Växel tillbaka:\n\n");
            int remainingChange = change;

            // Går igenom alla valörer och beräknar antal av varje
            foreach (int denomination in denominations)
            {
                int count = remainingChange / denomination;
                if (count > 0)
                {
                    string unit = GetDenominationName(denomination, count);
                    result.AppendLine($"{count} {unit}");
                    remainingChange %= denomination;
                }
            }

            // Visar resultatet i en meddelanderuta
            MessageBox.Show(result.ToString(), $"Växel: {change} kr", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Returnerar rätt benämning för valören baserat på antal
        private string GetDenominationName(int denomination, int count)
        {
            return denomination switch
            {
                500 => count == 1 ? "femhundralapp" : "femhundralappar",
                200 => count == 1 ? "tvåhundralapp" : "tvåhundralappar",
                100 => count == 1 ? "hundralapp" : "hundralappar",
                50 => count == 1 ? "femtiolapp" : "femtiolappar",
                20 => count == 1 ? "tjuga" : "tjugor",
                10 => count == 1 ? "tiokrona" : "tiokronor",
                5 => count == 1 ? "femkrona" : "femkronor",
                1 => count == 1 ? "enkrona" : "enkronor",
                _ => ""
            };
        }

        // Avslutar programmet när användaren klickar på Avsluta-knappen
        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Oanvända event handlers som kan tas bort om de inte behövs
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}

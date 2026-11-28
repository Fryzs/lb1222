using System.Globalization;

namespace lb122
{
    public partial class Form1 : Form
    {
        private readonly CreditCalculator calculator = new CreditCalculator();

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            comboBoxBank.SelectedIndex = 0;
        }

        private ICreditStrategy? GetSelectedStrategy() => comboBoxBank.SelectedItem?.ToString() switch
        {
            "PrivatBank" => new PrivatBankStrategy(),
            "MonoBank" => new MonoBankStrategy(),
            "OschadBank" => new OschadBankStrategy(),
            _ => null,
        };

        private void button1_Click(object sender, EventArgs e)
        {
            // Раніше будь-яка помилка ловилась порожнім catch і показувалась як
            // "Invalid input", тож було незрозуміло, яке саме поле неправильне.
            string amountText = textBoxAmount.Text.Trim().Replace(',', '.');
            if (!double.TryParse(amountText, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount) || amount <= 0)
            {
                ShowInputError("Credit amount must be a positive number.", textBoxAmount);
                return;
            }

            if (!int.TryParse(textBoxMonths.Text.Trim(), out int months) || months <= 0)
            {
                ShowInputError("Months must be a positive whole number.", textBoxMonths);
                return;
            }

            if (GetSelectedStrategy() is not { } strategy)
            {
                ShowInputError("Select a bank.", comboBoxBank);
                return;
            }

            calculator.SetStrategy(strategy);
            double overpayment = calculator.Calculate(amount, months);
            labelResult.Text = $"{strategy.GetBankName()} overpayment: {overpayment:F2} UAH";
        }

        private void ShowInputError(string message, Control field)
        {
            MessageBox.Show(this, message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
        }
    }
}

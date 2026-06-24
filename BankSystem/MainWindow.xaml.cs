using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace BankSystem
{
    public partial class MainWindow : Window
    {
        private AccountManager<string> manager;
        private string dataFilePath;

        public MainWindow()
        {
            InitializeComponent();

            manager = new AccountManager<string>();
            Console.SetOut(new TextBoxOutputter(TxtConsole));

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            dataFilePath = Path.Combine(desktopPath, "BankData.txt");

            Console.WriteLine("System Booted. Ready for commands.\n==============================");
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            GridAccounts.ItemsSource = null;
            GridAccounts.ItemsSource = manager.GetAllAccounts();
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string type = ((ComboBoxItem)CmbType.SelectedItem).Content.ToString();
                string accNo = TxtAccNo.Text.Trim();
                string name = TxtName.Text;
                double initialDeposit = double.Parse(TxtAmount.Text);

                if (manager.FindAccount(accNo) != null)
                {
                    MessageBox.Show("Account number already exists!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                manager.CreateAccount(type, accNo, name, initialDeposit);
                TxtStatus.Text = $"Created {type} account {accNo}.";
                RefreshGrid();
            }
            catch (Exception) { MessageBox.Show("Invalid input."); }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string accNo = TxtAccNo.Text.Trim();
                BankAccount<string> acc = manager.FindAccount(accNo);

                if (acc != null)
                {
                    if (acc.Balance != 0)
                    {
                        MessageBox.Show("Cannot close account. Balance must be zero.\nWithdraw or transfer remaining funds first.");
                        return;
                    }

                    manager.CloseAccount(accNo);
                    TxtStatus.Text = $"Closed account {accNo}.";
                    RefreshGrid();
                }
            }
            catch (Exception) { MessageBox.Show("Invalid Account Number."); }
        }

        private void BtnDeposit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string accNo = TxtAccNo.Text.Trim();
                double amount = double.Parse(TxtAmount.Text);

                BankAccount<string> acc = manager.FindAccount(accNo);

                if (acc != null)
                {
                    acc.deposit(amount);
                    RefreshGrid();
                }
            }
            catch (Exception) { MessageBox.Show("Invalid input."); }
        }

        private void BtnWithdraw_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string accNo = TxtAccNo.Text.Trim();
                double amount = double.Parse(TxtAmount.Text);

                BankAccount<string> acc = manager.FindAccount(accNo);

                if (acc != null)
                {
                    acc.withdraw(amount);
                    RefreshGrid();
                }
            }
            catch (Exception) { MessageBox.Show("Invalid input."); }
        }

        private void BtnTransfer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fromAcc = TxtTransferFrom.Text.Trim();
                string toAcc = TxtTransferTo.Text.Trim();
                double amount = double.Parse(TxtTransferAmount.Text);

                if (manager.TransferFunds(fromAcc, toAcc, amount))
                {
                    Console.WriteLine($"Transferred ${amount} from {fromAcc} to {toAcc}");
                    RefreshGrid();
                }
                else { MessageBox.Show("Transfer failed."); }
            }
            catch (Exception) { MessageBox.Show("Invalid input."); }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            manager.SaveSystemData(dataFilePath);
        }

        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            manager.LoadSystemData(dataFilePath);
            RefreshGrid();
        }

        private void BtnSummary_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string accNo = TxtAccNo.Text.Trim();
                Console.WriteLine("\n--- Requesting Summary ---");
                manager.GenerateAccountSummary(accNo);
            }
            catch { MessageBox.Show("Please enter a valid Account Number on the left first."); }
        }

        private void BtnInterest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string accNo = TxtAccNo.Text.Trim();
                BankAccount<string> acc = manager.FindAccount(accNo);

                Console.WriteLine("\n--- Applying Interest ---");

                if (acc is SavingsAccount<string> sa)
                {
                    sa.CalculateInterest();
                    RefreshGrid(); 
                }
                else if (acc != null)
                {
                    Console.WriteLine("Interest can only be applied to Savings Accounts.");
                }
            }
            catch { MessageBox.Show("Please enter a valid Account Number on the left first."); }
        }

        private void BtnApplyPolicy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string accNo = TxtAccNo.Text.Trim();
                BankAccount<string> acc = manager.FindAccount(accNo);

                Console.WriteLine($"\n--- Applying Policy to {accNo} ---");

                if (acc != null)
                {
                    acc.ApplyAccountPolicy();
                }
            }
            catch { MessageBox.Show("Please enter a valid Account Number on the left first."); }
        }

        private void BtnCompanyPolicy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string accNo = TxtAccNo.Text.Trim();
                BankAccount<string> acc = manager.FindAccount(accNo);

                Console.WriteLine("\n--- Company Policy ---");
                if (acc != null) acc.DisplayCompanyPolicy();
            }
            catch { MessageBox.Show("Please enter a valid Account Number on the left first."); }
        }

        private void BtnClearConsole_Click(object sender, RoutedEventArgs e)
        {
            TxtConsole.Clear();
        }
    }

    
    public class TextBoxOutputter : TextWriter
    {
        private TextBox textBox;
        public TextBoxOutputter(TextBox output) { textBox = output; }

        public override void WriteLine(string value)
        {
            textBox.Dispatcher.Invoke(new Action(() => {
                textBox.AppendText(value + "\n");
                textBox.ScrollToEnd();
            }));
        }

        public override void Write(string value)
        {
            textBox.Dispatcher.Invoke(new Action(() => {
                textBox.AppendText(value);
                textBox.ScrollToEnd();
            }));
        }

        public override Encoding Encoding => Encoding.UTF8;
    }
}

using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace XueThao_FederalTaxes
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            btnCalculate.IsEnabled = false;
            txtDate.Text = string.Empty;
        }

        private void cboNumberofDependants_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboNumberofDependants.SelectedItem != null)
            {
                // Get the selected number (as text)
                string selectedValue = (cboNumberofDependants.SelectedItem as ComboBoxItem).Content.ToString();

                // Convert to integer
                int number = int.Parse(selectedValue);

                // Multiply by 5000
                int result = number * 5000;

                // Display in the Dependants textbox
                txtDependants.Text = result.ToString("C0"); // formats as currency

                ValidateForm();
            }
        }

        private void FilingStatus_Checked(object sender, RoutedEventArgs e)
        {
            double filingRate = 0;

            if (radSingle.IsChecked == true)
                filingRate = 0.25;   // 25%
            else if (radMarriedSeparate.IsChecked == true)
                filingRate = 0.22;   // 22%
            else if (radMarriedJointly.IsChecked == true)
                filingRate = 0.18;   // 18%
            else if (radHOH.IsChecked == true)
                filingRate = 0.20;   // 20%

            // Display the percentage somewhere
            txtTaxLiability.Text = filingRate.ToString("P0");

            ValidateForm();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
        "Are You Sure",
        "Exit Confirmation",
        MessageBoxButton.YesNo,
        MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();   // closes the program
            }
            // If No, do nothing
        }

        private void btnClearFields_Click(object sender, RoutedEventArgs e)
        {
            // Clear editable text boxes
            txtGrossIncome.Text = "";
            txtTaxesPaid.Text = "";
            txtMortgageInterest.Text = "";
            txtCharitableDeduction.Text = "";
            txtDate.Text = "";

            // Clear calculated fields
            txtDeductions.Text = "$";
            txtAGI.Text = "$";
            txtTaxLiability.Text = "$";
            txtRefundOrOweAmount.Text = "$";
            txtDependants.Text = "$";
            txtRefundOrOweDisplay.Text = "Refund/Owe";
            txtNetIncome.Text = "$";

            // Reset ComboBox
            cboNumberofDependants.SelectedIndex = -1;

            // Reset radio buttons
            radSingle.IsChecked = false;
            radMarriedSeparate.IsChecked = false;
            radMarriedJointly.IsChecked = false;
            radHOH.IsChecked = false;

            // Optional: return focus to the first input field
            txtGrossIncome.Focus();

            cldCalendar.SelectedDate = null;
            cldCalendar.SelectedDates.Clear();

            ValidateForm();
        }

        private void txtLastName_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Allow only alphabetic characters
            e.Handled = !e.Text.All(char.IsLetter);
        }

        private void txtFirstName_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Allow only alphabetic characters
            e.Handled = !e.Text.All(char.IsLetter);

        }

        private void txtSSN_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Block anything that is not a digit
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void txtGrossIncome_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Block anything that is not a digit
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void txtTaxesPaid_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Block anything that is not a digit
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void txtMortgageInterest_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Block anything that is not a digit
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void txtCharitableDeduction_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Block anything that is not a digit
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void txtGrossIncome_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb == null)
                return;

            // Remove the $ and commas so we can parse the number
            string raw = new string(tb.Text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(raw))
            {
                tb.Text = "$";
                tb.CaretIndex = tb.Text.Length;
                return;
            }

            // Convert to number
            if (double.TryParse(raw, out double value))
            {
                tb.Text = value.ToString("$#,0");
                tb.CaretIndex = tb.Text.Length; // keep cursor at end

            }

            ValidateForm();
        }

        private void txtTaxesPaid_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb == null)
                return;

            // Remove the $ and commas so we can parse the number
            string raw = new string(tb.Text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(raw))
            {
                tb.Text = "$";
                tb.CaretIndex = tb.Text.Length;
                return;
            }

            // Convert to number
            if (double.TryParse(raw, out double value))
            {
                tb.Text = value.ToString("$#,0");
                tb.CaretIndex = tb.Text.Length; // keep cursor at end
            }
        }

        private void txtMortgageInterest_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb == null)
                return;

            // Remove the $ and commas so we can parse the number
            string raw = new string(tb.Text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(raw))
            {
                tb.Text = "$";
                tb.CaretIndex = tb.Text.Length;
                return;
            }

            // Convert to number
            if (double.TryParse(raw, out double value))
            {
                tb.Text = value.ToString("$#,0");
                tb.CaretIndex = tb.Text.Length; // keep cursor at end
            }

        }

        private void txtCharitableDeduction_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb == null)
                return;

            // Remove the $ and commas so we can parse the number
            string raw = new string(tb.Text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(raw))
            {
                tb.Text = "$";
                tb.CaretIndex = tb.Text.Length;
                return;
            }

            // Convert to number
            if (double.TryParse(raw, out double value))
            {
                tb.Text = value.ToString("$#,0");
                tb.CaretIndex = tb.Text.Length; // keep cursor at end
            }

        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            // Convert inputs (strip $ where needed)
            double grossIncome = Convert.ToDouble(txtGrossIncome.Text.Replace("$", ""));
            double mortgageInt = Convert.ToDouble(txtMortgageInterest.Text.Replace("$", ""));
            double charity = Convert.ToDouble(txtCharitableDeduction.Text.Replace("$", ""));
            double depAmt = Convert.ToDouble(txtDependants.Text.Replace("$", ""));
            double taxesPaid = Convert.ToDouble(txtTaxesPaid.Text.Replace("$", ""));

            // 1. Total deductions
            double totalDeductions = mortgageInt + charity + depAmt;
            txtDeductions.Text = totalDeductions.ToString("C0");

            // 2. AGI
            double agi = grossIncome - totalDeductions;
            txtAGI.Text = agi.ToString("C0");

            // 3. Filing status percentage
            double filingRate = 0;

            if (radSingle.IsChecked == true)
                filingRate = 0.25;
            else if (radMarriedJointly.IsChecked == true)
                filingRate = 0.18;
            else if (radMarriedSeparate.IsChecked == true)
                filingRate = 0.22;
            else if (radHOH.IsChecked == true)
                filingRate = 0.20;

            // 4. Tax owed
            double taxLiability = agi * filingRate;
            txtTaxLiability.Text = taxLiability.ToString("C0");

            // 5. Net Income
            double netIncome = agi - taxLiability;
            txtNetIncome.Text = netIncome.ToString("C0");

            // 6. Refund, Owe or Break Even
            double difference = taxesPaid - taxLiability;

            if (difference > 0)
                txtRefundOrOweAmount.Text = $"{difference.ToString("C0")}";
            else if (difference < 0)
                txtRefundOrOweAmount.Text = $"{Math.Abs(difference).ToString("C0")}";
            else
                txtRefundOrOweAmount.Text = "Break Even";

            if (difference > 0)
                txtRefundOrOweDisplay.Text = "Refund";
            else if (difference < 0)
                txtRefundOrOweDisplay.Text = "Owe";
            else
                txtRefundOrOweDisplay.Text = "Break Even";

        }

        private void txtDependants_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtNetIncome_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtRefundOrOweDisplay_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private void ValidateForm()
        {
            bool hasGross = !string.IsNullOrWhiteSpace(txtGrossIncome.Text.Replace("$", ""));
            bool hasTaxesPaid = !string.IsNullOrWhiteSpace(txtTaxesPaid.Text.Replace("$", ""));
            bool hasMortgage = !string.IsNullOrWhiteSpace(txtMortgageInterest.Text.Replace("$", ""));
            bool hasCharity = !string.IsNullOrWhiteSpace(txtCharitableDeduction.Text.Replace("$", ""));
            bool hasDependants = cboNumberofDependants.SelectedIndex >= 0;

            bool hasFilingStatus =
                radSingle.IsChecked == true ||
                radMarriedSeparate.IsChecked == true ||
                radMarriedJointly.IsChecked == true ||
                radHOH.IsChecked == true;

            // Enable only if ALL required fields are filled
            btnCalculate.IsEnabled =
                hasGross &&
                hasTaxesPaid &&
                hasMortgage &&
                hasCharity &&
                hasDependants &&
                hasFilingStatus;
        }

        private void cldCalendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            Mouse.Capture(null); // release mouse capture to allow hover effects again

            // If a date was added to the selection, update the textbox
            if (e.AddedItems != null && e.AddedItems.Count > 0 && e.AddedItems[0] is DateTime added)
            {
                txtDate.Text = added.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture); // format as MM/dd/yyyy
                txtDate.Foreground = Brushes.Blue; // selected color
                return;
            }

            else
            {
                txtDate.Text = string.Empty;
            }
        }

        private void cldCalendar_MouseMove(object sender, MouseEventArgs e)
        {
            // If the date is already selected, we don't want to change the hover effect
            if (cldCalendar.SelectedDate.HasValue)
                return;

            // Find the element under the mouse
            var element = e.OriginalSource as DependencyObject;

            // Try to find a CalendarDayButton in the visual tree
            var dayButton = FindParent<CalendarDayButton>(element);

            // If we found a day button and it has a date, show the hover effect
            if (dayButton != null && dayButton.DataContext is DateTime hoveredDate)
            {
                txtDate.Text = hoveredDate.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture); // show hovered date
                txtDate.Foreground = Brushes.Red; // hover color
            }
        }
        private void cldCalendar_MouseEnter(object sender, MouseEventArgs e)
        {
            // change cursor to hand to indicate interactivity
            Mouse.OverrideCursor = Cursors.Hand;

            // if no date is selected, clear textbox to avoid confusion with hover text
            if (!cldCalendar.SelectedDate.HasValue)
            {
                txtDate.Text = string.Empty;
                txtDate.Foreground = Brushes.Black;
            }
        }
        private void cldCalendar_MouseLeave(object sender, MouseEventArgs e)
        {

            // Reset cursor
            Mouse.OverrideCursor = null;

            // if no date is selected, clear textbox to avoid confusion with hover text
            if (!cldCalendar.SelectedDate.HasValue)
            {
                txtDate.Text = string.Empty;
                txtDate.Foreground = Brushes.Black;
            }
        }

        private void lblDate_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Clicking the label should behave like clicking the textbox
            txtDate.Focus();
            txtDate.SelectionStart = txtDate.Text.Length;
        }

        private void lblDate_MouseEnter(object sender, MouseEventArgs e)
        {
            // Subtle hover effect
            lblDate.Foreground = Brushes.Red;
        }

        private void lblDate_MouseLeave(object sender, MouseEventArgs e)
        {
            // Revert hover effect
            lblDate.Foreground = Brushes.Black;
        }

        private void lblDate_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            DateTime dt;

            // If textbox has a valid date, use it; otherwise start from today
            if (!DateTime.TryParse(txtDate.Text, out dt))
                dt = DateTime.Today;

            // Scroll up = +1 day, scroll down = -1 day
            dt = e.Delta > 0 ? dt.AddDays(1) : dt.AddDays(-1);

            txtDate.Text = dt.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
            txtDate.Foreground = Brushes.Black;
        }

        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            while (child != null)
            {
                if (child is T parent)
                    return parent;

                child = VisualTreeHelper.GetParent(child);
            }

            return null;
        }

    }

}

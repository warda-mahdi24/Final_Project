using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Final_Project.RatesControl;

namespace Final_Project
{
    public partial class ConvertControl1 : UserControl
    {
        public ConvertControl1()
        {
            InitializeComponent();
            LoadLatestRatesAndCurrencies();

        }
        private List<string> favoritePairs = new List<string>();
        public event Action<string, string> FavoritePairAdded;

        private Dictionary<string, List<RatesControl.RateItem>> ratesByDate =
            new Dictionary<string, List<RatesControl.RateItem>>();

        private bool isLoadingCurrencies = false;

        private void btnExChange_Click(object sender, EventArgs e)
        {
            if (cmFrom.SelectedItem == null || cmTo.SelectedItem == null)
                return;

            object temp = cmFrom.SelectedItem;

            isLoadingCurrencies = true;
            cmFrom.SelectedItem = cmTo.SelectedItem;
            cmTo.SelectedItem = temp;
            isLoadingCurrencies = false;

            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                txtResult.Clear();
                return;
            }

            btnConv_Click(sender, e);
        }

        private decimal GetRate(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return 0m;

            string cleanCode = code.Trim();
            if (cleanCode == "USD")
                return 1m;

            if (LbLatDate == null || string.IsNullOrWhiteSpace(LbLatDate.Text))
                return 0m;

            string latestDate = LbLatDate.Text.Trim();
            if (!ratesByDate.ContainsKey(latestDate))
                return 0m;

            List<RatesControl.RateItem> latestRates = ratesByDate[latestDate];
            for (int i = 0; i < latestRates.Count; i++)
            {
                if (latestRates[i].Code != null && latestRates[i].Code.Trim() == cleanCode)
                    return latestRates[i].Rate;
            }

            return 0m;
        }

        private void PopulateCurrencyComboBoxes(string latestDate)
        {
            List<string> codes = new List<string>();

            if (!string.IsNullOrWhiteSpace(latestDate) && ratesByDate.ContainsKey(latestDate))
            {
                List<RatesControl.RateItem> dayRates = ratesByDate[latestDate];
                for (int i = 0; i < dayRates.Count; i++)
                {
                    string code = dayRates[i].Code;
                    if (!string.IsNullOrWhiteSpace(code))
                    {
                        string cleanCode = code.Trim();
                        if (!codes.Contains(cleanCode))
                            codes.Add(cleanCode);
                    }
                }
            }

            if (!codes.Contains("USD")) codes.Add("USD");
            if (!codes.Contains("ILS")) codes.Add("ILS");
            if (!codes.Contains("JOD")) codes.Add("JOD");
            if (!codes.Contains("EGB")) codes.Add("EGB");
            if (!codes.Contains("SAR")) codes.Add("SAR");
            if (!codes.Contains("AED")) codes.Add("AED");
            if (!codes.Contains("KWD")) codes.Add("KWD");
            if (!codes.Contains("QAR")) codes.Add("QAR");
            if (!codes.Contains("BHD")) codes.Add("BHD");
            if (!codes.Contains("OMR")) codes.Add("OMR");
            if (!codes.Contains("TRY")) codes.Add("TRY");

            codes.Sort();

            isLoadingCurrencies = true;

            cmFrom.Items.Clear();
            cmTo.Items.Clear();

            for (int i = 0; i < codes.Count; i++)
            {
                cmFrom.Items.Add(codes[i]);
                cmTo.Items.Add(codes[i]);
            }

            cmFrom.SelectedItem = codes.Contains("USD") ? "USD" : cmFrom.Items[0];
            cmTo.SelectedItem = codes.Contains("EUR") ? "EUR" : cmTo.Items[0];

            isLoadingCurrencies = false;
        }
        

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (e.KeyChar == '-')
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.')
            {
                if (txtAmount.Text.Contains("."))
                    e.Handled = true;
                return;
            }

            if (!char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnConv_Click(object sender, EventArgs e)
        {
            if (cmFrom.SelectedItem == null || cmTo.SelectedItem == null)
                return;

            string amountText = txtAmount.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(
                amountText,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal amount) || amount < 0)
            {
                MessageBox.Show("أدخل المبلغ بصورة صحيحة");
                return;
            }

            string fromCode = cmFrom.SelectedItem.ToString().Trim();
            string toCode = cmTo.SelectedItem.ToString().Trim();

            decimal sourceRate = GetRate(fromCode);
            decimal targetRate = GetRate(toCode);

            if (sourceRate == 0)
            {
                MessageBox.Show("تعذر العثور على سعر العملة المصدر.");
                return;
            }

            if (targetRate == 0)
            {
                MessageBox.Show("تعذر العثور على سعر العملة الهدف.");
                return;
            }

            decimal amountInUsd = (fromCode == "USD") ? amount : amount / sourceRate;
            decimal result = (toCode == "USD") ? amountInUsd : amountInUsd * targetRate;

            txtResult.Text = result.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
        }

        private void btnAddFav_Click(object sender, EventArgs e)
        {
            if (cmFrom.SelectedItem == null || cmTo.SelectedItem == null)
                return;

            string fromCode = cmFrom.SelectedItem.ToString().Trim();
            string toCode = cmTo.SelectedItem.ToString().Trim();

            if (fromCode == toCode)
            {
                MessageBox.Show("تنبيه، اختاري عملتين مختلفتين");
                return;
            }

            string pair = fromCode + " -> " + toCode;

            for (int i = 0; i < favoritePairs.Count; i++)
            {
                if (string.Equals(favoritePairs[i], pair, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("هذا الزوج موجود مسبقاً في المفضلة.");
                    return;
                }
            }

            favoritePairs.Add(pair);
            FavoritePairAdded?.Invoke(fromCode, toCode);


        }
        public void SetRatesByDate(Dictionary<string, List<RatesControl.RateItem>> loadedRates)
        {
            ratesByDate = loadedRates ?? new Dictionary<string, List<RatesControl.RateItem>>();
            LoadLatestRatesAndCurrencies();
        }

        private void LoadLatestRatesAndCurrencies()
        {  
            string latestDate = GetLatestDateKey();

            if (string.IsNullOrWhiteSpace(latestDate))
            {
                LbLatDate.Text = "لا يوجد بيانات";
                PopulateCurrencyComboBoxes("");
                return;
            }

            LbLatDate.Text = latestDate;
            PopulateCurrencyComboBoxes(latestDate);
            UpdateUnitRateLabel();
        }

        private string GetLatestDateKey()
        {
            if (ratesByDate == null || ratesByDate.Count == 0)
                return "";

            List<string> dates = new List<string>(ratesByDate.Keys);
            dates.Sort();
            return dates[dates.Count - 1];
        }
       
        public void ApplyFavoritePair(string fromCode, string toCode)
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
                return;

            string cleanFrom = fromCode.Trim().ToUpper();
            string cleanTo = toCode.Trim().ToUpper();

            isLoadingCurrencies = true;

            if (cmFrom.Items.Contains(cleanFrom))
                cmFrom.SelectedItem = cleanFrom;

            if (cmTo.Items.Contains(cleanTo))
                cmTo.SelectedItem = cleanTo;

            isLoadingCurrencies = false;
        }
        private void UpdateUnitRateLabel()
        {
            if (cmFrom.SelectedItem == null || cmTo.SelectedItem == null || ratesByDate == null || ratesByDate.Count == 0)
            {
                lblExchangeRate.Text = "1 USD = -";
                return;
            }

            string dateKey = LbLatDate.Text.Trim();
            if (string.IsNullOrWhiteSpace(dateKey) || !ratesByDate.ContainsKey(dateKey))
                dateKey = GetLatestDateKey();

            List<RatesControl.RateItem> dayRates = ratesByDate[dateKey];
            string fromCode = cmFrom.SelectedItem.ToString().Trim().ToUpper();
            string toCode = cmTo.SelectedItem.ToString().Trim().ToUpper();

            decimal fromRate = (fromCode == "USD") ? 1m : GetRateFromList(dayRates, fromCode);
            decimal toRate = (toCode == "USD") ? 1m : GetRateFromList(dayRates, toCode);

            if (fromRate <= 0m || toRate <= 0m)
            {
                lblExchangeRate.Text = "1 " + fromCode + " = -";
                return;
            }

            decimal unitValue = toRate / fromRate;
            lblExchangeRate.Text = "1 " + fromCode + " = " + unitValue.ToString("0.####") + " " + toCode;
        }

        private decimal GetRateFromList(List<RatesControl.RateItem> list, string code)
        {
            if (list == null)
                return 0m;

            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i].Code, code, StringComparison.OrdinalIgnoreCase))
                    return list[i].Rate;
            }

            return 0m;
        }
    }



    
}   
    


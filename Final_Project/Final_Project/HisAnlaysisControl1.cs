using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class HisAnlaysisControl1 : UserControl
    {
        public HisAnlaysisControl1()
        {
            InitializeComponent();
        }
        private Dictionary<string, List<RatesControl.RateItem>> ratesByDate =
    new Dictionary<string, List<RatesControl.RateItem>>();

        private bool isLoadingDates = false;
        private void PopulateDateComboBoxes()
        {
            isLoadingDates = true;
            cmFromDate.Items.Clear();
            cmToDate.Items.Clear();

            if (ratesByDate == null || ratesByDate.Count == 0)
            {
                isLoadingDates = false;
                return;
            }
            List<string> dates = new List<string>(ratesByDate.Keys);
            dates.Sort();

            for (int i = 0; i < dates.Count; i++)
            {
                cmFromDate.Items.Add(dates[i]);
                cmToDate.Items.Add(dates[i]);
            }

            cmFromDate.SelectedIndex = 0;
            cmToDate.SelectedIndex = dates.Count - 1;
            isLoadingDates = false;
        }
        private bool CheckDatesOrder()
        {
            if (cmFromDate.SelectedItem == null || cmToDate.SelectedItem == null)
            {
                MessageBox.Show("اختاري تاريخ البداية وتاريخ النهاية");
                return false;
            }

            DateTime fromDate = DateTime.Parse(cmFromDate.SelectedItem.ToString());
            DateTime toDate = DateTime.Parse(cmToDate.SelectedItem.ToString());

            if (fromDate > toDate)
            {
                MessageBox.Show("من تاريخ لازم يكون أقدم من أو يساوي إلى تاريخ");
                return false;
            }

            return true;
        }
        private void PopulateCurrencyComboBox()
        {
            cmCurrency.Items.Clear();

            if (ratesByDate == null || ratesByDate.Count == 0)
                return;

            List<string> dates = new List<string>(ratesByDate.Keys);
            List<string> codes = new List<string>();

            for (int i = 0; i < dates.Count; i++)
            {
                List<RatesControl.RateItem> list = ratesByDate[dates[i]];
                if (list == null)
                    continue;

                for (int j = 0; j < list.Count; j++)
                {
                    string code = list[j].Code;
                    if (string.IsNullOrWhiteSpace(code))
                        continue;

                    code = code.Trim().ToUpper();

                    if (code == "USD")
                        continue;

                    if (!codes.Contains(code))
                        codes.Add(code);
                }
            }

            codes.Sort();

            for (int i = 0; i < codes.Count; i++)
            {
                cmCurrency.Items.Add(codes[i]);
            }

            if (cmCurrency.Items.Count > 0)
                cmCurrency.SelectedIndex = 0;
        }
        private void DrawCurrencyChart()
        {
            if (!CheckDatesOrder())
                return;

            if (cmCurrency.SelectedItem == null)
            {
                MessageBox.Show("اختاري العملة أولاً.");
                return;
            }

            DateTime fromDate = DateTime.Parse(cmFromDate.SelectedItem.ToString());
            DateTime toDate = DateTime.Parse(cmToDate.SelectedItem.ToString());
            string currencyCode = cmCurrency.SelectedItem.ToString().Trim().ToUpper();

            List<string> dates = new List<string>(ratesByDate.Keys);
            dates.Sort();

            chart1.Series[0].Points.Clear();

            int count = 0;
            decimal minRate = 0;
            decimal maxRate = 0;

            for (int i = 0; i < dates.Count; i++)
            {
                string dateKey = dates[i];
                DateTime currentDate;

                if (!DateTime.TryParse(dateKey, out currentDate))
                    continue;

                if (currentDate < fromDate || currentDate > toDate)
                    continue;

                List<RatesControl.RateItem> dayRates = ratesByDate[dateKey];
                if (dayRates == null)
                    continue;

                for (int j = 0; j < dayRates.Count; j++)
                {
                    string code = dayRates[j].Code;
                    if (code != null && code.Trim().ToUpper() == currencyCode)
                    {
                        decimal rate = dayRates[j].Rate;
                        chart1.Series[0].Points.AddXY(currentDate.ToString("dd-MM"), (double)rate);

                        if (count == 0)
                        {
                            minRate = rate;
                            maxRate = rate;
                        }
                        else
                        {
                            if (rate < minRate) minRate = rate;
                            if (rate > maxRate) maxRate = rate;
                        }

                        count++;
                        break;
                    }
                }
            }

            if (count == 0)
            {
                lbSummary.Text = "عدد الأيام: 0 | أدنى: - | أعلى: -";
                MessageBox.Show("لا توجد بيانات لهذه العملة في الفترة المختارة.");
                return;
            }

            lbSummary.Text = "عدد الأيام: " + count +
                              " | أدنى: " + minRate.ToString("0.0000") +
                              " | أعلى: " + maxRate.ToString("0.0000");
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            DrawCurrencyChart();
        }
        public void SetRatesByDate(Dictionary<string, List<RatesControl.RateItem>> loadedRates)
        {
            ratesByDate = loadedRates ?? new Dictionary<string, List<RatesControl.RateItem>>();

            isLoadingDates = true;
            PopulateDateComboBoxes();
            PopulateCurrencyComboBox();
            isLoadingDates = false;

            if (chart1.Series.Count > 0)
                chart1.Series[0].Points.Clear();

            lbSummary.Text = "عدد الأيام: 0 | أدنى: - | أعلى: -";
        }
    }
}

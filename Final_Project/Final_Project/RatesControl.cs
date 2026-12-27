using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class RatesControl : UserControl
    {
        public RatesControl()
        {
            InitializeComponent();
            dgvRates.AutoGenerateColumns = false;
            dgvRates.ReadOnly = true;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;

            ColCode.DataPropertyName = "Code";
            ColCoin.DataPropertyName = "Currency";
            ColRate.DataPropertyName = "Rate";

            if (dgvRates.Columns.Count >= 3)
            {
                dgvRates.Columns[2].DefaultCellStyle.Format = "0.0000";
                dgvRates.Columns[2].DefaultCellStyle.FormatProvider =
                    System.Globalization.CultureInfo.InvariantCulture;
            }

            cmDate.SelectedIndexChanged += cmDate_SelectedIndexChanged;
            LoadStartupFiles();
        }

        public class RateItem
        {
            public string Code { get; set; }
            public string Currency { get; set; }
            public decimal Rate { get; set; }
        }

        private Dictionary<string, List<RateItem>> ratesByDate =
            new Dictionary<string, List<RateItem>>();
        public Dictionary<string, List<RateItem>> GetRatesByDate()
        {
            return ratesByDate;
        }

        private void LoadStartupFiles()
        {
            ratesByDate.Clear();

            string folder = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(folder))
            {
                ShowRatesForDate(null);
                return;
            }

            string[] files = Directory.GetFiles(folder, "*.json");
            for (int i = 0; i < files.Length; i++)
            {
                AddRatesFromFile(files[i]);
            }

            RefreshDatesComboBox();
        }

        private void AddRatesFromFile(string filePath)
        {
            string json = File.ReadAllText(filePath).Trim();
            if (string.IsNullOrWhiteSpace(json))
                return;

            Newtonsoft.Json.Linq.JToken token = Newtonsoft.Json.Linq.JToken.Parse(json);
            if (token.Type != Newtonsoft.Json.Linq.JTokenType.Object)
                return;

            Newtonsoft.Json.Linq.JObject root = (Newtonsoft.Json.Linq.JObject)token;
            string rawDate = (string)root["date"] ?? Path.GetFileNameWithoutExtension(filePath);
            string fileDate = rawDate;

            if (DateTime.TryParse(rawDate, out DateTime parsedDate))
                fileDate = parsedDate.ToString("yyyy-MM-dd");

            Newtonsoft.Json.Linq.JToken ratesToken = root["rates"];
            if (ratesToken == null || ratesToken.Type != Newtonsoft.Json.Linq.JTokenType.Object)
                return;

            List<RateItem> dayRates = new List<RateItem>();
            Newtonsoft.Json.Linq.JObject ratesObj = (Newtonsoft.Json.Linq.JObject)ratesToken;

            foreach (var prop in ratesObj.Properties())
            {
                string code = prop.Name;
                decimal rate = 0;

                decimal.TryParse(
                    prop.Value.ToString(),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out rate);

                dayRates.Add(new RateItem
                {
                    Code = code,
                    Currency = GetCurrencyName(code),
                    Rate = rate
                });
            }

            if (dayRates.Count > 0)
                ratesByDate[fileDate] = dayRates;
        }
        private string selectedDateAfterLoad = null;
        private void RefreshDatesComboBox()
        {
            List<string> dates = new List<string>(ratesByDate.Keys);
            dates.Sort();

            cmDate.DataSource = null;
            cmDate.DataSource = dates;

            if (dates.Count > 0)
            {
                cmDate.SelectedIndex = dates.Count - 1;
                ShowRatesForDate(dates[dates.Count - 1]);
            }
            else
            {
                ShowRatesForDate(null);
            }
        }

        private void cmDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmDate.SelectedItem is string selectedDate)
                ShowRatesForDate(selectedDate);
        }

        private void ShowRatesForDate(string dateKey)
        {
            if (string.IsNullOrWhiteSpace(dateKey) || !ratesByDate.ContainsKey(dateKey))
            {
                dgvRates.DataSource = null;
                LbCountInf.Text = "عدد العملات: ";
                MessageBox.Show("تنبيه , لا يوجد سعر لهذا التاريخ ");
                return;
            }

            List<RateItem> dayList = ratesByDate[dateKey];
            if (dayList.Count == 0)
            {
                dgvRates.DataSource = null;
                LbCountInf.Text = "عدد العملات: 0";
                MessageBox.Show("تنبيه ,ملف هذا التاريخ لا يوجد به عملات");
                return;
            }
            dgvRates.DataSource = null;
            dgvRates.DataSource = dayList;
            LbCountInf.Text = $"تاريخ البيانات: {dateKey} | عدد العملات: {dayList.Count}";
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "JSON files (*.json)|*.json";
                dialog.Multiselect = true;

                string initialDataFolder = Path.Combine(Application.StartupPath, "Data");
                if (Directory.Exists(initialDataFolder))
                    dialog.InitialDirectory = initialDataFolder;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                string dataFolder = Path.Combine(Application.StartupPath, "Data");
                Directory.CreateDirectory(dataFolder);

                for (int i = 0; i < dialog.FileNames.Length; i++)
                {
                    string sourceFile = dialog.FileNames[i];
                    string destFile = Path.Combine(dataFolder, Path.GetFileName(sourceFile));
                    string fullSource = Path.GetFullPath(sourceFile);
                    string fullDest = Path.GetFullPath(destFile);

                    if (!string.Equals(fullSource, fullDest, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(sourceFile, destFile, true);
                    }
                }
            }

            LoadStartupFiles();
        }

        private string GetCurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "دولار أمريكي";
                case "ILS": return "شيكل إسرائيلي";
                case "JOD": return "دينار أردني";
                case "EGP": return "جنيه مصري";
                case "SAR": return "ريال سعودي";
                case "AED": return "درهم إماراتي";
                case "KWD": return "دينار كويتي";
                case "QAR": return "ريال قطري";
                case "BHD": return "دينار بحريني";
                case "OMR": return "ريال عماني";
                case "TRY": return "ليرة تركية";
                default: return code;
            }
        }
        public Dictionary<string, List<RateItem>> GetRatesByDateCopy()
        {
            var copy = new Dictionary<string, List<RateItem>>();

            foreach (var entry in ratesByDate)
            {
                var listCopy = new List<RateItem>();
                foreach (var item in entry.Value)
                {
                    listCopy.Add(new RateItem
                    {
                        Code = item.Code,
                        Currency = item.Currency,
                        Rate = item.Rate
                    });
                }
                copy[entry.Key] = listCopy;
            }

            return copy;
        }




    }
}

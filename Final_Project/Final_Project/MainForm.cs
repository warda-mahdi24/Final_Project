using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace Final_Project
{
    public partial class MainForm : Form
    {
        private const int SidebarExpandedWidth = 200;
        private const int SidebarCollapsedWidth = 60;
        private bool isSidebarExpanded = true;
        private bool isSigningOut = false;
        private Button activeButton;
        private void SetactiveButton(Button btn)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = Color.Transparent;
                activeButton.ForeColor = Color.White;
            }

            activeButton = btn;
            activeButton.BackColor = Color.FromArgb(13, 47, 107);
            activeButton.ForeColor = Color.White;
        }
        public static List<string> Favorites { get; } = new List<string>();
        public MainForm()
        {
            InitializeComponent();
            

        }
        private HomeControl homeControl;
        private RatesControl ratesControl;
        private ConvertControl1 convertControl;
        private FavouritesControl1 favouritesControl;
        private HisAnlaysisControl1 hisAnalysisControl1;
        
        private void ShowInPanel(UserControl control)
        {
            control.Dock = DockStyle.Fill;
            PlCont.Controls.Clear();
            PlCont.Controls.Add(control);
            control.BringToFront();
        }
        private void btnMenu_Click(object sender, EventArgs e)
        {
            isSidebarExpanded = !isSidebarExpanded;

            PlSidebar.Width = isSidebarExpanded ? SidebarExpandedWidth : SidebarCollapsedWidth;

            btnMenu.Text = isSidebarExpanded ? "القائمة" : "☰ ";
            btnMain.Text = isSidebarExpanded ? "الرئيسية" : "⌂ ";
            btnExRates.Text = isSidebarExpanded ? "أسعار العملات" : "≡";
            btnCurConvert.Text = isSidebarExpanded ? "تحويل العملات" : "⇄";
            btnFavourites.Text = isSidebarExpanded ? "المفضلة" : "★";
            btnHisAnalysis.Text = isSidebarExpanded ? "التحليل التاريخي" : "↗";
            btnSignOut.Text = isSidebarExpanded ? "تسجيل الخروج" : "↪";
        }
        private void btnMain_Click(object sender, EventArgs e)
        {
            SetactiveButton(btnMain);
            if (homeControl == null)
               homeControl = new HomeControl();

            ShowInPanel(homeControl);
        }

        private void btnExRates_Click(object sender, EventArgs e)
        {
            SetactiveButton(btnExRates);
            if (ratesControl == null)
                ratesControl = new RatesControl();

            ShowInPanel(ratesControl);
            

        }
        public class CurrencyRate
        {
            public string Code { get; set; }
            public decimal Rate { get; set; }
        }
        private void LoadRates()
        {
            string folder = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(folder)) return;

            var list = new List<CurrencyRate>();

        }
    

        private void btnCurConvert_Click(object sender, EventArgs e)
        {
            SetactiveButton(btnCurConvert);
            if (convertControl == null)
            {
                convertControl = new ConvertControl1();
                convertControl.FavoritePairAdded += (fCode, tCode) =>
                {
                    EnsureFavouritesControl();
                    favouritesControl.AddFavoritePair(fCode, tCode);
                };
            }
            if (ratesControl == null)
                ratesControl = new RatesControl();

            convertControl.SetRatesByDate(ratesControl.GetRatesByDateCopy());
            ShowInPanel(convertControl);
        }

        private void btnFavourites_Click(object sender, EventArgs e)
        {
            SetactiveButton(btnFavourites);
            EnsureFavouritesControl();
            ShowInPanel(favouritesControl);
            

        }

        private void btnHisAnalysis_Click(object sender, EventArgs e)
        {
            SetactiveButton(btnHisAnalysis);

            if (hisAnalysisControl1 == null)
                hisAnalysisControl1 = new HisAnlaysisControl1();

            if (ratesControl == null)
                ratesControl = new RatesControl();

            var ratesCopy = ratesControl.GetRatesByDateCopy();

            hisAnalysisControl1.SetRatesByDate(ratesCopy);
            ShowInPanel(hisAnalysisControl1);
        }


        

        private void MainForm_Load(object sender, EventArgs e)
        {
            PlCont.Controls.Clear();

        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            isSigningOut = true;

            MainForm.Favorites.Clear();
            if (favouritesControl != null)
                favouritesControl.ClearFavorites();

            this.Hide();
            using (LogForm loginForm = new LogForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
                {
                    isSigningOut = false;
                    this.Show();
                }
                else
                {
                    this.Close();
                }
            }
        }
        private void EnsureFavouritesControl()
        {
            if (favouritesControl == null)
            {
                favouritesControl = new FavouritesControl1();
                favouritesControl.UsePairRequested += (fromCode, toCode) =>

                {
                    SetactiveButton(btnCurConvert);

                    if (convertControl == null)
                    {
                        convertControl = new ConvertControl1();
                        convertControl.FavoritePairAdded += (fCode, tCode) =>
                        {
                            EnsureFavouritesControl();
                            favouritesControl.AddFavoritePair(fCode, tCode);
                        };
                    }

                    if (ratesControl == null)
                        ratesControl = new RatesControl();

                    convertControl.SetRatesByDate(ratesControl.GetRatesByDateCopy());
                    convertControl.ApplyFavoritePair(fromCode, toCode);
                    ShowInPanel(convertControl);
                   
                       
};
                
            }
        }
    }
}

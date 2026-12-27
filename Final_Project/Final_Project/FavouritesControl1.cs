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
    public partial class FavouritesControl1 : UserControl
    {
        public FavouritesControl1()
        {
            InitializeComponent();
        }
        public event Action<string, string> UsePairRequested;
        private List<string> favoritePairs = new List<string>();

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null || dgvFavorites.CurrentRow.Index < 0)
                return;

            DataGridViewRow row = dgvFavorites.CurrentRow;
            object fromObj = row.Cells["colFrom"].Value;
            object toObj = row.Cells["colTo"].Value;

            if (fromObj == null || toObj == null)
                return;

            string fromCode = fromObj.ToString().Trim();
            string toCode = toObj.ToString().Trim();
            


            UsePairRequested?.Invoke(fromCode, toCode);
        }

        private void btnDelSelected_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null || dgvFavorites.CurrentRow.Index < 0)
                return;

            int rowIndex = dgvFavorites.CurrentRow.Index;
            if (dgvFavorites.Rows[rowIndex].IsNewRow)
                return;

            object fromObj = dgvFavorites.Rows[rowIndex].Cells["colFrom"].Value;
            object toObj = dgvFavorites.Rows[rowIndex].Cells["colTo"].Value;

            if (fromObj != null && toObj != null)
            {
                string pair = fromObj.ToString().Trim() + " -> " + toObj.ToString().Trim();

                for (int i = favoritePairs.Count - 1; i >= 0; i--)
                {
                    if (string.Equals(favoritePairs[i], pair, StringComparison.OrdinalIgnoreCase))
                    {
                        MainForm.Favorites.RemoveAt(i);
                        break;
                    }
                }
            }

            dgvFavorites.Rows.RemoveAt(rowIndex);
            dgvFavorites.ClearSelection();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvFavorites.Rows[e.RowIndex];
            if (row.IsNewRow)
                return;

            object fromObj = row.Cells["colFrom"].Value;
            object toObj = row.Cells["colTo"].Value;

            if (fromObj == null || toObj == null)
                return;

            string fromCode = fromObj.ToString().Trim();
            string toCode = toObj.ToString().Trim();

            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
                return;

            UsePairRequested?.Invoke(fromCode, toCode);
        }
        public void AddFavoritePair(string fromCode, string toCode)
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
                return;

            string cleanFrom = fromCode.Trim().ToUpper();
            string cleanTo = toCode.Trim().ToUpper();
            string pair = cleanFrom + " -> " + cleanTo;

            for (int i = 0; i < MainForm.Favorites.Count; i++)
            {
                if (string.Equals(MainForm.Favorites[i], pair, StringComparison.OrdinalIgnoreCase))
                    return;
            }

            MainForm.Favorites.Add(pair);
            dgvFavorites.Rows.Add(cleanFrom, cleanTo);
        }

        public void ClearFavorites()
        {
            MainForm.Favorites.Clear();
            dgvFavorites.Rows.Clear();
            dgvFavorites.ClearSelection();
        }
    }
    
    
    
}

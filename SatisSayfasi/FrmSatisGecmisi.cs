using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SatisSayfasi
{
    public partial class FrmSatisGecmisi : Form
    {
        public FrmSatisGecmisi()
        {
            InitializeComponent();
            this.Load += FrmSatisGecmisi_Load;

            btnFiltrele.Click += btnFiltrele_Click;

        }

        private void FrmSatisGecmisi_Load(
            object sender, EventArgs e)
        {
            try
            {
                dgvSatislar.DataSource =
                    DatabaseHelper.GetSalesHistory();

                dgvSatislar.Columns["OrderID"].HeaderText =
                    "Sipariş No";

                dgvSatislar.Columns["CustomerName"].HeaderText =
                    "Müşteri";

                dgvSatislar.Columns["ProductName"].HeaderText =
                    "Ürün";

                dgvSatislar.Columns["Quantity"].HeaderText =
                    "Miktar";

                dgvSatislar.Columns["UnitPrice"].HeaderText =
                    "Birim Fiyat";

                dgvSatislar.Columns["TotalAmount"].HeaderText =
                    "Toplam Tutar";

                dgvSatislar.Columns["OrderDate"].HeaderText =
                    "Satış Tarihi";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Satış geçmişi yüklenemedi: " + ex.Message);
            }
        }



        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
                {
                    MessageBox.Show(
                        "Başlangıç tarihi bitiş tarihinden büyük olamaz.");
                    return;
                }

                dgvSatislar.DataSource =
                    DatabaseHelper.GetSalesHistory(
                        dtpBaslangic.Value.Date,
                        dtpBitis.Value.Date);

                MessageBox.Show(
                    dgvSatislar.Rows.Count + " kayıt bulundu.",
                    "Filtreleme Sonucu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Filtreleme hatası: " + ex.Message);
            }
        }



    }
}

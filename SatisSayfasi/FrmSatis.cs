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
    public partial class FrmSatis : Form
    {
        public FrmSatis()
        {
            InitializeComponent();

            this.Load += FrmSatis_Load;

            cmbUrun.SelectedIndexChanged += cmbUrun_SelectedIndexChanged;

            txtMiktar.TextChanged += txtMiktar_TextChanged;

            btnSatisYap.Click += btnSatisYap_Click;

            btnSatisGecmisi.Click += btnSatisGecmisi_Click;

        }

        private void FrmSatis_Load(object sender, EventArgs e)
        {
            try
            {
                string query = @"
            SELECT CustomerID, CustomerName
            FROM dbo.Customers
            ORDER BY CustomerName;
        ";

                DataTable customers =
                    DatabaseHelper.GetDataTable(query);

                cmbMusteri.DataSource = customers;

                cmbMusteri.DisplayMember = "CustomerName";

                cmbMusteri.ValueMember = "CustomerID";

                cmbMusteri.SelectedIndex = -1;


                // Ürünleri SQL Server üzerinden çekiyoruz.
                string productQuery = @"
    SELECT ProductID, ProductName, UnitPrice, Stock
    FROM dbo.Products
    ORDER BY ProductName;
";

                // Sorgudan dönen kayıtları DataTable içerisine alıyoruz.
                DataTable products =
                    DatabaseHelper.GetDataTable(productQuery);

                // Ürünleri ComboBox içerisine bağlıyoruz.
                cmbUrun.DataSource = products;

                // Kullanıcıya gösterilecek alan.
                cmbUrun.DisplayMember = "ProductName";

                // Arka planda kullanacağımız ID alanı.
                cmbUrun.ValueMember = "ProductID";

                // Başlangıçta herhangi bir ürün seçili olmasın.
                cmbUrun.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Müşteriler yüklenirken hata oluştu: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }




        }



        private void cmbUrun_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbUrun.SelectedItem == null)
                return;

            DataRowView selectedProduct =
                cmbUrun.SelectedItem as DataRowView;

            if (selectedProduct == null)
                return;

            decimal unitPrice =
                Convert.ToDecimal(selectedProduct["UnitPrice"]);

            int stock =
                Convert.ToInt32(selectedProduct["Stock"]);

            lblFiyatDeger.Text =
                unitPrice.ToString("N2") + " TL";

            lblStokDeger.Text =
                stock.ToString();
        }


        private void txtMiktar_TextChanged(object sender, EventArgs e)
        {
            HesaplaToplamTutar();
        }

        private void HesaplaToplamTutar()
        {
            // Başlangıçta toplam tutarı sıfırlıyoruz.
            lblToplamDeger.Text = "0,00 TL";

            // Ürün seçilmiş mi?
            if (cmbUrun.SelectedItem == null)
                return;

            // Satış miktarı girilmiş mi ve geçerli mi?
            int quantity;

            if (!int.TryParse(txtMiktar.Text, out quantity))
                return;

            // Sıfır veya negatif miktar kabul etmiyoruz.
            if (quantity <= 0)
                return;

            // Seçilen ürünün bilgilerini alıyoruz.
            DataRowView selectedProduct =
                cmbUrun.SelectedItem as DataRowView;

            if (selectedProduct == null)
                return;

            decimal unitPrice =
                Convert.ToDecimal(selectedProduct["UnitPrice"]);

            int stock =
                Convert.ToInt32(selectedProduct["Stock"]);

            // Stok kontrolü.
            if (quantity > stock)
            {
                lblToplamDeger.Text = "Yetersiz stok!";
                return;
            }

            // Toplam tutarı hesaplıyoruz.
            decimal totalAmount = unitPrice * quantity;

            lblToplamDeger.Text =
                totalAmount.ToString("N2") + " TL";
        }



        private void btnSatisYap_Click(object sender, EventArgs e)
        {

            btnSatisYap.Enabled = false;

            try
            {
                // 1. Müşteri kontrolü
                if (cmbMusteri.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen müşteri seçiniz.");
                    return;
                }

                // 2. Ürün kontrolü
                if (cmbUrun.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen ürün seçiniz.");
                    return;
                }

                // 3. Miktar kontrolü
                int quantity;

                if (!int.TryParse(txtMiktar.Text, out quantity) || quantity <= 0)
                {
                    MessageBox.Show("Lütfen geçerli bir satış miktarı giriniz.");
                    return;
                }

                DataRowView selectedProduct = cmbUrun.SelectedItem as DataRowView;

                int currentStock =
                    Convert.ToInt32(selectedProduct["Stock"]);

                if (quantity > currentStock)
                {
                    MessageBox.Show("Yetersiz stok!");
                    return;
                }


                // 4. Seçilen müşterinin ID değerini alıyoruz.
                int customerID =
                    Convert.ToInt32(cmbMusteri.SelectedValue);

                // 5. Seçilen ürünün ID değerini alıyoruz.
                int productID =
                    Convert.ToInt32(cmbUrun.SelectedValue);

                // 6. Sipariş oluşturuyoruz.
                int orderID = DatabaseHelper.CreateOrder(
                    customerID,
                    productID,
                    quantity
                );

                // 7. İşlem sonucunu kontrol ediyoruz.
                if (orderID > 0)
                {
                    MessageBox.Show(
                        "Satış başarıyla gerçekleştirildi.\n" +
                        "Sipariş No: " + orderID,
                        "Satış Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    txtMiktar.Clear();
                    cmbMusteri.SelectedIndex = -1;
                    cmbUrun.SelectedIndex = -1;

                    lblFiyatDeger.Text = "-";
                    lblStokDeger.Text = "-";
                    lblToplamDeger.Text = "0,00 TL";

                    // Ürün listesini veritabanından yeniden yükle.
                    string productQuery = @"
    SELECT ProductID, ProductName, UnitPrice, Stock
    FROM dbo.Products
    ORDER BY ProductName;
";

                    DataTable products = DatabaseHelper.GetDataTable(productQuery);

                    cmbUrun.DataSource = null;
                    cmbUrun.DataSource = products;
                    cmbUrun.DisplayMember = "ProductName";
                    cmbUrun.ValueMember = "ProductID";
                    cmbUrun.SelectedIndex = -1;

                    // Ekrandaki bilgileri temizle.
                    lblFiyatDeger.Text = "-";
                    lblStokDeger.Text = "-";
                    lblToplamDeger.Text = "0,00 TL";
                    txtMiktar.Clear();
                }
                else
                {
                    MessageBox.Show(
                        "Sipariş oluşturulamadı.",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Satış sırasında hata oluştu: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            finally
            {
                btnSatisYap.Enabled = true;
            }


        }


        private void btnSatisGecmisi_Click(object sender, EventArgs e)
        {
            FrmSatisGecmisi form =
                new FrmSatisGecmisi();

            form.ShowDialog();
        }


    }
}

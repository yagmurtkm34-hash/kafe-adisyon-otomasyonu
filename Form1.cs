using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace KafeAdisyonSistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (numAdet.Minimum < 1)
                numAdet.Minimum = 1;
            if (numAdet.Value < 1)
                numAdet.Value = 1;

            MasalariYukle();
            UrunleriYukle();
            SeciliMasaAdisyonunuYukle();
            RaporlariGuncelle();
        }

        private void MasalariYukle()
        {
            using (SqlConnection conn = Baglanti.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT MasaID, MasaAdi, Durum FROM Masalar ORDER BY MasaID", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMasalar.DataSource = dt;
            }
        }

        private void UrunleriYukle()
        {
            using (SqlConnection conn = Baglanti.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UrunID, UrunAdi, Fiyat FROM Urunler ORDER BY UrunAdi", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbUrunler.DataSource = dt;
                cmbUrunler.DisplayMember = "UrunAdi";
                cmbUrunler.ValueMember = "UrunID";
            }
        }

        private int? GetSeciliMasaId()
        {
            if (dgvMasalar.CurrentRow == null || dgvMasalar.CurrentRow.Cells["MasaID"].Value == null)
                return null;

            if (int.TryParse(dgvMasalar.CurrentRow.Cells["MasaID"].Value.ToString(), out int masaId))
                return masaId;

            return null;
        }

        private void SeciliMasaAdisyonunuYukle()
        {
            int? masaId = GetSeciliMasaId();
            if (masaId == null)
            {
                dgvAdisyon.DataSource = null;
                lblToplamTutar.Text = "Toplam Tutar: 0,00 TL";
                return;
            }

            string sql = @"
                SELECT 
                    u.UrunAdi,
                    a.Adet,
                    u.Fiyat AS BirimFiyat,
                    a.ToplamTutar
                FROM Adisyonlar a
                INNER JOIN Urunler u ON a.UrunID = u.UrunID
                WHERE a.MasaID = @MasaID AND a.OdendiMi = 0
                ORDER BY a.AdisyonID";

            using (SqlConnection conn = Baglanti.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MasaID", masaId.Value);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAdisyon.DataSource = dt;

                    decimal toplam = 0m;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["ToplamTutar"] != DBNull.Value)
                            toplam += Convert.ToDecimal(row["ToplamTutar"]);
                    }

                    lblToplamTutar.Text = $"Toplam Tutar: {toplam.ToString("N2", new CultureInfo("tr-TR"))} TL";
                }
            }
        }

        private void RaporlariGuncelle()
        {
            var trCulture = new CultureInfo("tr-TR");

            using (SqlConnection conn = Baglanti.GetConnection())
            {
                conn.Open();

                string ciroSql = @"
                    SELECT ISNULL(SUM(ToplamTutar), 0)
                    FROM Adisyonlar
                    WHERE OdendiMi = 1
                      AND CAST(SiparisTarihi AS DATE) = CAST(GETDATE() AS DATE)";

                using (SqlCommand cmdCiro = new SqlCommand(ciroSql, conn))
                {
                    decimal ciro = Convert.ToDecimal(cmdCiro.ExecuteScalar());
                    lblGunSonuCiro.Text = $"Gün Sonu Cirosu: {ciro.ToString("N2", trCulture)} TL";
                }

                string enCokSatanSql = @"
                    SELECT TOP 1
                        u.UrunAdi,
                        SUM(a.Adet) AS ToplamAdet
                    FROM Adisyonlar a
                    INNER JOIN Urunler u ON a.UrunID = u.UrunID
                    GROUP BY u.UrunAdi
                    ORDER BY SUM(a.Adet) DESC";

                using (SqlCommand cmdUrun = new SqlCommand(enCokSatanSql, conn))
                using (SqlDataReader dr = cmdUrun.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        string urunAdi = dr["UrunAdi"].ToString();
                        int toplamAdet = Convert.ToInt32(dr["ToplamAdet"]);
                        lblEnCokSatan.Text = $"En Çok Satan Ürün: {urunAdi} ({toplamAdet} adet)";
                    }
                    else
                    {
                        lblEnCokSatan.Text = "En Çok Satan Ürün: -";
                    }
                }
            }
        }

        private void dgvMasalar_SelectionChanged(object sender, EventArgs e)
        {
            SeciliMasaAdisyonunuYukle();
        }

        private void btnSiparisEkle_Click(object sender, EventArgs e)
        {
            int? masaId = GetSeciliMasaId();
            if (masaId == null)
            {
                MessageBox.Show("Lütfen önce bir masa seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbUrunler.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir ürün seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int urunId = Convert.ToInt32(cmbUrunler.SelectedValue);
            int adet = (int)numAdet.Value;

            try
            {
                using (SqlConnection conn = Baglanti.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_SiparisEkle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MasaID", masaId.Value);
                    cmd.Parameters.AddWithValue("@UrunID", urunId);
                    cmd.Parameters.AddWithValue("@Adet", adet);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MasalariYukle();
                SeciliMasaAdisyonunuYukle();
                RaporlariGuncelle();
                numAdet.Value = 1;

                MessageBox.Show("Sipariş başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş eklenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
            int? masaId = GetSeciliMasaId();
            if (masaId == null)
            {
                MessageBox.Show("Lütfen hesabı kapatılacak masayı seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili masanın açık adisyonunu kapatmak istiyor musunuz?",
                "Hesap Kapatma Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = Baglanti.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_HesapKapat", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MasaID", masaId.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MasalariYukle();
                SeciliMasaAdisyonunuYukle();
                RaporlariGuncelle();

                MessageBox.Show("Hesap kapatıldı ve masa güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesap kapatılırken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            MasalariYukle();
            UrunleriYukle();
            SeciliMasaAdisyonunuYukle();
            RaporlariGuncelle();
        }
    }
}

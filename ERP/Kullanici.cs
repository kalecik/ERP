using DevExpress.XtraGrid.Views.Base.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout.Converter;
using kontrolsinif;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ERP
{
    public partial class Kullanici : SistemKontrol
    {
        public Kullanici()
        {
            InitializeComponent();
        }

        private void Kullanici_Load(object sender, EventArgs e)
        {
            gridControl1.DataSource = kullanicigetirA();
            gridControl2.DataSource = Fabrikagetir();
        }

        private void gridView2_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {

            textBox2.Text = gridView2.GetRowCellValue(e.RowHandle, COLFABRIKAAD).ToString();
            Fabrikaguncelle(Convert.ToInt32(gridView2.GetRowCellValue(e.RowHandle, colfabrikaid).ToString()), gridView2.GetRowCellValue(e.RowHandle, COLFABRIKAAD).ToString());
            gridControl2.DataSource = Fabrikagetir();

        }

        private void gridView1_ValidateRow_1(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            gridControl2.DataSource = Fabrikagetir();
       
        int a;

            if (Convert.ToString(gridView1.GetRowCellValue(e.RowHandle, Coltamyetki)) == "True")
            {
                a = 1;
            }
            else
            {
                a = 0;
            }

            kullaniyetkitanim(Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, colid).ToString()), gridView1.GetRowCellValue(e.RowHandle, colsifre).ToString(), Convert.ToInt32(a.ToString()));
        }

        private void tabNavigationPage3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabNavigationPage2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bunifuGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Fabrikaekle(textBox2.Text);
            gridControl2.DataSource = Fabrikagetir();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            DialogResult sonuc;
            sonuc = MessageBox.Show("İşaretli kaydı silmek istediğinizden eminmisiniz", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (sonuc == DialogResult.Yes)
            {
                kullaniciKayitSil(Convert.ToInt32(gridView2.GetRowCellValue(gridView2.FocusedRowHandle, colid).ToString()),"FABRIKA");
                gridControl2.DataSource = Fabrikagetir();
            }
        }

        private void tabNavigationPage1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

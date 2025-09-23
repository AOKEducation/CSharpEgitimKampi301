using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi301.EFProject
{
    public partial class FrmRehber : Form
    {
        public FrmRehber()
        {
            InitializeComponent();
        }
        EgitimKampiEfTravelDbEntities db = new EgitimKampiEfTravelDbEntities();

        private void btListele_Click(object sender, EventArgs e)
        {
            var values = db.Guide.ToList();
            dataGridView1.DataSource = values;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Guide guide = new Guide();
            guide.GuideName=txtName.Text;
            guide.GuideSurname = txtSurName.Text;
            db.Guide.Add(guide);
            db.SaveChanges();
            MessageBox.Show("Rehbere başarıyla eklendi.");
            btListele_Click(sender, e);

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
              int id=int.Parse (txtId.Text);
            var removeValue = db.Guide.Find(id);
            if (removeValue!=null)
            {
                db.Guide.Remove(removeValue);
                db.SaveChanges();
                MessageBox.Show("Rehbere başarıyla Silindi.");
            }
            else
            {
                MessageBox.Show($"{id} nolu kayıt zaten silinmiş!!!");
            }

                btListele_Click(sender, e);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id = int.Parse (txtId.Text);
            var updatedValue = db.Guide.Find(id);
            updatedValue.GuideName = txtName.Text;
            updatedValue.GuideSurname   =txtSurName.Text;
            db.SaveChanges();
            MessageBox.Show("Rehbere başarıyla Güncellendi.","Uyari",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            btListele_Click(sender, e);
        }

        private void btnIdyeGoreGetir_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            var values= db.Guide.Where(x=>x.GuideId==id).ToList();
            dataGridView1.DataSource = values;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

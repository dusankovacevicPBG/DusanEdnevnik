using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace DusanEdnevnik
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string CS = "Data Source=DESKTOP-A02KV2H\\SQLEXPRESS;Initial Catalog=ednevnik;Integrated Security=True";
            DataTable podaci = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM osoba", CS);
            adapter.Fill(podaci);

            txtID.Text = podaci.Rows[0]["id"].ToString();
            txtIme.Text = podaci.Rows[0]["ime"].ToString();
            txtPrezime.Text = podaci.Rows[0]["prezime"].ToString();
            txtJMBG.Text = podaci.Rows[0]["jmbg"].ToString();
            txtEmail.Text = podaci.Rows[0]["email"].ToString();
            txtLozinka.Text = podaci.Rows[0]["pass"].ToString();
            txtUloga.Text = podaci.Rows[0]["uloga"].ToString();
        }
    }
}

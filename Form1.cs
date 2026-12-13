using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyPhoneBook
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private DataSet ds;
        private SqlCommand cmd;
        private SqlDataAdapter adp;
        private SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=MyPhoneBook;Integrated Security=True");

        private CurrencyManager cr;
        public void Display()
        {
            ds = new DataSet();
            ds.Clear();
            cmd = new SqlCommand();
            adp = new SqlDataAdapter("select * from tblcontact",con);
            adp.Fill(ds,"tblcontact");
           

        }

        public void Search (string s)
        {
            ds = new DataSet();
            cmd = new SqlCommand();
            adp = new SqlDataAdapter(s, con);
            adp.Fill(ds, "tblcontact");
        }

        
        public void Bindings()
        {

            cr = (CurrencyManager)BindingContext[ds, "tblcontact"];

            //$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$

            dgv.DataBindings.Clear();
            dgv.DataBindings.Add("datasource", ds, "tblcontact"); 

            //00000000000000000000

            txtCode.DataBindings.Clear();
            txtCode.DataBindings.Add("text", ds, "tblcontact.Code");

            txtName.DataBindings.Clear();
            txtName.DataBindings.Add("text", ds, "tblcontact.Name");

            txtFamily.DataBindings.Clear();
            txtFamily.DataBindings.Add("text", ds, "tblcontact.Family");

            txtHomeTel.DataBindings.Clear();
            txtHomeTel.DataBindings.Add("text", ds, "tblcontact.HomeTel");

            txtMobile.DataBindings.Clear();
            txtMobile.DataBindings.Add("text", ds, "tblcontact.Mobile");

            txtAddress.DataBindings.Clear();
            txtAddress.DataBindings.Add("text", ds, "tblcontact.Address");

            //@@@@@@@@@@@@@@@@@@@@@@@
            dgv.Columns[4].Width = 550;
            dgv.Columns[5].HeaderText = "کد ردیف";
        }

        public void Reset()
        {
            Display();
            Bindings();
        }
   

        private void Form1_Load(object sender, EventArgs e)
        {

          Reset();

        }

        private void BtnFirst_Click(object sender, EventArgs e)
        {
            cr.Position = 0;
        }

    private void BtnNext_Click(object sender, EventArgs e)
    {
            cr.Position++;
    }

        private void BtnBefore_Click(object sender, EventArgs e)
        {
            cr.Position--;
        }

        private void BtnLast_Click(object sender, EventArgs e)
        {
            cr.Position = cr.Count;
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cr.Position = e.RowIndex;
        }

        private void BtnInsert_Click(object sender, EventArgs e)
        {
            
                con.Open();
                cmd = new SqlCommand("Insert into tblcontact values(  '" + txtName.Text + "' ,'" + txtFamily.Text + "','" + txtHomeTel.Text + "','" + txtMobile.Text + "','" + txtAddress.Text + "') ", con);
                cmd.ExecuteNonQuery();
                con.Close();
                Reset();

                MessageBox.Show("ثبت انجام شد");
                txtCode.Visible = true;

        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            con.Open();
            cmd = new SqlCommand("Update tblcontact set Name='"+txtName.Text+ "',Family='" + txtFamily.Text + "',Hometel='" + txtHomeTel.Text+ "',Mobile='" + txtMobile.Text + "', Address ='"+txtAddress.Text+ "' Where Code='"+txtCode.Text+"' ", con);
            cmd.ExecuteNonQuery();
            con.Close();
            Reset();
            MessageBox.Show(" ویرایش انجام شد");


        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            con.Open();
            cmd = new SqlCommand("Delete from tblcontact where Code='" + txtCode.Text + "' ", con);
            cmd.ExecuteNonQuery();
            con.Close();
            Reset();
            MessageBox.Show("  حذف انجام شد");

        }

        private void BtnExite_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        

        private void txtSearchName_TextChanged_1(object sender, EventArgs e)
        {
            Search("Select * From tblcontact where Name Like '" + txtSearchName.Text + "'+'%'  ");
            Bindings();
             txtsearchHomeTel.Text = txtSearchMobile.Text = txtSearchAddress.Text = "";

        }

        private void txtSearchFamily_TextChanged(object sender, EventArgs e)
        {
            Search("Select * From tblcontact where Family Like +'" + txtSearchFamily.Text + "'+'%'  ");
            Bindings();
            txtSearchName.Text = txtSearchMobile.Text = txtSearchAddress.Text = "";

        }

        private void txtsearchHomeTel_TextChanged(object sender, EventArgs e)
        {
            Search("Select * From tblcontact where HomeTel Like '" + txtsearchHomeTel.Text + "'+'%'  ");
            Bindings();
            txtSearchFamily.Text= txtSearchName.Text  = txtSearchAddress.Text = "";

        }

        private void txtSearchMobile_TextChanged(object sender, EventArgs e)
        { 
            Search("Select * From tblcontact where Mobile Like '" + txtSearchMobile.Text + "'+'%'  ");
            Bindings();
            txtsearchHomeTel.Text =txtSearchFamily.Text = txtSearchName.Text = "";

        }

        private void txtSearchAddress_TextChanged(object sender, EventArgs e)
        {
            Search("Select * From tblcontact where Address Like '%'+'" + txtSearchAddress.Text + "'+'%'  ");
            Bindings();
            txtSearchFamily.Text = txtsearchHomeTel.Text = txtSearchMobile.Text = txtSearchName.Text = "";

        }

        private void BtnClear_Click_1(object sender, EventArgs e)
        {
            txtSearchFamily.Text = txtsearchHomeTel.Text = txtSearchMobile.Text = txtSearchName.Text = txtSearchAddress.Text ="";
            txtName.Text = txtFamily.Text = txtHomeTel.Text = txtMobile.Text = txtAddress.Text = "";

            txtName.Focus();
            txtCode.Visible = false;
        }
    }
}

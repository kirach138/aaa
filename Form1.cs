using grocerystore.Classesdb;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace grocerystore
{
    public partial class Form1 : Form
    {
        Model1 dbcontext = new Model1();
        BindingList<Thing> allThings;
        BindingList<Thing> allThings1;
        BindingList<Cabinet_type> allCab;
        List<Thing_type> allTHTypes;
        List<Thing_type> allTHTypes1;
        List<Cabinet_type> allCabT;
        //List<Cabinet_type> allCabT1;



        private string connectionString;
        //"Data Source=LAPTOP-T5OQM7VD;Initial Catalog=Chechenkina342;Integrated Security=True";
        private DataTable resultTable = new DataTable();
        private DataTable resultTable2 = new DataTable();
        
        private DataTable resultTable4 = new DataTable();
        private DataTable resultTable5 = new DataTable();
        private SqlDataAdapter Adapter1;
        private SqlDataAdapter Adapter2;
        private SqlDataAdapter Adapter3;
        private SqlDataAdapter Adapter4;
        private SqlDataAdapter Adapter6;

        private SqlCommandBuilder Builder1 = new SqlCommandBuilder();
        private SqlCommandBuilder Builder2 = new SqlCommandBuilder();
        private SqlCommandBuilder Builder4 = new SqlCommandBuilder();

        private DataSet dataSet = new DataSet();
        private int thid = 10;

        public Form1()
        {
            InitializeComponent();
            connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["TestConnection"].ConnectionString;
            Adapter1 = new SqlDataAdapter("Select * from Thing", connectionString);
            Adapter2 = new SqlDataAdapter("Select * from Office", connectionString);
            Adapter3 = new SqlDataAdapter("Select * from Cabinet_type", connectionString);
            Adapter4 = new SqlDataAdapter("Select * from Division", connectionString);
            //Adapter6 = new SqlDataAdapter("Select * from Thing_type", connectionString);
            Builder1 = new SqlCommandBuilder(Adapter1);
            Builder2 = new SqlCommandBuilder(Adapter2);
            Builder4 = new SqlCommandBuilder(Adapter4);
            Adapter1.Fill(dataSet, "Thing");
            Adapter2.Fill(dataSet, "Office");
            Adapter3.Fill(dataSet, "Cabinet_type");
            Adapter4.Fill(dataSet, "Division");
            //Adapter6.Fill(dataSet, "Thing_type");
            Adapter1.Fill(resultTable2);
            Adapter4.Fill(resultTable5);
            loadData();
        }


        private void loadData()
        {
            allTHTypes = dbcontext.Thing_type.ToList();
            allCabT = dbcontext.Cabinet_type.ToList();
            allTHTypes1 = dbcontext.Thing_type.ToList();
            //allCabT1 = dbcontext.Cabinet_type.ToList();
            loadThings();
            TT.DataSource = allTHTypes;
            TT.DisplayMember = "Name";
            TT.ValueMember = "ID_of_thing_type";
            cblinq.DataSource = allTHTypes;
            cblinq.DisplayMember = "Name";
            cblinq.ValueMember = "ID_of_thing_type";
            //tlinq.DataSource = allTHTypes1;
            //tlinq.DisplayMember = "Name";
            //tlinq.ValueMember = "ID_of_thing_type";
            c1.DataSource = allCabT;
            c1.DisplayMember = "Name";
            c1.ValueMember = "ID_of_cabinet_type";
            //cb2.DataSource = allCabT1;
            //cb2.DisplayMember = "Name";
            //cb2.ValueMember = "ID_of_cabinet_type";

        }

        private void loadThings()
        {
            dbcontext.Thing.Load();
            allThings = dbcontext.Thing.Local.ToBindingList();
            res6.DataSource = allThings;
            FillCombobox2();
        }



        private void FillCombobox2()
        {
            ((DataGridViewComboBoxColumn)res6.Columns["TT"]).DataSource =
                dataSet.Tables["Thing_type"];
            ((DataGridViewComboBoxColumn)res6.Columns["TT"]).DisplayMember =
                "Name";
            ((DataGridViewComboBoxColumn)res6.Columns["TT"]).ValueMember =
                "ID_of_thing_type";
            

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }





        private void bsave_Click(object sender, EventArgs e)
        {
            Adapter2.Update(dataSet, "Office");
            
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }



        private void button2_Click(object sender, EventArgs e)
        {
            bool res = Validate();
            if (res)
            {
                dbcontext.SaveChanges();
                res6.Refresh();
            }
        }
        
        private void buttonadd_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.ntt.DataSource = allTHTypes;
            f.ntt.DisplayMember = "Name";
            f.ntt.ValueMember = "ID_of_thing_type";

            DialogResult result = f.ShowDialog(this);

            //if (result == DialogResult.Cancel)
            //    return;

            Thing p = new Thing();
            p.ID_of_thing = 1+res6.Rows.Count;
            p.ID_of_thing_type = (int)f.ntt.SelectedValue;
            p.Name = f.ntn.Text;
            p.Cost = f.ntc.Value;
            p.ID_of_thing_type = 0;
            //p.Thing_type = f.textBox2.Text;
            dbcontext.Thing.Add(p);
            dbcontext.SaveChanges();
            //thid++;
            MessageBox.Show("Новый объект добавлен");
        }

        private void tbdel_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in res6.SelectedRows)
            {
                res6.Rows.Remove(row);
            }
        }
        public class SPResult
        {
            public int Number { get; set; }

            public int Capacity { get; set; }

            //[StringLength(10)]
            public string Name { get; set; }
            
        }

        //private void buttonGetReport1_Click(object sender, EventArgs e)
        //{
        //    var request = dbcontext.Phones
        //        .Join(dbcontext.Manufacturers, ph => ph.ManufacturerId, m => m.Id, (ph, m) => ph)
        //        .Where(i => i.ManufacturerId == (int)comboBoxManufReport1.SelectedValue)
        //        .Select(i => new { PhoneName = i.Name, Cost = i.Cost })
        //        .ToList();
        //    dataGridViewReport1.DataSource = request;
        //}

        private void buttonReport2_Click(object sender, EventArgs e)
        {


            SqlParameter param1 = new SqlParameter("@to", (int)c1.SelectedValue);
            SqlParameter param2 = new SqlParameter("@cap", numericUpDown1.Value);
            var result = dbcontext.Database.SqlQuery<SPResult>("EXEC oinp @to,@cap", param1, param2).ToList();
            var data = result.Select(i => new
            {
                Number_of_office = i.Number,
                Capacity_of_office = i.Capacity,

                Type_of_office = i.Name
            }).ToList();
            dgvResults.DataSource = data;
        }

        private void blinq_Click(object sender, EventArgs e)
        {
            var request = dbcontext.Thing
                .Join(dbcontext.Thing_type, t => t.ID_of_thing_type, th => th.ID_of_thing_type, (t, th) => t)
                .Where(i => i.ID_of_thing_type == (int)cblinq.SelectedValue)
                .Select(i => new { Thingname = i.Name, Price = i.Cost, Startdate = i.Start_date, Enddate = i.End_date })
                .ToList();
            tlinq.DataSource = request;
        }
    }
}
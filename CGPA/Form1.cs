using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGPA
{
    public partial class CGPA_Calculator : Form
    {
        private int SelectedRowindex = -1;
        private List<Control> inputControls; // ✅ For arrow key navigation
        private double totalAddedCredit = 0.0; // ✅ Keep running total credit

        public CGPA_Calculator()
        {
            InitializeComponent();
        }

        private void CGPA_Calculator_Load(object sender, EventArgs e)
        {
            this.label6.Text = " ";
            inputControls = new List<Control> { txtID, txtName, comboGrade, txtCredit };

            if (inputControls.Count > 0)
                inputControls[0].Focus();

            RefreshData(); // Load initial data & total
        }

        // ✅ Override for custom Up/Down navigation
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Down)
            {
                MoveFocus(1); // Move forward
                return true;
            }
            else if (keyData == Keys.Up)
            {
                MoveFocus(-1); // Move backward
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void MoveFocus(int direction)
        {
            if (inputControls == null || inputControls.Count == 0) return;

            int currentIndex = inputControls.IndexOf(this.ActiveControl);

            if (currentIndex != -1)
            {
                int nextIndex = (currentIndex + direction + inputControls.Count) % inputControls.Count;
                inputControls[nextIndex].Focus();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            this.RefreshData();
        }

        private void RefreshData()
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=Regestration;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                con.Open();

                string query = "SELECT * FROM CGPA";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds);
                DataTable dt = ds.Tables[0];

                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Refresh();
                this.dataGridView1.ClearSelection();

                this.txtID.Clear();
                this.txtName.Clear();
                this.txtCredit.Clear();
                this.labelCgpa.Text = "";

                this.comboGrade.Items.Clear();
                this.comboGrade.Items.Add("Select Grade");
                this.comboGrade.Items.Add("A+");
                this.comboGrade.Items.Add("A");
                this.comboGrade.Items.Add("B+");
                this.comboGrade.Items.Add("B");
                this.comboGrade.Items.Add("C+");
                this.comboGrade.Items.Add("C");
                this.comboGrade.Items.Add("D+");
                this.comboGrade.Items.Add("D");
                this.comboGrade.Items.Add("F");

                this.comboGrade.SelectedIndex = 0;

                // ✅ Recalculate total credit every refresh
                double sumCredit = 0.0;
                foreach (DataRow row in dt.Rows)
                {
                    sumCredit += Convert.ToDouble(row["Credit"]);
                }
                totalAddedCredit = sumCredit;
                label6.Text = "Total Credit: " + totalAddedCredit.ToString("0.00");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                string id = this.txtID.Text;
                string courseName = this.txtName.Text.Trim();
                string grade = this.comboGrade.Text;
                string credit = this.txtCredit.Text;

                if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(courseName) ||
                    string.IsNullOrEmpty(grade) || string.IsNullOrEmpty(credit))
                {
                    MessageBox.Show("Please fill up all the information", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;

                }

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["Course_Name"].Value != null &&
                        row.Cells["Course_Name"].Value.ToString().Trim().Equals(courseName, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Course already exists.");
                        return;
                    }
                }

                double cgpa = 0.0;
                switch (grade)
                {
                    case "A+": cgpa = 4.00; break;
                    case "A": cgpa = 3.75; break;
                    case "B+": cgpa = 3.50; break;
                    case "B": cgpa = 3.25; break;
                    case "C+": cgpa = 3.00; break;
                    case "C": cgpa = 2.75; break;
                    case "D+": cgpa = 2.50; break;
                    case "D": cgpa = 2.25; break;
                    case "F": cgpa = 0.00; break;
                    default:
                        MessageBox.Show("Invalid grade selected.");
                        return;
                }

                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=Regestration;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))
                {
                    con.Open();

                    string query = "INSERT INTO CGPA (Id, Course_Name, Grade, Credit, Cgpa) VALUES (@id, @courseName, @grade, @credit, @cgpa)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@courseName", courseName);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@credit", credit);
                        cmd.Parameters.AddWithValue("@cgpa", cgpa);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            this.RefreshData(); // ✅ Will auto update total
                            this.txtID.Clear();
                            this.txtName.Clear();
                            this.txtCredit.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Data insertion failed.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            try
            {
                string id = this.txtID.Text;
                string courseName = this.txtName.Text;
                string grade = this.comboGrade.Text;
                string credit = this.txtCredit.Text;

                if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(courseName) || string.IsNullOrEmpty(grade) || string.IsNullOrEmpty(credit))
                {
                    MessageBox.Show("Please fill up all the information");
                    return;
                }

                double cgpa = 0.0;
                switch (grade)
                {
                    case "A+": cgpa = 4.00; break;
                    case "A": cgpa = 3.75; break;
                    case "B+": cgpa = 3.50; break;
                    case "B": cgpa = 3.25; break;
                    case "C+": cgpa = 3.00; break;
                    case "C": cgpa = 2.75; break;
                    case "D+": cgpa = 2.50; break;
                    case "D": cgpa = 2.25; break;
                    case "F": cgpa = 0.00; break;
                    default:
                        MessageBox.Show("Invalid grade selected.");
                        return;
                }

                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=Regestration;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))
                {
                    con.Open();

                    string updateQuery = "UPDATE CGPA SET Course_Name = @courseName, Grade = @grade, Credit = @credit, Cgpa = @cgpa WHERE Id = @id";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                    {
                        updateCmd.Parameters.AddWithValue("@id", id);
                        updateCmd.Parameters.AddWithValue("@courseName", courseName);
                        updateCmd.Parameters.AddWithValue("@grade", grade);
                        updateCmd.Parameters.AddWithValue("@credit", credit);
                        updateCmd.Parameters.AddWithValue("@cgpa", cgpa);

                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show(" updated successfully.");
                            this.RefreshData(); // ✅ Update total again
                        }
                        else
                        {
                            MessageBox.Show("Update failed ");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=Regestration;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                con.Open();
                string query = "delete CGPA";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                this.dataGridView1.Refresh();
                this.dataGridView1.ClearSelection();
                this.txtID.Clear();
                this.txtName.Clear();
                this.txtCredit.Clear();
                this.label6.Text = " ";
                totalAddedCredit = 0.0; // ✅ Reset total
                this.RefreshData();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCal_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=Regestration;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))
                {
                    con.Open();

                    string query = "SELECT Credit, Cgpa FROM CGPA";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    double totalCredit = 0.0;
                    double weightedCgpaSum = 0.0;

                    while (reader.Read())
                    {
                        double credit = Convert.ToDouble(reader["Credit"]);
                        double cgpa = Convert.ToDouble(reader["Cgpa"]);

                        totalCredit += credit;
                        weightedCgpaSum += (credit * cgpa);
                    }

                    reader.Close();

                    if (totalCredit == 0)
                    {
                        label6.Text = "Total Credit: 0";
                        labelCgpa.Text = "CGPA: N/A";
                        MessageBox.Show("No data found to calculate CGPA.");
                        return;
                    }

                    double finalCgpa = weightedCgpaSum / totalCredit;

                    label6.Text = "Total Credit: " + totalCredit.ToString("0.00");
                    labelCgpa.Text = "CGPA: " + finalCgpa.ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                this.dataGridView1.ClearSelection();
                return;
            }
            this.SelectedRowindex = e.RowIndex;
            var id = dataGridView1.Rows[SelectedRowindex].Cells["Id"].Value;
            try
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=Regestration;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                con.Open();
                string query = "select * from CGPA where id= " + id;
                SqlCommand cmd = new SqlCommand(query, con);
                DataSet ds = new DataSet();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                if (dt.Rows.Count > 1)
                {
                    MessageBox.Show("Invalid id");
                    return;
                }
                this.txtID.Text = dt.Rows[0]["Id"].ToString();
                this.txtName.Text = dt.Rows[0]["Course_Name"].ToString();
                this.txtCredit.Text = dt.Rows[0]["Credit"].ToString();
                this.comboGrade.Text = dt.Rows[0]["Grade"].ToString();

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text))
                {
                    MessageBox.Show("Please select a course to delete.");
                    return;
                }

                string courseName = txtName.Text;

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete the course '{courseName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-FAINNOS\\SQLEXPRESS;Initial Catalog=Regestration;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))
                    {
                        con.Open();

                        string query = "DELETE FROM CGPA WHERE Id = @id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", txtID.Text);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Course deleted successfully.");
                                this.RefreshData(); 
                            }
                            else
                            {
                                MessageBox.Show("Delete failed. Course not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

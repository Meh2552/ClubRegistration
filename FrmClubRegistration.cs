using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ClubRegistration
{
    public partial class FrmClubRegistration : Form
    {
        public ClubRegistrationQuery crq = new ClubRegistrationQuery();

        private string FirstName, MiddleName, LastName, Gender, Program;
        private int Age, ID, Count;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        public int getAge(string age)
        {
            if (Regex.IsMatch(age, @"^[0-9]{1,3}$"))
            {
                Age = Int32.Parse(age);
            }

            else throw new FormatException();

            return Age;
        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {
            refreshListOfClubMembers();
            Count = registrationID();

            string[] ListOfProgram = new string[]{
                "BS Information Technology",
                "BS Computer Science",
                "BS Information Systems",
                "BS in Accountancy",
                "BS in Hospitality Management",
                "BS in Tourism Management"
            };

            for (int i = 0; i < 6; i++)
            {
                cbPrograms.Items.Add(ListOfProgram[i].ToString());
            }
        }

        private void clearFields()
        {
            txtFirstName.Clear();
            txtMiddleInitial.Clear();
            txtLastName.Clear();
            cbGender.SelectedIndex = -1;
            cbPrograms.SelectedIndex = -1;
            txtAge.Clear();
            txtStudentNo.Clear();
        }

        private void refreshListOfClubMembers()
        {
            crq.DisplayList();
            dataGridView1.DataSource = crq.bindingSource;

            try
            {
                dataGridView1.Columns["ID"].Visible = false;
            }
            catch (Exception ex) { }
        }

        private int registrationID()
        {
            int highest = 0;
            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        int value = Convert.ToInt32(row.Cells["ID"].Value);
                        if (value > highest)
                        {
                            highest = value;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
            return highest + 1;
        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            bool valid = true;

            try
            {
                if (txtFirstName.Text == "" || txtLastName.Text == "" || txtMiddleInitial.Text == "" ||
                    txtStudentNo.Text == "" || txtAge.Text == "")
                    throw new ArgumentNullException();

                ID = registrationID();
                StudentId = long.Parse(txtStudentNo.Text);
                FirstName = txtFirstName.Text;
                MiddleName = txtMiddleInitial.Text;
                LastName = txtLastName.Text;
                Age = getAge(txtAge.Text);
                Gender = cbGender.SelectedItem.ToString();
                Program = cbPrograms.SelectedItem.ToString();

                if (crq.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program))
                {
                    MessageBox.Show("Registry File Created for Student: " + txtStudentNo.Text, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    refreshListOfClubMembers();
                }
                else MessageBox.Show("Registry File Creation Failed for Student: " + txtStudentNo.Text, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Invalid input, please try again.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                valid = false;
            }

            if (valid)
            {
                clearFields();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            refreshListOfClubMembers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            FrmUpdateMember updateMemberForm = new FrmUpdateMember();
            updateMemberForm.ShowDialog();
        }
    }
}

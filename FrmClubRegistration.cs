using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ClubRegistration
{
    public partial class FrmClubRegistration : Form
    {
        public static ClubRegistrationQuery crq = new ClubRegistrationQuery();

        private string FirstName, MiddleName, LastName, Gender, Program;
        private int Age, ID, Count;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        public int Age(string age)
        {
            if (Regex.IsMatch(age, @"^[0-9]{1,3}$"))
            {
                _Age = Int32.Parse(age);
            }

            else throw new FormatException();

            return _Age;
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
                        int value = Convert.ToInt32(row.["ID"].Value);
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

        private void btnRegister_Click(object sender, EventArgs e)
        {
            bool valid = true;

            try
            {
                if (txtFirstName.Text == "" || txtLastName.Text == "" || txtMiddleInitial.Text == "" ||
                    txtStudentNo.Text == "" || txtAge.Text == "")
                    throw new ArgumentNullException();

                string outtext = "  -- Student Information --  \n\n";

                outtext += "Student Number: " + txtStudentNo.Text + "\n";
                outtext += "Full Name: " + FullName(txtLastName.Text, txtFirstName.Text, txtMiddleInitial.Text) + "\n";
                outtext += "Program: " + cbPrograms.Text + "\n";
                outtext += "Age: " + Age(txtAge.Text).ToString() + "\n";

                string docPath =
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath,
                string.Concat(txtStudentNo.Text, ".txt"))))
                {
                    MessageBox.Show("Registry File Created for Student: " + txtStudentNo.Text, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    outputFile.WriteLine(outtext);
                }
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

        private void btnRegister_Click_1(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            refreshListOfClubMembers();
            Count++;
        }
    }
}

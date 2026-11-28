using System.Data;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ClubRegistration
{
    public partial class FrmUpdateMember : Form
    {
        public ClubRegistrationQuery crq = new ClubRegistrationQuery();

        private int ID, Age;

        public FrmUpdateMember()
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
            string[] ListOfProgram = new string[]{
                "BS Information Technology",
                "BS Computer Science",
                "BS Information Systems",
                "BS in Accountancy",
                "BS in Hospitality Management",
                "BS in Tourism Management"
            };

            foreach (string program in ListOfProgram)
            {
                cbPrograms.Items.Add(program);
            }

            foreach (string studentNo in crq.GetStudentNumbers())
            {
                cbStudentNo.Items.Add(studentNo);
            }
        }

        private void clearFields()
        {
            txtFirstName.Clear();
            txtMiddleInitial.Clear();
            txtLastName.Clear();
            cbGender.SelectedIndex = -1;
            cbPrograms.SelectedIndex = -1;
            cbStudentNo.SelectedIndex = -1;
            txtAge.Clear();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            bool valid = true;

            try
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text) 
                    || string.IsNullOrWhiteSpace(txtAge.Text) || cbGender.SelectedIndex == -1 || cbPrograms.SelectedIndex == -1 
                    || cbStudentNo.SelectedIndex == -1)
                {
                    valid = false;
                    throw new ArgumentNullException("Please fill in all required fields.");
                }

                crq.UpdateStudent(
                    ID,
                    Convert.ToInt64(cbStudentNo.SelectedItem),
                    txtFirstName.Text,
                    txtMiddleInitial.Text,
                    txtLastName.Text,
                    getAge(txtAge.Text),
                    cbGender.SelectedItem.ToString(),
                    cbPrograms.SelectedItem.ToString()
                );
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

        private void cbStudentNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                long studentNo = cbStudentNo.SelectedItem != null ? long.Parse(cbStudentNo.SelectedItem.ToString()) : -1;
                DataTable dataTable = crq.GetStudentById(studentNo);

                if (dataTable.Rows.Count > 0)
                {
                    DataRow row = dataTable.Rows[0];
                    txtFirstName.Text = row["FirstName"].ToString();
                    txtMiddleInitial.Text = row["MiddleName"].ToString();
                    txtLastName.Text = row["LastName"].ToString();
                    cbGender.SelectedItem = row["Gender"].ToString();
                    cbPrograms.SelectedItem = row["Program"].ToString();
                    txtAge.Text = row["Age"].ToString();
                    this.ID = Convert.ToInt32(row["ID"]);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Invalid input, please try again.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

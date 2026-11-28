using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;

namespace ClubRegistration
{
    public class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;

        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString;

        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        public ClubRegistrationQuery()
        {
            this.connectionString = "Data Source=ANNEX-PC00;Initial Catalog=ClubDBPomaris;" +
                "User ID=pomaris.402145;Password=123456;Pooling=False;" +
                "Encrypt=False;Trust Server Certificate=True";

            sqlConnect = new SqlConnection(connectionString);

            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }

        string viewClubMembers = "SELECT id, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers";
        public bool DisplayList()
        {
            bool output = false;
            try
            {
                sqlAdapter = new SqlDataAdapter(viewClubMembers, sqlConnect);

                dataTable.Clear();
                int rows = sqlAdapter.Fill(dataTable);
                bindingSource.DataSource = dataTable;

                output = rows > 0 ? true : false;
            }

            catch (Exception ex) { }
            return output;
        }

        public bool RegisterStudent(int ID, long StudentID, string FirstName, string
                                    MiddleName, string LastName, int Age, string Gender, string Program)
        {
            try
            {
                sqlCommand = new SqlCommand("INSERT INTO ClubMembers VALUES(@ID, @StudentID, " +
                        "@FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)", sqlConnect);

                sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
                sqlCommand.Parameters.Add("@RegistrationID", SqlDbType.BigInt).Value = StudentID;
                sqlCommand.Parameters.Add("@StudentID", SqlDbType.VarChar).Value = StudentID;
                sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
                sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
                sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
                sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
                sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
                sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;
                sqlConnect.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnect.Close();
                return true;
            }

            catch (Exception ex) { return false; }
        }

        public bool UpdateStudent(int ID, long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            try
            {
                sqlCommand = new SqlCommand("UPDATE ClubMembers SET StudentID=@StudentID, FirstName=@FirstName, " +
                    "MiddleName=@MiddleName, LastName=@LastName, Age=@Age, Gender=@Gender, Program=@Program WHERE ID=@ID", sqlConnect);
                sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
                sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
                sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
                sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
                sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
                sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
                sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
                sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;
                sqlConnect.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnect.Close();
                return true;
            }
            catch (Exception ex) { return false; }
        }

        public List<string> GetStudentNumbers()
        {
            var studentNumbers = new List<string>();
            try
            {
                sqlCommand = new SqlCommand("SELECT StudentId FROM ClubMembers", sqlConnect);
                sqlConnect.Open();
                sqlReader = sqlCommand.ExecuteReader();
                while (sqlReader.Read())
                {
                    studentNumbers.Add(sqlReader["StudentId"].ToString());
                }
                sqlReader.Close();
                sqlConnect.Close();
            }
            catch (Exception ex)
            {
            }
            return studentNumbers;
        }

        public DataTable GetStudentById(long studentId)
        {
            DataTable studentData = new DataTable();
            try
            {
                sqlCommand = new SqlCommand("SELECT * FROM ClubMembers WHERE StudentId=@StudentId", sqlConnect);
                sqlCommand.Parameters.Add("@StudentId", SqlDbType.BigInt).Value = studentId;
                sqlAdapter = new SqlDataAdapter(sqlCommand);
                sqlAdapter.Fill(studentData);
            }
            catch (Exception ex)
            {
            }
            return studentData;
        }
    }
}

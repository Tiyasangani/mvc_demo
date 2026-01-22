using mvc_demo.Models;
using System.Data.SqlClient;

namespace mvc_demo.DAL
{
    public class STUDENTDB
    {
        private readonly string cs =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\USERS\LENOVO\SOURCE\REPOS\MVC_DEMO\MVC_DEMO\APP_DATA\DATABASE1.MDF;
              Integrated Security=True";

        public Student GetStudentById(int id)
        {
            Student s = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Student WHERE StudentId=@id", con);

                cmd.Parameters.AddWithValue("@id", id);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    s = new Student
                    {
                        StudentId = (int)dr["StudentId"],
                        Name = dr["Name"].ToString(),
                        Age = (int)dr["Age"],
                        City = dr["City"].ToString()
                    };
                }
            }
            return s;
        }

        public void UpdateStudent(Student s)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Student SET Name=@Name, Age=@Age, City=@City WHERE StudentId=@StudentId", con);

                cmd.Parameters.AddWithValue("@StudentId", s.StudentId);
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Age", s.Age);
                cmd.Parameters.AddWithValue("@City", s.City);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

namespace RandomCourseFBook.Models
{
    public class DefaultDataService
    {
        private String ConnectionString;

        public static List<MarkRange> markRanges = null;

        public DefaultDataService() {
            ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            markRanges = new List<MarkRange>();
            markRanges.Add(new MarkRange { Symbol = "F", MinOfRange = 0, MaxOfRange = 59 });
            markRanges.Add(new MarkRange { Symbol = "D", MinOfRange = 60, MaxOfRange = 64 });
            markRanges.Add(new MarkRange { Symbol = "D+", MinOfRange = 65, MaxOfRange = 69 });
            markRanges.Add(new MarkRange { Symbol = "C", MinOfRange = 70, MaxOfRange = 74 });
            markRanges.Add(new MarkRange { Symbol = "C+", MinOfRange = 75, MaxOfRange = 79 });
            markRanges.Add(new MarkRange { Symbol = "B", MinOfRange = 80, MaxOfRange = 84 });
            markRanges.Add(new MarkRange { Symbol = "B+", MinOfRange = 85, MaxOfRange = 89 });
            markRanges.Add(new MarkRange { Symbol = "A", MinOfRange = 90, MaxOfRange = 94 });
            markRanges.Add(new MarkRange { Symbol = "A+", MinOfRange = 95, MaxOfRange = 100 });
        }

        public List<Student> getAllStudentsByMarkRange(int min, int max)
        {
            List<Student> students = new List<Student>();
            using (SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=DB3;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("select * from Students where Grade >= @minMark AND Grade <=@maxMark", con))
                {
                    cmd.Parameters.Add(new SqlParameter("@minMark", min));
                    cmd.Parameters.Add(new SqlParameter("@maxMark", max));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student st = new Student
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                FirstName = Convert.ToString(reader["FirstName"]),
                                Surname = Convert.ToString(reader["LastName"]),
                                Sex = Convert.ToString(reader["Sex"]),
                                Grade = Convert.ToInt32(reader["Grade"])
                            };
                            students.Add(st);
                        }
                    }
                }
                con.Close();
            }
                return students;
        }


        public List<Student> getAllStudentsBySexAndMarkRange(String sex, int min, int max)
        {
            List<Student> students = new List<Student>();
            using (SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=DB3;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("select * from Students where Sex = @sex AND Grade >= @minMark AND Grade <=@maxMark", con))
                {
                    cmd.Parameters.Add(new SqlParameter("@sex", sex));
                    cmd.Parameters.Add(new SqlParameter("@minMark", min));
                    cmd.Parameters.Add(new SqlParameter("@maxMark", max));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student st = new Student
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                FirstName = Convert.ToString(reader["FirstName"]),
                                Surname = Convert.ToString(reader["LastName"]),
                                Sex = Convert.ToString(reader["Sex"]),
                                Grade = Convert.ToInt32(reader["Grade"])
                            };
                            students.Add(st);
                        }
                    }
                }
                con.Close();
            }
            return students;
        }

        public List<Image> getAllImages() {
            List<Image> images = new List<Image>();
            using (SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=DB3;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("select * from Images", con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Image image = new Image
                            {
                                StudentID = Convert.ToInt32(reader["StudentID"]),
                                ImageRaw = Convert.ToString(reader["B64Image"])
                            };
                            images.Add(image);
                        }
                    }
                }
                con.Close();
            }
            return images;
        }
    }
}
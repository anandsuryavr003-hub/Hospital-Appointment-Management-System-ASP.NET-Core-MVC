using System.Data;
using System.Data.SqlClient;

namespace Core_Project.Models
{
    public class DBClass
    {
        SqlConnection con = new SqlConnection(@"server=DESKTOP-44VA0HV\SQLEXPRESS;database=Core Project;Integrated security=true");

        public int logincount(Login objcls)
        {
            SqlCommand cmd = new SqlCommand("sp_logincount", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@una", objcls.username);
            cmd.Parameters.AddWithValue("@pwd", objcls.password);
            con.Open();
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return count;
        }
        public int loginid(Login objcls)
        {
            SqlCommand cmd = new SqlCommand("sp_loginid", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@una", objcls.username);
            cmd.Parameters.AddWithValue("@pwd", objcls.password);
            con.Open();
            int id = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return id;
        }
        public string logintype(Login objcls)
        {
            SqlCommand cmd = new SqlCommand("sp_logintype", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@una", objcls.username);
            cmd.Parameters.AddWithValue("@pwd", objcls.password);
            con.Open();
            string type = Convert.ToString(cmd.ExecuteScalar());
            con.Close();

            return type;
        }
        public string MaxIdLogin()
        {
            SqlCommand cmd = new SqlCommand("sp_MaxIdLogin", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            string result = Convert.ToString(cmd.ExecuteScalar());
            con.Close();

            return result;
        }
        public string DoctorInsert(int docid, string docname, string speciality, int experience, string contact)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_doctorinsert", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Docuid", docid);
                cmd.Parameters.AddWithValue("@Docname", docname);
                cmd.Parameters.AddWithValue("@Docspecialty", speciality);
                cmd.Parameters.AddWithValue("@Docexperience", experience);
                cmd.Parameters.AddWithValue("@Doccontact", contact);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return "Inserted Successfully";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                return ex.Message;
            }
        }
        public string login(int regid, string username, string password, string logtype)
        {
            SqlCommand cmd = new SqlCommand("sp_login", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@regid", regid);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.Parameters.AddWithValue("@logtype", logtype);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return "Inserted Successfully";
        }
        public string UserInsert(int regid, string name, int age, string email, string phone)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_userinsert", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@uid", regid);
                cmd.Parameters.AddWithValue("@uname", name);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@phone", phone);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return "Inserted Successfully";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                return ex.Message;
            }
        }
        public List<Doctor> GetDoctors()
        {
            List<Doctor> list = new List<Doctor>();

            SqlCommand cmd = new SqlCommand("sp_GetDoctors", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Doctor d = new Doctor();
                d.Doctor_ID = Convert.ToInt32(dr["Doctor_ID"]);
                d.Name = dr["Name"].ToString();
                d.Speciality = dr["Speciality"].ToString();
                d.Experience = dr["Experience"].ToString();
                d.Contact = dr["Contact"].ToString();

                list.Add(d);
            }
            con.Close();
            return list;
        }
        public string BookAppointment(Appointment objcls)
        {
            SqlCommand cmd = new SqlCommand("sp_BookAppointment", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Doctor_ID", objcls.Doctor_ID);
            cmd.Parameters.AddWithValue("@User_ID", objcls.User_ID);
            cmd.Parameters.AddWithValue("@SlotTime", objcls.SlotTime);
            cmd.Parameters.AddWithValue("@AppointmentDate", objcls.AppointmentDate);

            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();

            if (i > 0)
            {
                objcls.Status = "Pending";
                return "Appointment booked successfully!";
            }
            else
                return "Failed to book appointment!";
        }
        public List<Appointment> GetDoctorAppointments(int doctorId)
        {
            List<Appointment> list = new List<Appointment>();
            SqlCommand cmd = new SqlCommand("sp_GetDoctorAppointments", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Doctor_ID", doctorId);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Appointment obcls = new Appointment();
                obcls.Appointment_ID = Convert.ToInt32(dr["Appointment_ID"]);
                obcls.User_ID = Convert.ToInt32(dr["User_ID"]); // just store user id
                obcls.SlotTime = dr["SlotTime"].ToString();
                obcls.AppointmentDate = dr["Appointment_Date"].ToString();
                obcls.Status = dr["Status"].ToString();
                list.Add(obcls);
            }
            con.Close();
            return list;
        }
        public string UpdateAppointmentStatus(int appointmentId, string status)
        {
            SqlCommand cmd = new SqlCommand("sp_UpdateAppointmentStatus", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Appointment_ID", appointmentId);
            cmd.Parameters.AddWithValue("@Status", status);

            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();

            if (i > 0)
                return "Status updated successfully!";
            else
                return "Failed to update status!";
        }
        public List<Appointment> GetUserAppointmentsFull(int userId)
        {
            List<Appointment> list = new List<Appointment>();

            SqlCommand cmd = new SqlCommand("sp_GetUserAppointmentsFull", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@User_ID", userId);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Appointment a = new Appointment();
                a.Doctor_ID = Convert.ToInt32(dr["Doctor_ID"]);
                a.SlotTime = dr["SlotTime"].ToString();
                a.AppointmentDate = dr["Appointment_Date"].ToString();
                a.Status = dr["Status"].ToString();
                list.Add(a);
            }

            con.Close();
            return list;
        }
    }   
}

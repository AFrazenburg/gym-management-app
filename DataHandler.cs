using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PersonalProject_2026_C_
{
    internal class DataHandler
    {
        public DataHandler() { }

        string conn = "Data Source=AALIYAH\\SQLEXPRESS;Initial Catalog=AGymMembers;Integrated Security=True;Trust Server Certificate=True";
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter adapter; // Check list *** always put this in 

        public void UpdateMem (int idNo, string memberFname, string memberLname, int cellNo, string addy)
        {
            string query = $"UPDATE Members SET IDno = '{idNo}', MemberFname = '{memberFname}', MemberLname = '{memberLname}', CellNo = '{cellNo}', MemberAddy = '{addy}' WHERE IDno = '{idNo}' ";
            con = new SqlConnection (conn);
            con.Open ();

            try
            {
            cmd.ExecuteNonQuery(); MessageBox.Show("oh no! something went wrong");
            }

            catch (Exception e) { Console.WriteLine(e.Message); }

            finally { con.Close(); }


        }

        public void DeleteMem (int idNo)
        { 
            string query = $"DELETE FROM Members WHERE IDno = '{idNo}'";
            con = new SqlConnection(conn);
            con.Open();

            try
            {
                cmd.ExecuteNonQuery(); MessageBox.Show("oh no! something went wrong :( ");
            }

            catch (Exception e) { Console.WriteLine(e.Message); }

            finally { con.Close(); }
        }

        public void RegisterMem (int idNo, string memberFname, string memberLname, int cellNo, string addy)
        {
            string query = $"INSERT INTO Members (IDno, MemberFname, MemberLname, CellNo, MemberAddy" +
                           $"VALUES ({idNo}, {memberFname}, {memberLname}, {cellNo}, {addy} )";
            
            con = new SqlConnection(conn);
            con.Open();

        }

        public DataTable view()
        {
            DataTable dt = new DataTable();  //straight from Mr Crombrinck class work, refer back to notes tho - PRG262 : Week2, Day 3 

            try
            {
                con = new SqlConnection(conn);
                string query = "SELECT * FROM Members";

                adapter = new SqlDataAdapter(query, con);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return dt;
        }

        public void viewMem ()
        { 
            string query = "SELECT * FROM Members";
            DataTable dt = new DataTable();

        }



    }
}

using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace DELIVERY_SESTEM_203.Class
{
    internal class Score
    {
        private int _subjectId;  // varaible in class for store data
        private int _studentId;
        private int _midterm;
        private int _final;

        public int SubjectId { get { return _subjectId; } set { _subjectId = value; } }
        public int StudentId { get { return _studentId; } set { _studentId = value; } }
        public int Midterm { get { return _midterm; } set { _midterm = value; } }
        public int Final { get { return _final; } set { _final = value; } }

        //INSERT
        public void Insert()
        {
            OracleCommand cmd = new OracleCommand("SCORE_INSERT", Program.cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("P_SUBJECTID", OracleDbType.Int32).Value = SubjectId;
            cmd.Parameters.Add("P_STUDENTID", OracleDbType.Int32).Value = StudentId;
            cmd.Parameters.Add("P_MIDTERM", OracleDbType.Int32).Value = Midterm;
            cmd.Parameters.Add("P_FINAL", OracleDbType.Int32).Value = Final;

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Insert Successful");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //UPDATE
        public void Update()
        {
            OracleCommand cmd = new OracleCommand("SCORE_UPDATE", Program.cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("P_SUBJECTID", OracleDbType.Int32).Value = SubjectId;
            cmd.Parameters.Add("P_STUDENTID", OracleDbType.Int32).Value = StudentId;
            cmd.Parameters.Add("P_MIDTERM", OracleDbType.Int32).Value = Midterm;
            cmd.Parameters.Add("P_FINAL", OracleDbType.Int32).Value = Final;

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Update Successful ✅");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //DELETE
        public void Delete()
        {
            OracleCommand cmd = new OracleCommand("SCORE_DELETE", Program.cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("P_SUBJECTID", OracleDbType.Int32).Value = SubjectId;
            cmd.Parameters.Add("P_STUDENTID", OracleDbType.Int32).Value = StudentId;

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Delete Successful ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // SELECT
        public DataSet SelectRecord()
        {
            OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM score_tbl", Program.cn);
            DataSet ds = new DataSet();

            try
            {
                da.Fill(ds);
              
                return ds;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }
   
    }
}
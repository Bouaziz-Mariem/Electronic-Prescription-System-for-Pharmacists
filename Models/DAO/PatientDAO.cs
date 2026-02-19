using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;

namespace ProjetExam.Models.DAO
{
    public class PatientDAO
    {
        private readonly string cnx;
        public PatientDAO(IConfiguration configuration)
        {
            cnx = configuration.GetConnectionString("cnx");
           
        }
        public List<Patient> GetPatients()
        {
            List<Patient> patients = new List<Patient>();
            try
            {
                SqlConnection connexion = new SqlConnection(cnx);
                connexion.Open();
                SqlCommand cmd = new SqlCommand(
                    "select * from Patient", connexion
                    );
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Patient p = new Patient()
                    {
                        IdPatient = dr.GetInt32(0),
                        Nom = dr.GetString(1),
                        Prenom = dr.GetString(2),
                        DateNaissance = dr.GetDateTime(3),
                        Adresse = dr.GetString(4)
                    };
                    patients.Add(p);
                }
                connexion.Close();
            }
            catch (Exception ex) { }
            
                return patients;
            
        }
        public Patient GetPatientByName(string Nom)
        {
            SqlConnection connexion = new SqlConnection(cnx);
            Patient p = null;
            try
            {
                connexion.Open();
                SqlCommand cmd = new SqlCommand("select * from Patient where Nom = @nom", connexion);
                cmd.Parameters.AddWithValue("@nom", Nom);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    p = new Patient()
                      {
                          IdPatient = dr.GetInt32(0),
                          Nom = dr.GetString(1),
                          Prenom = dr.GetString(2),
                          DateNaissance = dr.GetDateTime(3),
                          Adresse = dr.GetString(4)
                      };
                }
            }
            catch (Exception ex)
            {
                
            }
            finally
            {
                connexion.Close();
            }
            return p;
        }

        public bool AddPatient(Patient P)
        {
            SqlConnection connexion = new SqlConnection(cnx);
            try
            {
                connexion.Open();
                SqlCommand cmd = new SqlCommand("insert into Patient (Nom, Prenom, DateNaissance, Adresse) values (@nom, @prenom, @datenaiss, @adresse)", connexion);
                cmd.Parameters.AddWithValue("@nom", P.Nom);
                cmd.Parameters.AddWithValue("@prenom", P.Prenom);
                cmd.Parameters.AddWithValue("@datenaiss", P.DateNaissance);
                cmd.Parameters.AddWithValue("@adresse", P.Adresse);

                int n = cmd.ExecuteNonQuery();
                return n > 0;
            }
            catch (Exception ex)
            {
                
            }
            finally
            {
                connexion.Close();
            }
            return false;
        }
        public bool UpdatePatient(Patient p)
        {
            SqlConnection connexion = new SqlConnection(cnx);
            try
            {
                connexion.Open();
                SqlCommand cmd = new SqlCommand("update Patient set Nom = @nom, Prenom = @prenom, DateNaissance =@datenaiss, Adresse = @adresse where IdPatient = @id", connexion);
                cmd.Parameters.AddWithValue("@nom", p.Nom);
                cmd.Parameters.AddWithValue("@prenom", p.Prenom);
                cmd.Parameters.AddWithValue("@datenaiss", p.DateNaissance);
                cmd.Parameters.AddWithValue("@adresse", p.Adresse);
                cmd.Parameters.AddWithValue("@id", p.IdPatient);
                int n = cmd.ExecuteNonQuery();
                return n > 0;
            }
            catch (Exception ex)
            {
                // Log or handle exception if needed
            }
            finally
            {
                connexion.Close();
            }
            return false;
        }
        public bool DeletePatient(int id)
        {
            SqlConnection connexion = new SqlConnection(cnx);
            try
            {
                connexion.Open();
                SqlCommand cmd = new SqlCommand("delet from Article where IdPatient = @id", connexion);
                cmd.Parameters.AddWithValue("@id", id);
                int n = cmd.ExecuteNonQuery();
                return n > 0;
            }
            catch (Exception ex)
            {
                // Log or handle exception if needed
            }
            finally
            {
                connexion.Close();
            }
            return false;
        }







    }
}










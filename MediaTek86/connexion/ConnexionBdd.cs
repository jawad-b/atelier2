using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace MediaTek86.connexion
{
   
    public class ConnexionBdd
    {
        private static ConnexionBdd instance = null; // l'instance
        private MySqlConnection connection;

        
        private ConnexionBdd(string chaineConnexion)
        {
            try
            {
                // on cree la connexion
                connection = new MySqlConnection(chaineConnexion);
                connection.Open();
            }
            catch (Exception e)
            {
                // pb de connexion
                System.Windows.Forms.MessageBox.Show("Erreur de connexion à la bdd : " + e.Message, "Erreur BDD");
                Console.WriteLine("Erreur de connexion à la bdd : " + e.Message);
            }
        }

        public static ConnexionBdd GetInstance(string chaineConnexion)
        {
            if (instance == null)
            {
                instance = new ConnexionBdd(chaineConnexion);
            }
            return instance;
        }

       // pour les insert et update
        public void ReqUpdate(string stringQuery, Dictionary<string, object> parameters)
        {
            MySqlCommand command = new MySqlCommand(stringQuery, connection);
            if (parameters != null)
            {
                foreach (KeyValuePair<string, object> parameter in parameters)
                {
                    command.Parameters.Add(new MySqlParameter(parameter.Key, parameter.Value));
                }
            }
            try
            {
                command.Prepare();
                command.ExecuteNonQuery(); // execution
            }
            catch (Exception e)
            {
                Console.WriteLine("Erreur lors de l'exécution de la requête ReqUpdate : " + e.Message);
            }
        }

        
        public List<object[]> ReqSelect(string stringQuery, Dictionary<string, object> parameters)
        {
            List<object[]> records = new List<object[]>();
            MySqlCommand command = new MySqlCommand(stringQuery, connection);
            
            if (parameters != null)
            {
                foreach (KeyValuePair<string, object> parameter in parameters)
                {
                    command.Parameters.Add(new MySqlParameter(parameter.Key, parameter.Value));
                }
            }
            
            try
            {
                command.Prepare();
                MySqlDataReader reader = command.ExecuteReader();
                
                while (reader.Read())
                {
                    object[] row = new object[reader.FieldCount];
                    reader.GetValues(row);
                    records.Add(row);
                }
                
                reader.Close();
            }
            catch (Exception e)
            {
                System.Windows.Forms.MessageBox.Show("Erreur select : " + e.Message, "Erreur Requête");
                Console.WriteLine("Erreur select : " + e.Message);
                // Console.WriteLine(stringQuery);
            }
            return records;
        }
    }
}

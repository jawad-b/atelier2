using System;
using System.Collections.Generic;
using MediaTek86.connexion;
using MediaTek86.modele;

namespace MediaTek86.dal
{
    
    public class AccesDonnees
    {
        // 


        private static string connectionString = "server=localhost;user id=mediatek86user;password=Mediatek86!;database=mediatek86";

        
        public static bool ControleAuthentification(string login, string pwd)
        {
            try
            {
                string req = "SELECT * FROM responsable WHERE login=@login AND pwd=SHA2(@pwd, 256)";
                Dictionary<string, object> parameters = new Dictionary<string, object>();
                parameters.Add("@login", login);
                parameters.Add("@pwd", pwd);

                ConnexionBdd cursor = ConnexionBdd.GetInstance(connectionString);
                List<object[]> result = cursor.ReqSelect(req, parameters);

                if (result != null) {
                    if (result.Count > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Erreur détaillée : " + ex.Message, "Erreur de connexion BDD");
                Console.WriteLine("Erreur Auth: " + ex.Message);
                return false;
            }
        }

        public static List<Personnel> GetLesPersonnels()
        {
            List<Personnel> lesPersonnels = new List<Personnel>();
            string req1 = "SELECT p.idpersonnel, p.nom, p.prenom, p.tel, p.mail, p.idservice, s.nom as nomservice ";
            req1 += "FROM personnel p JOIN service s ON p.idservice = s.idservice ORDER BY p.nom, p.prenom";

            ConnexionBdd cursor = ConnexionBdd.GetInstance(connectionString);
            List<object[]> result = cursor.ReqSelect(req1, null);

            if (result != null)
            {
                foreach (object[] row in result)
                {
                    Personnel p = new Personnel(
                        (int)row[0],
                        (string)row[1],
                        (string)row[2],
                        row[3] == DBNull.Value ? "" : (string)row[3],
                        row[4] == DBNull.Value ? "" : (string)row[4],
                        (int)row[5],
                        (string)row[6]
                    );
                    lesPersonnels.Add(p);
                }
            }
            return lesPersonnels;
        }

        public static List<Service> GetLesServices()
        {
            List<Service> liste = new List<Service>();
            string req = "SELECT * FROM service ORDER BY nom";

            ConnexionBdd bdd = ConnexionBdd.GetInstance(connectionString);
            List<object[]> res = bdd.ReqSelect(req, null);

            if (res != null)
            {
                foreach (object[] r in res)
                {
                    Service s = new Service((int)r[0], (string)r[1]);
                    liste.Add(s);
                }
            }
            return liste;
        }

        public static void AddPersonnel(Personnel p)
        {
            string req = "INSERT INTO personnel(nom, prenom, tel, mail, idservice) ";
            req += "VALUES(@nom, @prenom, @tel, @mail, @idservice)";

            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@nom", p.Nom);
            parameters.Add("@prenom", p.Prenom);
            parameters.Add("@tel", p.Tel);
            parameters.Add("@mail", p.Mail);
            parameters.Add("@idservice", p.Idservice);

            ConnexionBdd cursor = ConnexionBdd.GetInstance(connectionString);
            cursor.ReqUpdate(req, parameters);
        }

        public static void UpdatePersonnel(Personnel p)
        {
            string r = "UPDATE personnel SET nom=@nom, prenom=@prenom, tel=@tel, mail=@mail, idservice=@idservice ";
            r += "WHERE idpersonnel=@idpersonnel";

            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("@nom", p.Nom);
            param.Add("@prenom", p.Prenom);
            param.Add("@tel", p.Tel);
            param.Add("@mail", p.Mail);
            param.Add("@idservice", p.Idservice);
            param.Add("@idpersonnel", p.Idpersonnel);

            ConnexionBdd cursor = ConnexionBdd.GetInstance(connectionString);
            cursor.ReqUpdate(r, param);
        }

        public static void DelPersonnel(Personnel p)
        {
            string req = "DELETE FROM personnel WHERE idpersonnel=@idpersonnel";
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@idpersonnel", p.Idpersonnel);

            ConnexionBdd.GetInstance(connectionString).ReqUpdate(req, parameters);
        }

        public static List<Absence> GetLesAbsences(int idperso)
        {
            List<Absence> lesAbsences = new List<Absence>();
            string requete = "SELECT a.idabsence, a.datedebut, a.datefin, a.idpersonnel, a.idmotif, m.libelle ";
            requete += "FROM absence a JOIN motif m ON a.idmotif = m.idmotif ";
            requete += "WHERE a.idpersonnel = @idperso ORDER BY a.datedebut DESC";

            Dictionary<string, object> p = new Dictionary<string, object>();
            p.Add("@idperso", idperso);

            ConnexionBdd bdd = ConnexionBdd.GetInstance(connectionString);
            List<object[]> result = bdd.ReqSelect(requete, p);

            if (result != null)
            {
                foreach (object[] row in result)
                {
                    Absence a = new Absence(
                        (int)row[0],
                        (DateTime)row[1],
                        (DateTime)row[2],
                        (int)row[3],
                        (int)row[4],
                        (string)row[5]
                    );
                    lesAbsences.Add(a);
                }
            }
            return lesAbsences;
        }

        public static List<Motif> GetLesMotifs()
        {
            List<Motif> lesMotifs = new List<Motif>();
            string req = "SELECT * FROM motif ORDER BY libelle";

            ConnexionBdd cursor = ConnexionBdd.GetInstance(connectionString);
            List<object[]> result = cursor.ReqSelect(req, null);

            if (result != null)
            {
                foreach (object[] row in result)
                {
                    Motif m = new Motif((int)row[0], (string)row[1]);
                    lesMotifs.Add(m);
                }
            }
            return lesMotifs;
        }

        public static void AddAbsence(Absence a)
        {
            string r = "INSERT INTO absence(datedebut, datefin, idpersonnel, idmotif) ";
            r += "VALUES(@datedebut, @datefin, @idpersonnel, @idmotif)";

            Dictionary<string, object> par = new Dictionary<string, object>();
            par.Add("@datedebut", a.Datedebut.ToString("yyyy-MM-dd HH:mm:ss"));
            par.Add("@datefin", a.Datefin.ToString("yyyy-MM-dd HH:mm:ss"));
            par.Add("@idpersonnel", a.Idpersonnel);
            par.Add("@idmotif", a.Idmotif);

            ConnexionBdd.GetInstance(connectionString).ReqUpdate(r, par);
        }

        public static void UpdateAbsence(Absence abs)
        {
            string req = "UPDATE absence SET datedebut=@datedebut, datefin=@datefin, idmotif=@idmotif ";
            req += "WHERE idabsence=@idabsence";

            Dictionary<string, object> p = new Dictionary<string, object>();
            p.Add("@datedebut", abs.Datedebut.ToString("yyyy-MM-dd HH:mm:ss"));
            p.Add("@datefin", abs.Datefin.ToString("yyyy-MM-dd HH:mm:ss"));
            p.Add("@idmotif", abs.Idmotif);
            p.Add("@idabsence", abs.Idabsence);

            ConnexionBdd cursor = ConnexionBdd.GetInstance(connectionString);
            cursor.ReqUpdate(req, p);
        }

        public static void DelAbsence(Absence a)
        {
            string req = "DELETE FROM absence WHERE idabsence=@id";
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@id", a.Idabsence);

            ConnexionBdd cursor = ConnexionBdd.GetInstance(connectionString);
            cursor.ReqUpdate(req, parameters);
        }

        public static bool VerifChevauchementAbsence(Absence a)
        {
            // Verification

            string req = "SELECT * FROM absence WHERE idpersonnel = @idpersonnel ";
            req += "AND idabsence != @idabsence ";
            req += "AND datedebut <= @datefin AND datefin >= @datedebut";

            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("@idpersonnel", a.Idpersonnel);
            param.Add("@idabsence", a.Idabsence);
            param.Add("@datedebut", a.Datedebut.ToString("yyyy-MM-dd HH:mm:ss"));
            param.Add("@datefin", a.Datefin.ToString("yyyy-MM-dd HH:mm:ss"));

            ConnexionBdd cursor = ConnexionBdd.GetInstance(connectionString);
            List<object[]> result = cursor.ReqSelect(req, param);

            if (result != null) {
                if (result.Count > 0)
                {
                    // Chevauchement
                    return true;
                }
            }
            return false;
        }
    }
}

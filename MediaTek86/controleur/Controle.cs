using System;
using System.Collections.Generic;
using MediaTek86.dal;
using MediaTek86.modele;

namespace MediaTek86.controleur
{
    
    public class Controle
    {
        
        public bool Authentification(string login, string pwd)
        {
            // verifier le mot de passe
            bool test = AccesDonnees.ControleAuthentification(login, pwd);
            return test;
        }

        public List<Personnel> GetLesPersonnels()
        {
            return AccesDonnees.GetLesPersonnels();
        }

        public List<Service> GetLesServices()
        {
            List<Service> liste = AccesDonnees.GetLesServices();
            return liste;
        }

        public void AddPersonnel(Personnel p)
        {
            AccesDonnees.AddPersonnel(p);
        }

        public void UpdatePersonnel(Personnel perso)
        {
            AccesDonnees.UpdatePersonnel(perso);
        }

        public void DelPersonnel(Personnel p)
        {
            AccesDonnees.DelPersonnel(p);
        }

        public List<Absence> GetLesAbsences(int id)
        {
            return AccesDonnees.GetLesAbsences(id);
        }

        public List<Motif> GetLesMotifs()
        {
            return AccesDonnees.GetLesMotifs();
        }

        public bool AddAbsence(Absence a)
        {
            // on verifie qu'il y a pas de chevauchement d'abord
            bool chevauchement = AccesDonnees.VerifChevauchementAbsence(a);
            if (chevauchement == true)
            {
                return false; // ça veut dire qu'on peut pas ajouter
            }
            else {
                AccesDonnees.AddAbsence(a);
                return true;
            }
        }

        public bool UpdateAbsence(Absence a)
        {
            bool ok = AccesDonnees.VerifChevauchementAbsence(a);
            if (ok)
            {
                return false;
            }
            AccesDonnees.UpdateAbsence(a);
            return true;
        }

        public void DelAbsence(Absence a)
        {
            AccesDonnees.DelAbsence(a);
        }
    }
}

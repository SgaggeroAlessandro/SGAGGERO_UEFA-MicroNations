using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UEFA_MicroNations
{
    public partial class Form1 : Form
    {
        List<Squadre> Partite = new List<Squadre>();
        string percorso = "Partite.txt";
        public struct Squadre
        {
            public string Nomec;
            public int Goalc;

            public string Nomeo;
            public int Goalo;

            public Squadre(string nomec, int goalc, string nomeo, int goalo)
            {
                Goalc = goalc;
                Nomec = nomec;
                Goalo = goalo;
                Nomeo = nomeo;
            }
        }



        public Form1()
        {
            InitializeComponent();
            Carica();
        }

        private void txtNomeCasa_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsLetter(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != ' ' && e.KeyChar != '.')
            {
                e.KeyChar = (char)0;
            }
        }

        private void txtGoalCasa_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.KeyChar = (char)0;
            }
        }

        private void txtNomeOspite_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsLetter(e.KeyChar) && e.KeyChar != (char)8 && e.KeyChar != ' ' && e.KeyChar != '.')
            {
                e.KeyChar = (char)0;
            }
        }

        private void txtGoalOspite_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.KeyChar = (char)0;
            }
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            string nomecasa = txtNomeCasa.Text;

            if (string.IsNullOrEmpty(nomecasa))
            {
                MessageBox.Show("Inserisci il nome della squadra di casa");
                return;
            }
            if (!int.TryParse(txtGoalCasa.Text, out int goalcasa))
            {
                MessageBox.Show("Inserisci un valore valido per i goal della squadra di casa");
                return;
            }

            string nomeospite = txtNomeOspite.Text;

            if (string.IsNullOrEmpty(nomeospite))
            {
                MessageBox.Show("Inserisci il nome della squadra ospite");
                return;
            }

            if (!int.TryParse(txtGoalOspite.Text, out int goalospite))
            {
                MessageBox.Show("Inserisci un valore valido per i goal della squadra ospite");
                return;
            }

            if (nomecasa.ToLower() == nomeospite.ToLower())
            {
                MessageBox.Show("I nomi delle due squadre non possono essere uguali, cambia quello di casa o quello degli ospiti");
                return;
            }
            Squadre partita = new Squadre(nomecasa, goalcasa, nomeospite, goalospite);

            string partitaString = $"Nome squadra di casa: {nomecasa}, Goal Squadra di casa: {goalcasa} - Nome squadra ospite: {nomeospite}, Goal Squadra ospite: {goalospite}";
            Partite.Add(partita);
            string[] righe = { $"{nomecasa};{goalcasa};{nomeospite};{goalospite}" };
            File.AppendAllLines(percorso, righe);
            lBPartite.Items.Add(partitaString);

            txtGoalCasa.Clear();
            txtGoalOspite.Clear();
            txtNomeCasa.Clear();
            txtNomeOspite.Clear();
        }

        private void btnCerca_Click(object sender, EventArgs e)
        {
            string nome = txtCerca.Text;

            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("Inserisci il nome della squadra da cercare");
                return;
            }
            string output = "";
            int partiteTrovate = 0;
            for (int i = 0; i < Partite.Count; i++)
            {
                if (nome.ToLower() == Partite[i].Nomec.ToLower() || nome.ToLower() == Partite[i].Nomeo.ToLower())
                {

                    output += $"{Partite[i].Nomec} {Partite[i].Goalc} - {Partite[i].Goalo} {Partite[i].Nomeo}\n";
                    partiteTrovate++;
                }
            }

            if (partiteTrovate > 0)
            {
                MessageBox.Show($"Partite trovate {partiteTrovate}:\n\n{output}");
            }
            else
            {
                MessageBox.Show("Nessuna partita trovata per la squadra" + " " + nome.ToString());
            }
            txtCerca.Clear();
        }

        private void btnModifica1_Click(object sender, EventArgs e)
        {
            if (Partite.Count == 0)
            {
                MessageBox.Show("Non è stata giocata alcuna partita");
                return;
            }

            int sommagoal = 0;
            int goalmax = 0;
            string partitaString = "";

            for (int i = 0; i < Partite.Count; i++)
            {
                int goalPartita = Partite[i].Goalc + Partite[i].Goalo;
                if (goalPartita > goalmax)
                {
                    goalmax = goalPartita;
                    partitaString = $"{Partite[i].Nomec} {Partite[i].Goalc} - {Partite[i].Goalo} {Partite[i].Nomeo}";
                }
                sommagoal += goalPartita;
            }

            List<string> nomiSquadre = new List<string>();

            for (int i = 0; i < Partite.Count; i++)
            {
                bool trovatoCasa = false;
                for (int j = 0; j < nomiSquadre.Count; j++)
                {
                    if (Partite[i].Nomec.ToLower() == nomiSquadre[j].ToLower())
                    {
                        trovatoCasa = true;
                        break;
                    }
                }
                if (!trovatoCasa)
                {
                    nomiSquadre.Add(Partite[i].Nomec);
                }

                bool trovatoOspite = false;
                for (int j = 0; j < nomiSquadre.Count; j++)
                {
                    if (Partite[i].Nomeo.ToLower() == nomiSquadre[j].ToLower())
                    {
                        trovatoOspite = true;
                        break;
                    }
                }
                if (!trovatoOspite)
                {
                    nomiSquadre.Add(Partite[i].Nomeo);
                }
            }

            string squadraMigliore = "";
            int maxGol = 0;

            for (int i = 0; i < nomiSquadre.Count; i++)
            {
                int golTotali = 0;

                for (int j = 0; j < Partite.Count; j++)
                {
                    if (nomiSquadre[i].ToLower() == Partite[j].Nomec.ToLower())
                    {
                        golTotali += Partite[j].Goalc;
                    }
                    if (nomiSquadre[i].ToLower() == Partite[j].Nomeo.ToLower())
                    {
                        golTotali += Partite[j].Goalo;
                    }
                }

                if (golTotali > maxGol)
                {
                    maxGol = golTotali;
                    squadraMigliore = nomiSquadre[i];
                }
            }

            if (goalmax > 0)
            {
                MessageBox.Show($"Partita con più gol ({goalmax} gol):\n\n{partitaString}");
            }
            else
            {
                MessageBox.Show("Non è stato segnato alcun gol");
            }

            MessageBox.Show($"Numero totale di gol nel campionato: {sommagoal}");

            if (maxGol > 0)
            {
                MessageBox.Show($"Squadra con più gol nel campionato:\n\n{squadraMigliore} con {maxGol} gol");
            }
        }

        private void Carica()
        {
            if (File.Exists(percorso))
            {
                string[] righe = File.ReadAllLines(percorso);

                for (int i = 0; i < righe.Length; i++)
                {
                    string riga = righe[i];

                    if (!string.IsNullOrWhiteSpace(riga))
                    {
                        string[] parti = riga.Split(';');

                        if (parti.Length == 4)
                        {
                            string nomecasa = parti[0].Trim();
                            int goalcasa = int.Parse(parti[1].Trim());
                            string nomeospite = parti[2].Trim();
                            int goalospite = int.Parse(parti[3].Trim());

                            Squadre partita = new Squadre(nomecasa, goalcasa, nomeospite, goalospite);

                            string partitaString = $"Nome squadra di casa: {nomecasa}, Goal Squadra di casa: {goalcasa} - Nome squadra ospite: {nomeospite}, Goal Squadra ospite: {goalospite}";

                            Partite.Add(partita);
                            lBPartite.Items.Add(partitaString);
                        }
                    }
                }
            }
        }
    }
    }

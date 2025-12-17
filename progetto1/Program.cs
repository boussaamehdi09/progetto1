
namespace Resident_Evil_progetto
{
    internal class Program
    {
        
        // Mostra lo status del giocatore
        static void MostraStatus(string nome, int puntiVita, int forzaAttacco, double probFuga, int indiceMappaCorrente, string[] mappa, bool bonusAdrenalina)
        {
            Random generatoreCasuale = new Random();
            bool statoAdrenalina = bonusAdrenalina;
            Console.WriteLine("\n======================================");
            Console.WriteLine("xxxxxxxxx STATUS SOPRAVVIVENTE xxxxxxxxx");
            Console.WriteLine("======================================");
            Console.WriteLine($"Personaggio: {nome}");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Punti Vita: {puntiVita}");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Danno Base: {forzaAttacco}");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Probabilità Fuga/Schivata: {probFuga}(%)");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Bonus Velocità (Adrenalina): {statoAdrenalina}");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Posizione: {indiceMappaCorrente + 1} su {mappa.Length} ({mappa[indiceMappaCorrente]})");
            Console.WriteLine("--------------------------------------");
        }


        static int TiraDadi(int indiceMappaCorrente, int lunghezzaMappa, bool bonusAdrenalina)
        {
            Random generatoreCasuale = new Random();
            // Dado 
            int tiro = generatoreCasuale.Next(1, 4);
            int bonus = 0;
            // bonus Adrenalina/velocità scelto da me ( se ti capita il bonus avanzi 2 caselle )
            if (bonusAdrenalina == true)
            {
                bonus = 2;
                Console.WriteLine("L'adrenalina ti dà +2 al tiro!");
            }

            int avanzamento = tiro + bonus;
            Console.WriteLine($"Hai tirato: {tiro} (+{bonus} bonus). Avanzi di {avanzamento} caselle.");
            // indice mappa nuovo
            indiceMappaCorrente = indiceMappaCorrente + avanzamento;

            if (indiceMappaCorrente >= lunghezzaMappa - 1)
            {
                indiceMappaCorrente = lunghezzaMappa - 1;
            }

            Console.WriteLine($"Ti sposti alla posizione {indiceMappaCorrente + 1} su {lunghezzaMappa}.");
            return indiceMappaCorrente;
        }



        static void Combattimento(ref int puntiVita, ref int forzaAttacco, double probFuga)
        {
            Random generatoreCasuale = new Random();
            // Nemici : Zombie, Licker, Cerberus
            string[] nemici = { "Zombie", "Licker", "Cerberus" };
            string nomeNemico = nemici[generatoreCasuale.Next(0, nemici.Length)];

            int vitaMostro = generatoreCasuale.Next(5, 12);
            int dannoNemico = generatoreCasuale.Next(2, 6);

            Console.WriteLine($" Appare un {nomeNemico} con {vitaMostro} PVita e {dannoNemico} Danno.");

            // prova di fuga
            if (generatoreCasuale.NextDouble() < probFuga)
            {
                Console.WriteLine($" Sei riuscito a eludere il {nomeNemico} e risparmiare risorse!");

            }
            // attacco personaggio
            while (puntiVita > 0 && vitaMostro > 0)
            {

                int tiroGiocatore = generatoreCasuale.Next(1, 3);
                int dannoTotale = tiroGiocatore + forzaAttacco;
                vitaMostro = vitaMostro - dannoTotale;


                Console.WriteLine($" Tu spari Danno: {dannoTotale}. PVita {nomeNemico} rimanenti: {vitaMostro}");
                // attacco nemico
                if (vitaMostro > 0)
                {



                    if (generatoreCasuale.NextDouble() < probFuga / 2)
                    {
                        Console.WriteLine("Hai schivato l'attacco");
                    }
                    else
                    {
                        puntiVita = puntiVita - dannoNemico;

                        Console.WriteLine($" {nomeNemico} ti colpisce, PVita rimanenti: {puntiVita}");
                    }
                }
            }

            if (puntiVita > 0)
            {
                Console.WriteLine($"Hai sconfitto il {nomeNemico}");

                if (generatoreCasuale.Next(0, 3) == 0)
                {
                    forzaAttacco = forzaAttacco + 1;
                    Console.WriteLine("Hai trovato un potenziamento arma.");
                }
            }
            else
            {
                Console.WriteLine($"Sei stato sopraffatto dal {nomeNemico}!");
            }
        }

        static void Main()
        {
            Random generatoreCasuale = new Random();
            // Array delle 20 caselle della mappa 
            string[] mappa = {
            "R.P.D. Ingresso", "Ufficio S.T.A.R.S.", "Corridoio Ovest", "Stanza Sicura (Ovest)",
            "Canile", "Cella Detenzione", "Fogne Livello Sup.", "Magazzino Esterno",
            "Giardino Botanico", "Serra", "Torre Orologio", "Linea Metropolitana",
            "Tunnel Inondati", "Laboratorio B2 (Ingresso)", "Stanza Dati", "Sala Contenimento",
            "Passaggio di Controllo", "Zona Caldaie", "Laboratorio NEST (Base)",
            "Fuga Finale"};// obbiettivo finale è arrivare a fuga finale

            // indice
            int puntiVita = 10;
            int forzaAttacco = 2;
            double probFuga = 0.1;
            int indiceMappaCorrente = 0;
            bool terminaGioco = false;
            bool bonusAdrenalina = false;
            string inputSceltaPersonaggio = "";
            string nomePersonaggio = "Sopravvissuto";
            // descrizione gioco
            Console.WriteLine("\n======================================");
            Console.WriteLine("************ Raccoon City  ***********");
            Console.WriteLine("======================================");
            Console.WriteLine("Il tuo obiettivo è raggiungere la Fuga Finale.");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Ogni casella che visiterai contiene un nemico!");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Totale Caselle: {mappa.Length}");
            Console.WriteLine("--------------------------------------");

            // Scelta del personaggio
            Console.WriteLine("\n======================================");
            Console.WriteLine("Scegli il personaggio: ");
            Console.WriteLine("======================================");
            Console.WriteLine(" 1) Leon S. Kennedy ");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine(" 2) Claire Redfield ");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine(" 3) Jill Valentine");
            Console.WriteLine("--------------------------------------");
            inputSceltaPersonaggio = Console.ReadLine();

            if (inputSceltaPersonaggio == "1")
            {
                
                puntiVita = puntiVita + 5;
                
                nomePersonaggio = "Leon S. Kennedy";
                Console.WriteLine("--------------------------------------");
            }
            else if (inputSceltaPersonaggio == "2")
            {
                Console.WriteLine("--------------------------------------");
                probFuga = probFuga + 0.15;
                Console.WriteLine("--------------------------------------");
                nomePersonaggio = "Claire Redfield";
                Console.WriteLine("--------------------------------------");
            }
            else if (inputSceltaPersonaggio == "3")
            {
                Console.WriteLine("--------------------------------------");
                forzaAttacco = forzaAttacco + 2;
                Console.WriteLine("--------------------------------------");
                nomePersonaggio = "Jill Valentine";
                Console.WriteLine("--------------------------------------");
            }
            else
            {
                nomePersonaggio = "Sopravvissuto Sconosciuto";
            }
            // output scelta giocatore 
            Console.WriteLine("\n======================================");
            Console.WriteLine($"Hai scelto: ");
            Console.WriteLine("======================================");
            Console.WriteLine($"Hai scelto: {nomePersonaggio}. ");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Vita: {puntiVita}");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Danno: {forzaAttacco}");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($" Fuga: {probFuga}(%)");
            Console.WriteLine("--------------------------------------");

            while (terminaGioco == false)
            {
                MostraStatus(nomePersonaggio, puntiVita, forzaAttacco, probFuga, indiceMappaCorrente, mappa, bonusAdrenalina);
                // scelta del utente( avanzare , mostrare staus , uscire)
                Console.WriteLine("\n======================================");
                Console.WriteLine("Scegli un'azione: ");
                Console.WriteLine("======================================");
                Console.WriteLine(" 1) Tira dado (Avanza) ");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine(" 2) Status ");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine(" 3) Esci");
                Console.WriteLine("--------------------------------------");
                string inputAzionePrincipale = Console.ReadLine();

                if (inputAzionePrincipale == "1")
                {

                    indiceMappaCorrente = TiraDadi(indiceMappaCorrente, mappa.Length, bonusAdrenalina);
                    bonusAdrenalina = false;

                    // Controlla se il giocatore e arrivato alla fine
                    if (indiceMappaCorrente == mappa.Length - 1)
                    {
                        Console.WriteLine("\nSei fuggito prima di incontrare l'ultimo mostro");
                    }
                    else
                    {


                        //  Incontro con il Mostro
                        Console.WriteLine("\n Un nemico infetto blocca il passaggio!");

                        // Il combattimento main
                        Combattimento(ref puntiVita, ref forzaAttacco, probFuga);

                        //  bonus dopo il Combattimento
                        int eventoBonus = generatoreCasuale.Next(0, 3);

                        if (eventoBonus == 0)
                        {
                            bonusAdrenalina = true;
                            Console.WriteLine("Trovata Adrenalina! Prossimo tiro avanzerai più velocemente.");
                        }
                        else if (eventoBonus == 1)
                        {
                            int cura = generatoreCasuale.Next(2, 5);
                            puntiVita = puntiVita + cura;

                            if (puntiVita > 30)
                            {
                                puntiVita = 30;
                            }

                            Console.WriteLine($"Hai trovato una Fiala di Primo Soccorso. Recuperi {cura} PVita. Vita attuale: {puntiVita}.");
                        }
                        else
                        {
                            Console.WriteLine("Trovate solo cartucce usate.");
                        }
                    }
                }
                else if (inputAzionePrincipale == "2")
                {
                    MostraStatus(nomePersonaggio, puntiVita, forzaAttacco, probFuga, indiceMappaCorrente, mappa, bonusAdrenalina);
                }
                else if (inputAzionePrincipale == "3")
                {
                    terminaGioco = true;
                }

                // Sconfitta
                if (puntiVita <= 0)
                {
                    Console.WriteLine("\nSei stato infettato e sconfitto! Game over.");
                    terminaGioco = true;
                }

                // Vittoria
                if (indiceMappaCorrente == mappa.Length - 1)
                {
                    Console.WriteLine("SEI ARRIVATO A FUGA FINALE. HAI VINTO!!!!!!!!. BRAVO ");
                    terminaGioco = true;
                }
            }

            Console.WriteLine("GIOCO FINITO . boussaa mehdi");
        }
    }
}

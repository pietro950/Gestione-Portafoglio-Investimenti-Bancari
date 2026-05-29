using System;
using System.Collections.Generic;

namespace gestioneportafoglioinvestimenti
{
 
    /// Conto Investimenti con supporto per gestione di asset
    /// Estende ContoBancario con proprietà e metodi specifici per investimenti
   
    public class ContoInvestimenti : ContoBancario
    {
        // Dizionario 
        public Dictionary<string, decimal> Investimenti { get; set; }

        // Percentuale di commissione applicata a ogni investimento (2%)
        public const decimal CommissionePercentuale = 0.02m;

        // Rendimento percentuale fittizio per ogni asset (espressi come decimali, p.es. 0.03 = 3%)
        public static readonly Dictionary<string, decimal> RendimentoPercentuale = new Dictionary<string, decimal>
        {
            {"NASDAQ", 0.03m},
            {"S&P 500", 0.025m},
            {"FTSE 100", 0.015m},
            {"DAX 40", 0.028m},
            {"Oro", 0.01m},
            {"Argento", 0.007m},
            {"Petrolio", 0.022m},
            {"CryptoCoin", 0.08m},
            {"GlobalTech ETF", 0.035m}
        };

        /// Costruttore vuoto 
        public ContoInvestimenti()
        {
            Investimenti = new Dictionary<string, decimal>();
            TipoConto = "Conto Investimenti";
        }

        /// Costruttore con parametri
        public ContoInvestimenti(string nome, string cognome, string iban, decimal saldo)
            : base(nome, cognome, iban, saldo)
        {
            Investimenti = new Dictionary<string, decimal>();
            TipoConto = "Conto Investimenti";
        }

        /// OVERLOAD 1: Investi con asset e importo
        /// Permette di investire una somma in un asset specifico
        public void Investi(string asset, decimal importo)
        {
            if (string.IsNullOrWhiteSpace(asset))
                throw new ArgumentException("L'asset non può essere vuoto");
            
            if (importo <= 0)
                throw new ArgumentException("L'importo deve essere positivo");
            
            if (Saldo < importo)
                throw new InvalidOperationException("Saldo insufficiente per effettuare l'investimento");

            Saldo -= importo;

            if (Investimenti.ContainsKey(asset))
                Investimenti[asset] += importo;
            else
                Investimenti.Add(asset, importo);
        }

       
        /// OVERLOAD 2: Investi solo con importo totale
        /// Permette di investire una somma generica senza specificare l'asset
        
        public void Investi(decimal importo)
        {
            Investi("Investimento Generico", importo);
        }

      
        /// OVERLOAD 3: Investi con asset, importo e commissione
        /// Permette di investire una somma specificando anche la commissione
      
        public void Investi(string asset, decimal importo, decimal commissione)
        {
            if (commissione < 0 || commissione > importo)
                throw new ArgumentException("La commissione non è valida");

            if (Saldo < importo)
                throw new InvalidOperationException("Saldo insufficiente per effettuare l'investimento (compresa la commissione)");

            decimal importoNetto = importo - commissione;
            // Addebita l'intero importo (compresa la commissione) dal saldo
            Saldo -= importo;

            if (Investimenti.ContainsKey(asset))
                Investimenti[asset] += importoNetto;
            else
                Investimenti.Add(asset, importoNetto);
        }

        
        /// Override: Calcola il valore totale come somma del saldo e di tutti gli investimenti
       
        public override decimal CalcolaValoreTotale()
        {
            decimal totaleInvestimenti = 0;
            foreach (var kvp in Investimenti)
            {
                string asset = kvp.Key;
                decimal importo = kvp.Value;
                decimal rendimento = 0;
                if (RendimentoPercentuale != null && RendimentoPercentuale.TryGetValue(asset, out var r))
                    rendimento = r;

                decimal valoreAttuale = importo + (importo * rendimento);
                totaleInvestimenti += valoreAttuale;
            }
            return Saldo + totaleInvestimenti;
        }

        /// Override: Restituisce una rappresentazione stringa del conto investimenti
        public override string ToString()
        {
            string investimentiStr = "Nessuno";
            if (Investimenti.Count > 0)
            {
                investimentiStr = string.Empty;
                foreach (var kvp in Investimenti)
                {
                    string asset = kvp.Key;
                    decimal importo = kvp.Value;
                    decimal rendimento = 0;
                    if (RendimentoPercentuale != null && RendimentoPercentuale.TryGetValue(asset, out var r))
                        rendimento = r;

                    decimal valoreAttuale = importo + (importo * rendimento);
                    investimentiStr += $"{asset}: investito €{importo:F2}, rendimento +{rendimento*100:F1}% -> valore attuale €{valoreAttuale:F2}; ";
                }
            }

            return $"[INVESTIMENTI] {Nome} {Cognome} - IBAN: {IBAN} - Saldo: €{Saldo:F2} - " +
                   $"Investimenti: {investimentiStr} - Valore Totale: €{CalcolaValoreTotale():F2}";
        }
    }
}

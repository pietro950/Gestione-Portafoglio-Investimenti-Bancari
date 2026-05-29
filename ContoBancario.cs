using System;
using System.Collections.Generic;

namespace gestioneportafoglioinvestimenti
{
    /// Classe base che rappresenta un conto bancario generico
    public class ContoBancario
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string IBAN { get; set; }
        public decimal Saldo { get; set; }
        
        public string TipoConto { get; set; }

        /// Costruttore 
        public ContoBancario()
        {
            TipoConto = "Conto Standard";
        }

        /// Costruttore con parametri
        public ContoBancario(string nome, string cognome, string iban, decimal saldo)
        {
            Nome = nome;
            Cognome = cognome;
            IBAN = iban;
            Saldo = saldo;
            TipoConto = "Conto Standard";
        }

        /// Deposita denaro nel conto
        public void Deposita(decimal importo)
        {
            if (importo <= 0)
                throw new ArgumentException("L'importo deve essere positivo");
            
            Saldo += importo;
        }

        /// Preleva denaro dal conto (virtuale per permettere override)
        public virtual void Preleva(decimal importo)
        {
            if (importo <= 0)
                throw new ArgumentException("L'importo deve essere positivo");
            
            if (Saldo < importo)
                throw new InvalidOperationException("Saldo insufficiente");
            
            Saldo -= importo;
        }

        /// Calcola il valore totale del conto (virtuale per permettere override)
        public virtual decimal CalcolaValoreTotale()
        {
            return Saldo;
        }

        /// Restituisce una rappresentazione stringa del conto
        public override string ToString()
        {
            return $"{Nome} {Cognome} - IBAN: {IBAN} - Saldo: €{Saldo:F2} - Valore Totale: €{CalcolaValoreTotale():F2}";
        }
    }
}

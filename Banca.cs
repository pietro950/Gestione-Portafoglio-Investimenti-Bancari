using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace gestioneportafoglioinvestimenti
{
    /// <summary>
    /// Classe contenitore che gestisce una collezione di conti bancari
    /// Fornisce metodi per CRUD e persistenza in JSON
    /// </summary>
    public class Banca
    {
        private List<ContoBancario> conti;

        /// <summary>
        /// Costruttore
        /// </summary>
        public Banca()
        {
            conti = new List<ContoBancario>();
        }

        /// <summary>
        /// Aggiunge un nuovo conto alla banca
        /// </summary>
        public void AggiungiConto(ContoBancario c)
        {
            if (c == null)
                throw new ArgumentNullException(nameof(c));

            // Verifica che l'IBAN non sia duplicato
            if (conti.Any(conto => conto.IBAN == c.IBAN))
                throw new InvalidOperationException($"Un conto con IBAN {c.IBAN} esiste già");

            conti.Add(c);
        }

        /// <summary>
        /// Rimuove un conto dalla banca dato l'IBAN
        /// </summary>
        public bool RimuoviConto(string iban)
        {
            if (string.IsNullOrWhiteSpace(iban))
                throw new ArgumentException("L'IBAN non può essere vuoto");

            var conto = conti.FirstOrDefault(c => c.IBAN == iban);
            if (conto != null)
            {
                conti.Remove(conto);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Ricerca un conto dato l'IBAN
        /// </summary>
        public ContoBancario CercaConto(string iban)
        {
            if (string.IsNullOrWhiteSpace(iban))
                throw new ArgumentException("L'IBAN non può essere vuoto");

            return conti.FirstOrDefault(c => c.IBAN == iban);
        }

        /// <summary>
        /// Restituisce la lista di tutti i conti
        /// </summary>
        public List<ContoBancario> GetConti()
        {
            return new List<ContoBancario>(conti);
        }

        /// <summary>
        /// Salva l'intera lista dei conti in un file JSON
        /// Supporta il polimorfismo tramite la proprietà TipoConto
        /// </summary>
        public void Salva(string path)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                string json = JsonSerializer.Serialize(conti, options);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Errore durante il salvataggio dei dati: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Carica la lista dei conti da un file JSON
        /// Ricrea gli oggetti corretti basandosi su TipoConto
        /// </summary>
        public void Carica(string path)
        {
            try
            {
                if (!File.Exists(path))
                    throw new FileNotFoundException($"File non trovato: {path}");

                string json = File.ReadAllText(path);
                conti.Clear();

                // Prima deserializziamo come oggetti generici
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    var root = doc.RootElement;
                    if (root.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var element in root.EnumerateArray())
                        {
                            ContoBancario conto = DeserializzaConto(element, options);
                            if (conto != null)
                                conti.Add(conto);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Errore durante il caricamento dei dati: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Metodo ausiliario per deserializzare il tipo corretto di conto
        /// </summary>
        private ContoBancario DeserializzaConto(JsonElement element, JsonSerializerOptions options)
        {
            string tipoConto = element.GetProperty("tipoConto").GetString();

            switch (tipoConto)
            {
                case "Conto Investimenti":
                    return JsonSerializer.Deserialize<ContoInvestimenti>(element.GetRawText(), options);

                case "Conto Premium":
                    return JsonSerializer.Deserialize<ContoPremium>(element.GetRawText(), options);

                case "Conto Standard":
                default:
                    return JsonSerializer.Deserialize<ContoBancario>(element.GetRawText(), options);
            }
        }
    }
}

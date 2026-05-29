using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace gestioneportafoglioinvestimenti
{
    public partial class Form1 : Form
    {
        private Banca banca;
        private const string NOMEFILE_JSON = "portafoglio.json";

        public Form1()
        {
            InitializeComponent();
            banca = new Banca();
            AggiornaGriglia();
        }

        /// <summary>
        /// Aggiorna la DataGridView con i dati attuali della banca
        /// </summary>
        private void AggiornaGriglia()
        {
            try
            {
                dataGridViewConti.DataSource = null;
                List<ContoBancario> conti = banca.GetConti();

                if (conti.Count == 0)
                {
                    dataGridViewConti.Rows.Clear();
                    labelStatus.Text = "Nessun conto disponibile";
                    return;
                }

                // Creiamo una lista di oggetti per visualizzare le informazioni
                var displayData = new List<dynamic>();
                foreach (var conto in conti)
                {
                    displayData.Add(new
                    {
                        Nome = conto.Nome,
                        Cognome = conto.Cognome,
                        IBAN = conto.IBAN,
                        Saldo = $"€{conto.Saldo:F2}",
                        Tipo = conto.TipoConto,
                        ValoreTotale = $"€{conto.CalcolaValoreTotale():F2}"
                    });
                }

                dataGridViewConti.DataSource = displayData;
                labelStatus.Text = $"Conti caricati: {conti.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore nell'aggiornamento della griglia: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Ottiene il conto selezionato nella griglia
        /// </summary>
        private ContoBancario OttieniContoSelezionato()
        {
            if (dataGridViewConti.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleziona un conto dalla griglia", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            int rowIndex = dataGridViewConti.SelectedRows[0].Index;
            List<ContoBancario> conti = banca.GetConti();

            if (rowIndex < conti.Count)
                return conti[rowIndex];

            return null;
        }

        private void ButtonCreaConto_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(textBoxNome.Text))
                {
                    MessageBox.Show("Inserisci il nome", "Errore di Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxCognome.Text))
                {
                    MessageBox.Show("Inserisci il cognome", "Errore di Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxIBAN.Text))
                {
                    MessageBox.Show("Inserisci l'IBAN", "Errore di Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(textBoxSaldo.Text, out decimal saldo) || saldo < 0)
                {
                    MessageBox.Show("Inserisci un saldo valido (numero positivo)", "Errore di Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nome = textBoxNome.Text.Trim();
                string cognome = textBoxCognome.Text.Trim();
                string iban = textBoxIBAN.Text.Trim();
                string tipoConto = comboBoxTipoConto.SelectedItem.ToString();

                ContoBancario conto;

                if (tipoConto == "Conto Investimenti")
                    conto = new ContoInvestimenti(nome, cognome, iban, saldo);
                else if (tipoConto == "Conto Premium")
                    conto = new ContoPremium(nome, cognome, iban, saldo, 5000);
                else
                    conto = new ContoBancario(nome, cognome, iban, saldo);

                banca.AggiungiConto(conto);
                AggiornaGriglia();

                // Pulisci i campi
                textBoxNome.Clear();
                textBoxCognome.Clear();
                textBoxIBAN.Clear();
                textBoxSaldo.Clear();
                comboBoxTipoConto.SelectedIndex = 0;

                labelStatus.Text = $"Conto creato per {nome} {cognome}";
                MessageBox.Show("Conto creato con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonDeposita_Click(object sender, EventArgs e)
        {
            try
            {
                ContoBancario conto = OttieniContoSelezionato();
                if (conto == null)
                    return;

                if (!decimal.TryParse(textBoxImporto.Text, out decimal importo) || importo <= 0)
                {
                    MessageBox.Show("Inserisci un importo valido (numero positivo)", "Errore di Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conto.Deposita(importo);
                AggiornaGriglia();
                textBoxImporto.Clear();

                labelStatus.Text = $"Deposito di €{importo:F2} effettuato per {conto.Nome} {conto.Cognome}";
                MessageBox.Show($"Deposito di €{importo:F2} effettuato con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonPreleva_Click(object sender, EventArgs e)
        {
            try
            {
                ContoBancario conto = OttieniContoSelezionato();
                if (conto == null)
                    return;

                if (!decimal.TryParse(textBoxImporto.Text, out decimal importo) || importo <= 0)
                {
                    MessageBox.Show("Inserisci un importo valido (numero positivo)", "Errore di Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conto.Preleva(importo);
                AggiornaGriglia();
                textBoxImporto.Clear();

                labelStatus.Text = $"Prelievo di €{importo:F2} effettuato per {conto.Nome} {conto.Cognome}";
                MessageBox.Show($"Prelievo di €{importo:F2} effettuato con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonInvesti_Click(object sender, EventArgs e)
        {
            try
            {
                ContoBancario conto = OttieniContoSelezionato();
                if (conto == null)
                    return;

                if (!(conto is ContoInvestimenti contoInv))
                {
                    MessageBox.Show("Solo i conti Investimenti supportano questa operazione", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Apri una finestra di dialogo per ottenere i dettagli dell'investimento
                FormInvestimento formInvestimento = new FormInvestimento();
                if (formInvestimento.ShowDialog() == DialogResult.OK)
                {
                    string asset = formInvestimento.Asset;
                    decimal importo = formInvestimento.Importo;

                    // Commissione fissa del 2% sull'importo
                    decimal commissione = importo * ContoInvestimenti.CommissionePercentuale;

                    contoInv.Investi(asset, importo, commissione);

                    AggiornaGriglia();
                    labelStatus.Text = $"Investimento effettuato: {asset} - €{importo:F2} (commissione €{commissione:F2})";
                    MessageBox.Show("Investimento effettuato con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonValoreTotale_Click(object sender, EventArgs e)
        {
            try
            {
                ContoBancario conto = OttieniContoSelezionato();
                if (conto == null)
                    return;

                decimal valoreTotale = conto.CalcolaValoreTotale();
                string tipoConto = conto.GetType().Name;

                string messaggio = $"Conto: {conto.Nome} {conto.Cognome}\n" +
                                   $"Tipo: {tipoConto}\n" +
                                   $"Saldo: €{conto.Saldo:F2}\n" +
                                   $"Valore Totale: €{valoreTotale:F2}";

                if (conto is ContoInvestimenti contoInv)
                {
                    messaggio += "\n\nDettagli Investimenti:\n";
                    if (contoInv.Investimenti.Count == 0)
                        messaggio += "Nessun investimento";
                    else
                    {
                        foreach (var kvp in contoInv.Investimenti)
                        {
                            string asset = kvp.Key;
                            decimal investito = kvp.Value;
                            decimal rendimento = 0;
                            if (ContoInvestimenti.RendimentoPercentuale != null && ContoInvestimenti.RendimentoPercentuale.TryGetValue(asset, out var r))
                                rendimento = r;
                            decimal valoreAttuale = investito + (investito * rendimento);
                            messaggio += $"  {asset}: investito €{investito:F2}, rendimento +{rendimento*100:F1}% -> valore attuale €{valoreAttuale:F2}\n";
                        }
                    }
                }
                else if (conto is ContoPremium contoPrem)
                {
                    messaggio += $"\nFido Disponibile: €{contoPrem.FidoDisponibile:F2}";
                }

                MessageBox.Show(messaggio, "Valore Totale", MessageBoxButtons.OK, MessageBoxIcon.Information);
                labelStatus.Text = $"Valore totale: €{valoreTotale:F2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonRimuoviConto_Click(object sender, EventArgs e)
        {
            try
            {
                ContoBancario conto = OttieniContoSelezionato();
                if (conto == null)
                    return;

                DialogResult result = MessageBox.Show(
                    $"Sei sicuro di voler eliminare il conto di {conto.Nome} {conto.Cognome}?",
                    "Conferma Eliminazione",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    banca.RimuoviConto(conto.IBAN);
                    AggiornaGriglia();
                    labelStatus.Text = $"Conto eliminato";
                    MessageBox.Show("Conto eliminato con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonSalvaDati_Click(object sender, EventArgs e)
        {
            try
            {
                banca.Salva(NOMEFILE_JSON);
                labelStatus.Text = $"Dati salvati in {NOMEFILE_JSON}";
                MessageBox.Show($"Dati salvati con successo in {NOMEFILE_JSON}!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore nel salvataggio: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCaricaDati_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(NOMEFILE_JSON))
                {
                    MessageBox.Show($"File {NOMEFILE_JSON} non trovato", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                banca.Carica(NOMEFILE_JSON);
                AggiornaGriglia();
                labelStatus.Text = $"Dati caricati da {NOMEFILE_JSON}";
                MessageBox.Show($"Dati caricati con successo da {NOMEFILE_JSON}!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore nel caricamento: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridViewConti_SelectionChanged(object sender, EventArgs e)
        {
            // Questo evento si attiva quando l'utente seleziona una riga nella griglia
            // Può essere usato per abilitare/disabilitare pulsanti in base al tipo di conto
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}


using AKCS_LangUpdate.DataContext;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AKCS_LangUpdate
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            listBox3.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Call the stored procedure and get the list of results
                List<P_TBL_STR_RESOURCE_GETALL_BYTYPEResult> LangList = DAL.P_TBL_STR_RESOURCE_GETALL_BYTYPE(null);

                // Clear the existing items in the ListBox
                listBox1.Items.Clear();

                // Populate the ListBox with the RESID values from the results
                foreach (P_TBL_STR_RESOURCE_GETALL_BYTYPEResult langs in LangList)
                {
                    listBox1.Items.Add(langs.RESID.ToString());
                }
                button2.Enabled = true;
                textBox1.Enabled = true;
                textBox2.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Törölje a listBox2-ben lévő előző elemeket
            listBox2.Items.Clear();

            // Ellenőrizze, hogy van-e kiválasztott elem a listBox1-ben
            if (listBox1.SelectedIndex != -1)
            {
                // Az aktuálisan kiválasztott elem (azaz a RESID)
                string selectedResId = listBox1.SelectedItem.ToString();
                string selectedLang = listBox3.SelectedItem.ToString();


                // Hívja meg a tárolt eljárást a kiválasztott RESID alapján
                List<P_TBL_STR_RESOURCE_GETResult> records = CallStoredProcAndGetRecords(selectedResId);

                // Ellenőrizze, hogy van-e eredmény a tárolt eljárástól
                if (records != null && records.Count > 0)
                {
                    // Adja hozzá az eredményeket listBox2-hez
                    foreach (P_TBL_STR_RESOURCE_GETResult record in records)
                    {
                        // Használja a Reflection-t a kiválasztott nyelvhez tartozó property lekérdezéséhez
                        var property = typeof(P_TBL_STR_RESOURCE_GETResult).GetProperty(selectedLang);
                        if (property != null)
                        {
                            var value = property.GetValue(record, null);
                            listBox2.Items.Add(value.ToString());
                            textBox1.Text = value.ToString();
                        }
                        else
                        {
                            listBox2.Items.Add("Nincs találat a kiválasztott nyelvhez.");
                        }
                    }
                }
                else
                {
                    listBox2.Items.Add("Nincs találat a kiválasztott RESID-hez.");
                }
            }
        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Törölje a listBox2-ben lévő előző elemeket
            listBox2.Items.Clear();

            if (listBox1.SelectedIndex != -1)
            {
                // Az aktuálisan kiválasztott elem (azaz a RESID)
                string selectedResId = listBox1.SelectedItem.ToString();
                string selectedLang = listBox3.SelectedItem.ToString();

                // Hívja meg a tárolt eljárást a kiválasztott RESID alapján
                List<P_TBL_STR_RESOURCE_GETResult> records = CallStoredProcAndGetRecords(selectedResId);

                // Ellenőrizze, hogy van-e eredmény a tárolt eljárástól
                if (records != null && records.Count > 0)
                {
                    // Adja hozzá az eredményeket listBox2-hez
                    foreach (P_TBL_STR_RESOURCE_GETResult record in records)
                    {
                        // Használja a Reflection-t a kiválasztott nyelvhez tartozó property lekérdezéséhez
                        var property = typeof(P_TBL_STR_RESOURCE_GETResult).GetProperty(selectedLang);
                        if (property != null)
                        {
                            var value = property.GetValue(record, null);
                            listBox2.Items.Add(value.ToString());
                            textBox1.Text = value.ToString();
                        }
                        else
                        {
                            listBox2.Items.Add("Nincs találat a kiválasztott nyelvhez.");
                        }
                    }
                }
                else
                {
                    listBox2.Items.Add("Nincs találat a kiválasztott RESID-hez.");
                }
            }
        }


        private List<P_TBL_STR_RESOURCE_GETResult> CallStoredProcAndGetRecords(string selectedResId)
        {
            try
            {
                // Hívja meg a tárolt eljárást a kiválasztott RESID-vel
                List<P_TBL_STR_RESOURCE_GETResult> records = DAL.P_TBL_STR_RESOURCE_GET(selectedResId, null);

                return records;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt a tárolt eljárás hívása közben: " + ex.Message);
                return null;
            }
        }

        private void SaveChangesToDatabase(string selectedResId, string newValue, string selectedLang)
        {
            try
            {
                // Hozzon létre egy SQL kapcsolatot adatai alapján.
                using (SqlConnection connection = new SqlConnection(DAL.ConnectionString))
                {
                    connection.Open();

                    // Hozzon létre egy SQL parancsot az adatok frissítéséhez.
                    string updateQuery = "UPDATE STR_RESOURCE SET " + selectedLang + " = @newValue WHERE RESID = @selectedResId";
                    using (SqlCommand command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@newValue", newValue);
                        command.Parameters.AddWithValue("@selectedResId", selectedResId);
                        // Futtassa az SQL parancsot a frissítéshez.
                        command.ExecuteNonQuery();
                    }
                }

                textBox2.Text = "";
                textBox1.Text= newValue;
                MessageBox.Show("Adatok sikeresen mentve az adatbázisba.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt az adatok mentésekor: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedIndex != -1)
            {
                string selectedResId = listBox1.SelectedItem.ToString();
                string newValue = textBox2.Text;
                string selectedLang = listBox3.SelectedItem.ToString();

                // Mentse el a változtatásokat az adatbázisba
                SaveChangesToDatabase(selectedResId, newValue, selectedLang);

                // Frissítse a listBox2 kijelölt elemét az új értékkel
                listBox2.Items[listBox2.SelectedIndex] = newValue;
            }
        }
    }
}

using MuzikalenMagazinProekt.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MuzikalenMagazinProekt
{
    public partial class MainForm : Form
    {
        string CurrentUserRole;
        public MainForm(string role)
        {
            InitializeComponent();
            CurrentUserRole = role;

            LoadInstruments();
        }

        private void MainFrom_Load(object sender, EventArgs e)
        {

        }
        private void LoadInstruments()
        {
            try
            {
                using (var db = new MusicStoreDbContext())
                {
                    var data = db.Instruments
                        .Include(i => i.InstrumentType)
                        .Select(i => new
                        {
                            i.Id,
                            i.Name,
                            i.Price,
                            i.Quantity,
                            Type = i.InstrumentType.NameType
                        })
                        .ToList();

                    dataGridView1.DataSource = data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
                if (CurrentUserRole.ToLower() != "admin")
                {
                    MessageBox.Show("Нямате права за достъп!", "Достъп отказан",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                InstrumentsControlForm form = new InstrumentsControlForm();
                form.Show();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            try
            {
                LoadInstruments();
                MessageBox.Show("Инструментите бяха презаредени успешно!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при презареждане: " + ex.Message, "Грешка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

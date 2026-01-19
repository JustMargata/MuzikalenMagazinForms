using MuzikalenMagazinProekt.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MuzikalenMagazinProekt
{
    public partial class InstrumentsControlForm : Form
    {
        public InstrumentsControlForm()
        {
            InitializeComponent();
            LoadTypes();
            LoadInstruments();
        }
        private void LoadTypes()
        {
            using (var db = new MusicStoreDbContext())
            {
                cmbTypes.DataSource = db.InstrumentTypes.ToList();
                cmbTypes.DisplayMember = "NameType";
                cmbTypes.ValueMember = "Id";
            }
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
                            Type = i.InstrumentType != null ? i.InstrumentType.NameType : "Без тип"
                        })
                        .ToList();

                    dataGridView1.DataSource = data;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на инструментите: " + ex.Message);
            }
        }
        private void ClearFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            cmbTypes.SelectedIndex = 0;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CheckFields())
            {
                return;
            }
            try
            {
                using (var db = new MusicStoreDbContext())
                {
                    Instrument instrument = new Instrument
                    {
                        Name = txtName.Text,
                        Price = decimal.Parse(txtPrice.Text),
                        Quantity = int.Parse(txtQuantity.Text),
                        InstrumentTypeId = (int)cmbTypes.SelectedValue
                    };

                    db.Instruments.Add(instrument);
                    db.SaveChanges();
                }

                LoadInstruments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtId.Text) || !int.TryParse(txtId.Text, out _))
            {
                MessageBox.Show("Моля въведете валидно ID!");
                return;
            }
            int id = int.Parse(txtId.Text);

            using (var db = new MusicStoreDbContext())
            {
                var instrument = db.Instruments.Find(id);

                if (instrument == null)
                {
                    MessageBox.Show("Няма такъв инструмент!");
                    return;
                }

                txtName.Text = instrument.Name;
                txtPrice.Text = instrument.Price.ToString();
                txtQuantity.Text = instrument.Quantity.ToString();
                cmbTypes.SelectedValue = instrument.InstrumentTypeId;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!CheckFields())
            {
                return;
            }

            try
            {
                int id = int.Parse(txtId.Text);

                using (var db = new MusicStoreDbContext())
                {
                    var instrument = db.Instruments.Find(id);

                    if (instrument == null)
                    {
                        MessageBox.Show("Няма такъв запис!");
                        return;
                    }

                    instrument.Name = txtName.Text;
                    instrument.Price = decimal.Parse(txtPrice.Text);
                    instrument.Quantity = int.Parse(txtQuantity.Text);
                    instrument.InstrumentTypeId = (int)cmbTypes.SelectedValue;

                    db.SaveChanges();
                }

                LoadInstruments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!CheckFields())
            {
                return;
            }

            try
            {
                int id = int.Parse(txtId.Text);

                using (var db = new MusicStoreDbContext())
                {
                    var instrument = db.Instruments.Find(id);

                    if (instrument == null)
                    {
                        MessageBox.Show("Няма такъв запис!");
                        return;
                    }

                    db.Instruments.Remove(instrument);
                    db.SaveChanges();
                }

                LoadInstruments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private bool CheckFields()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Името е задължително!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Цената е задължителна!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Цената трябва да не е празна или да е число > 0", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Количество е задължително!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Количество трябва да не е празно или да е по-голямо от 0!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            if (cmbTypes.SelectedIndex < 0)
            {
                MessageBox.Show("Моля изберете тип инструмент!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTypes.Focus();
                return false;
            }

            return true;
        }
    }
}

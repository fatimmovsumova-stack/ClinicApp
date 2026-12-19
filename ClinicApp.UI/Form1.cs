using System;
using System.Windows.Forms;
using ClinicApp.Data;

namespace ClinicApp.UI
{
    public partial class Form1 : Form
    {
        private readonly IDoctorRepository _repository;
        private int? _selectedDoctorId = null;

        public Form1()
        {
            InitializeComponent();

            string connectionString = @"Server=localhost;Database=ClinicDB;Trusted_Connection=True;TrustServerCertificate=True;";
            _repository = new DoctorRepository(connectionString);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSpecialties();
            LoadDoctors();
        }

        private void LoadSpecialties()
        {
            try
            {
                cmbSpecialty.DataSource = _repository.GetSpecialties();
                cmbSpecialty.DisplayMember = "Name";
                cmbSpecialty.ValueMember = "SpecialtyId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("İxtisaslar yüklənərkən xəta baş verdi:\n" + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadDoctors()
        {
            try
            {
                dgvDoctors.DataSource = null;
                dgvDoctors.DataSource = _repository.GetAll();

              
                if (dgvDoctors.Columns["DoctorId"] != null)
                    dgvDoctors.Columns["DoctorId"].Visible = false;
                if (dgvDoctors.Columns["SpecialtyId"] != null)
                    dgvDoctors.Columns["SpecialtyId"].Visible = false;

                if (dgvDoctors.Columns["FullName"] != null)
                    dgvDoctors.Columns["FullName"].HeaderText = "Ad, Soyad";
                if (dgvDoctors.Columns["Fee"] != null)
                    dgvDoctors.Columns["Fee"].HeaderText = "Qonorar (AZN)";
                if (dgvDoctors.Columns["Experience"] != null)
                    dgvDoctors.Columns["Experience"].HeaderText = "Təcrübə (il)";
                if (dgvDoctors.Columns["SpecialtyName"] != null)
                    dgvDoctors.Columns["SpecialtyName"].HeaderText = "İxtisas";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Həkimlər yüklənərkən xəta baş verdi:\n" + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool ValidateInputs(out decimal fee, out int experience)
        {
            fee = 0;
            experience = 0;

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtFee.Text) ||
                string.IsNullOrWhiteSpace(txtExperience.Text))
            {
                MessageBox.Show("Zəhmət olmasa bütün sahələri doldurun.",
                    "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtFee.Text.Trim(), out fee))
            {
                MessageBox.Show("Qonorar düzgün ədəd olmalıdır.",
                    "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (fee <= 0)
            {
                MessageBox.Show("Qonorar 0-dan böyük olmalıdır.",
                    "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtExperience.Text.Trim(), out experience) || experience < 0)
            {
                MessageBox.Show("Təcrübə mənfi olmayan tam ədəd olmalıdır.",
                    "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtFee.Clear();
            txtExperience.Clear();
            if (cmbSpecialty.Items.Count > 0)
                cmbSpecialty.SelectedIndex = 0;
            _selectedDoctorId = null;
            dgvDoctors.ClearSelection();
        }

        private void dgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvDoctors.Rows[e.RowIndex];
            if (row.DataBoundItem is Doctor doctor)
            {
                _selectedDoctorId = doctor.DoctorId;
                txtFullName.Text = doctor.FullName;
                txtFee.Text = doctor.Fee.ToString("0.##");
                txtExperience.Text = doctor.Experience.ToString();
                cmbSpecialty.SelectedValue = doctor.SpecialtyId;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal fee, out int experience))
                return;

            if (cmbSpecialty.SelectedValue == null)
            {
                MessageBox.Show("Zəhmət olmasa ixtisas seçin.",
                    "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var doctor = new Doctor
                {
                    FullName = txtFullName.Text.Trim(),
                    Fee = fee,
                    Experience = experience,
                    SpecialtyId = Convert.ToInt32(cmbSpecialty.SelectedValue)
                };

                _repository.Add(doctor);
                LoadDoctors();
                ClearInputs();

                MessageBox.Show("Həkim uğurla əlavə edildi.",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Əlavə etmə zamanı xəta baş verdi:\n" + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == null)
            {
                MessageBox.Show("Yeniləmək üçün siyahıdan həkim seçin.",
                    "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal fee, out int experience))
                return;

            try
            {
                var doctor = new Doctor
                {
                    DoctorId = _selectedDoctorId.Value,
                    FullName = txtFullName.Text.Trim(),
                    Fee = fee,
                    Experience = experience
                };

                _repository.Update(doctor);
                LoadDoctors();
                ClearInputs();

                MessageBox.Show("Həkimin məlumatları uğurla yeniləndi.",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yeniləmə zamanı xəta baş verdi:\n" + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == null)
            {
                MessageBox.Show("Silmək üçün siyahıdan həkim seçin.",
                    "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Seçilmiş həkimi silmək istədiyinizə əminsiniz?",
                "Təsdiq",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _repository.Delete(_selectedDoctorId.Value);
                LoadDoctors();
                ClearInputs();

                MessageBox.Show("Həkim uğurla silindi.",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silmə zamanı xəta baş verdi:\n" + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
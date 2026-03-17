using ClinicBE.DAL.Repositories;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace ClinicBE.BUS.Reports
{
    public partial class rptPrescription : DevExpress.XtraReports.UI.XtraReport
    {
        public Guid prescriptionId { get; set; }

        private readonly PrescriptionRepository _repoPrescription;

        public rptPrescription(PrescriptionRepository repoPrescription)
        {
            _repoPrescription = repoPrescription;
            InitializeComponent();
        }

        private void rptPrescription_BeforePrint(object sender, CancelEventArgs e)
        {
            var prescription = _repoPrescription.GetById(prescriptionId);
            if(prescription == null)
            {
                return;
            }
            var patient = prescription.Patient;
            var doctor = prescription.Doctor;

            lbHoVaTen.Text = patient?.FullName ?? "";
            lbNgaySinh.Text = patient?.DateOfBirth?.ToString("dd/MM/yyyy") ?? "";
            chkNam.Checked = patient?.Gender == 0;
            chkNu.Checked = patient?.Gender == 1;
            lbSoBHYT.Text = patient?.HealthInsuranceNumber ?? "";
            lbLienHe.Text = patient?.Address ?? "";
            lbChanDoan.Text = "Chẩn đoán:";
            lbLoiDan.Text = "Lời dặn:";
            lbNgayKeDon.Text = $"{prescription.CreatedOn:Ngày dd tháng MM năm yyyy}";
            lbHoTenNguoiKham.Text = doctor?.FullName ?? "";
        }
    }
}

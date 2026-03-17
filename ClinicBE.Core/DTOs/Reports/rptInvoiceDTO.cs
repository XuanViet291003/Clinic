using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicBE.Core.DTOs.Reports
{
    public class rptInvoiceDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}

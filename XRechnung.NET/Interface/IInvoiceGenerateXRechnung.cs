using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using XRechnung.NET.Model;

namespace XRechnung.NET.Interface
{
    public interface IInvoiceGenerateXRechnung
    {
        string GenerateInvoice(EInvoice invoice);
        void GenerateInvoice(EInvoice invoice, Stream output);
    }
}

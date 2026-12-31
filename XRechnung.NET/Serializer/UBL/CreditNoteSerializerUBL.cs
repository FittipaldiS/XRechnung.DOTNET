#nullable enable
using System;
using System.Collections;
using System.Reflection;
using System.Xml.Serialization;
using XRechnung.NET.Model;

namespace XRechnung.NET.Serializer.SerializerUBL
{
    /// <summary>
    /// Writes and reads a credit note (type code 381). In UBL a credit note is its own document:
    /// root element CreditNote, and a few elements are named or placed differently than in an Invoice.
    /// The same <see cref="EInvoice"/> object is used; only the XML differs (see the table in the README).
    /// </summary>
    internal static class CreditNoteSerializerUBL
    {
        /// <summary>BT-3 code of a credit note.</summary>
        internal static readonly string Code = InvoiceType.CreditNote.ToCode();

        internal static readonly XmlSerializer Instance = Create();

        private static XmlSerializer Create()
        {
            var o = new XmlAttributeOverrides();

            // Root element and namespace.
            o.Add(typeof(EInvoice), new XmlAttributes
            {
                XmlRoot = new XmlRootAttribute("CreditNote") { Namespace = UblNs.CreditNote }
            });

            // An override replaces ALL attributes of the member, so name, namespace and Order are repeated.
            // The Order values are the ones of EInvoice (see the comments there).
            Element(o, typeof(EInvoice), nameof(EInvoice.InvoiceTypeCode), "CreditNoteTypeCode", UblNs.Cbc, 6);
            Element(o, typeof(EInvoice), nameof(EInvoice.InvoiceLines), "CreditNoteLine", UblNs.Cac, 32);
            Element(o, typeof(InvoiceLine), nameof(InvoiceLine.InvoicedQuantity), "CreditedQuantity", UblNs.Cbc, 3);

            // OriginatorDocumentReference (BT-17) comes later than in an Invoice: after AdditionalDocumentReference (20).
            // 21 is free, because ProjectReference (21) does not exist in a credit note.
            Element(o, typeof(EInvoice), nameof(EInvoice.OriginatorDocumentReference), "OriginatorDocumentReference", UblNs.Cac, 21);

            // Not in a credit note: DueDate (BT-9 is PaymentMeans/PaymentDueDate) and ProjectReference (BT-11).
            Ignore(o, typeof(EInvoice), nameof(EInvoice.DueDate));
            Ignore(o, typeof(EInvoice), nameof(EInvoice.ProjectReference));

            return new XmlSerializer(typeof(EInvoice), o);
        }

        private static void Element(XmlAttributeOverrides o, Type type, string member, string name, string ns, int order)
        {
            var a = new XmlAttributes();
            a.XmlElements.Add(new XmlElementAttribute(name) { Namespace = ns, Order = order });
            o.Add(type, member, a);
        }

        private static void Ignore(XmlAttributeOverrides o, Type type, string member) =>
            o.Add(type, member, new XmlAttributes { XmlIgnore = true });

        // ------------------------------------------------------------------
        // Invoice -> credit note form (before writing) and back (after reading)
        // ------------------------------------------------------------------

        /// <summary>
        /// A copy of the invoice with the two data that live somewhere else in a credit note:
        /// the due date goes into PaymentMeans (BT-9), the project reference becomes a supporting document of type 50 (BT-11).
        /// The original is not changed.
        /// </summary>
        internal static EInvoice ToCreditNoteForm(EInvoice invoice)
        {
            var copy = ShallowCopy(invoice);

            if (invoice.DueDate != null)
            {
                for (int i = 0; i < copy.PaymentMeans.Count; i++)
                {
                    var means = ShallowCopy(copy.PaymentMeans[i]);
                    means.PaymentDueDate ??= invoice.DueDate;
                    copy.PaymentMeans[i] = means;
                }
            }

            if (invoice.ProjectReference != null)
            {
                copy.AdditionalDocumentReferences.Add(new DocumentReference
                {
                    Id = invoice.ProjectReference.Id,
                    DocumentTypeCode = "50"
                });
            }

            return copy;
        }

        /// <summary>Puts the due date and the project reference back where an EInvoice has them.</summary>
        internal static EInvoice FromCreditNoteForm(EInvoice credit)
        {
            if (credit.DueDate == null)
            {
                foreach (var means in credit.PaymentMeans)
                {
                    if (means.PaymentDueDate != null) { credit.DueDate = means.PaymentDueDate; break; }
                }
            }

            if (credit.ProjectReference == null)
            {
                var project = credit.AdditionalDocumentReferences.Find(d => d.DocumentTypeCode == "50");
                if (project != null)
                {
                    credit.ProjectReference = new ProjectReference { Id = project.Id };
                    credit.AdditionalDocumentReferences.Remove(project);
                }
            }

            return credit;
        }

        /// <summary>Copies every public property (lists item by item); the children are shared, not cloned.</summary>
        private static T ShallowCopy<T>(T source) where T : class, new()
        {
            var copy = new T();
            foreach (var p in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!p.CanRead || p.GetIndexParameters().Length > 0) continue;

                if (p.CanWrite)
                {
                    p.SetValue(copy, p.GetValue(source));
                }
                else if (p.GetValue(source) is IList from && p.GetValue(copy) is IList to)
                {
                    foreach (var item in from) to.Add(item);
                }
            }
            return copy;
        }
    }
}
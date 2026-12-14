using Newtonsoft.Json;
using System;
using System.Globalization;

namespace Birko.SuperFaktura.Request.Invoice
{
    public class Payment : Request.Payment
    {
        [JsonProperty(PropertyName = "invoice_id", NullValueHandling = NullValueHandling.Ignore)]
        public int InvoiceID { get; set; }

        // The payment's day. invoice_payments/add reads it from "created" (as the docs' example and the official PHP client send it);
        // the "date" in the docs' parameter table is ignored, and the payment is dated today.
        [JsonProperty(PropertyName = "created", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(Converters.DateConverter))]
        public DateTime Created { get; set; } = DateTime.Now;

        [JsonIgnore]
        [Obsolete("Use Created, the name SuperFaktura gives the payment's day.")]
        public DateTime Date { get => Created; set => Created = value; }

        [JsonProperty(PropertyName = "document_no", NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentNumber { get; set; }
    }
}

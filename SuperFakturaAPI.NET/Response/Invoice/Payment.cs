using Newtonsoft.Json;
using System;

namespace Birko.SuperFaktura.Response.Invoice
{
    public class Payment: Request.Invoice.Payment
    {
        [JsonProperty(PropertyName = "id", NullValueHandling = NullValueHandling.Ignore)]
        public int ID { get; internal set; }

        [JsonProperty(PropertyName = "import_payment_id", NullValueHandling = NullValueHandling.Ignore)]
        public int? ImportPaymentID { get; set; }

        [JsonProperty(PropertyName = "document_no", NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentNo { get; set; }

        [JsonProperty(PropertyName = "exchange_rate", NullValueHandling = NullValueHandling.Ignore)]
        public decimal ExchangeRate { get; set; }
        [JsonProperty(PropertyName = "country_exchange_rate", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? CountryExchangeRate { get; set; }
        // The sum paid. The inherited Amount ("amount") is not: a 5.00 payment on a 23 % VAT invoice came back as amount 0.40, vat 4.60.
        [JsonProperty(PropertyName = "income_with_vat", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? IncomeWithVAT { get; set; }
        [JsonProperty(PropertyName = "income_without_vat", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? IncomeWithoutVAT { get; set; }
        [JsonProperty(PropertyName = "income_with_vat_home", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? IncomeWithVATHome { get; set; }
        [JsonProperty(PropertyName = "income_without_vat_home", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? IncomeWithoutVATHome { get; set; }
        // Not the payment's day (that is Created): on the sandbox it matched neither the payment's day nor the day it was posted.
        [JsonProperty(PropertyName = "created_date", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(Converters.DateConverter))]
        public DateTime? CreatedDate { get; set; }

        [JsonProperty(PropertyName = "home_currency", NullValueHandling = NullValueHandling.Ignore)]
        public string HomeCurrency { get; set; }

        [JsonProperty(PropertyName = "payment_currency", NullValueHandling = NullValueHandling.Ignore)]
        public string PaymentCurrency { get; set; }

        [JsonProperty(PropertyName = "vat", NullValueHandling = NullValueHandling.Ignore)]
        public decimal VAT { get; set; }

        [JsonProperty(PropertyName = "user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserID { get; set; }

        [JsonProperty(PropertyName = "user_profile_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserProfileID { get; set; }
    }
}

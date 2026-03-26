using System;
using System.ComponentModel;
using System.Data;
using System.Web.Services;
using System.Web.Services.Protocols;
using KlasePodataka;

namespace PrezentacionaLogika
{
    [DesignerCategory("code")]
    [System.Diagnostics.DebuggerStepThrough]
    public class KucniSavetServisKlijent : SoapHttpClientProtocol
    {
        private const string NamespaceServisa = "http://kucnisavet.rs/webservis/";

        public KucniSavetServisKlijent(string urlServisa)
        {
            this.Url = urlServisa;
            this.Timeout = 3000;
        }

        [SoapDocumentMethod(NamespaceServisa + "DajAdminStatistiku", RequestNamespace = NamespaceServisa, ResponseNamespace = NamespaceServisa, Use = System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public AdminStatistikaKlasa DajAdminStatistiku()
        {
            object[] rezultat = this.Invoke("DajAdminStatistiku", new object[0]);
            return (AdminStatistikaKlasa)rezultat[0];
        }

        [SoapDocumentMethod(NamespaceServisa + "DajAdminObavestenja", RequestNamespace = NamespaceServisa, ResponseNamespace = NamespaceServisa, Use = System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public ObavestenjeKlasa[] DajAdminObavestenja()
        {
            object[] rezultat = this.Invoke("DajAdminObavestenja", new object[0]);
            return (ObavestenjeKlasa[])rezultat[0];
        }

        [SoapDocumentMethod(NamespaceServisa + "DajPoslednjeAktivnosti", RequestNamespace = NamespaceServisa, ResponseNamespace = NamespaceServisa, Use = System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public DataTable DajPoslednjeAktivnosti(int maxBroj)
        {
            object[] rezultat = this.Invoke("DajPoslednjeAktivnosti", new object[] { maxBroj });
            return (DataTable)rezultat[0];
        }
    }
}

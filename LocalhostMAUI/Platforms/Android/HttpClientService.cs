using Javax.Net.Ssl;
using Object = Java.Lang.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Android.Net;

namespace LocalhostMAUI
{
    public partial class HttpClientService
    {

        public partial HttpMessageHandler GetPlatformSpecificHttpMessageHandler()
        {
            //Func<HttpRequestMessage, X509Certificate2?, X509Chain?, SslPolicyErrors, bool>? ServerCertificateCustomValidationCallback { get; set; }

            var androidHttpHandler = new AndroidMessageHandler
            {
                ServerCertificateCustomValidationCallback = (httpRequestMessage, certificate, chain, sslPolicyErrors) =>
                {
                    if (certificate?.Issuer == "CN=localhost" || sslPolicyErrors == SslPolicyErrors.None)
                    {
                        return true;
                    }
                    return false;
                }
            };
            return androidHttpHandler;
        }

        class LocalhostAndroidMessageHandler : AndroidMessageHandler
        {
            protected override IHostnameVerifier? GetSSLHostnameVerifier(HttpsURLConnection connection) => new LocalhostHostNameVerifier();           
        }

        class LocalhostHostNameVerifier : Object, IHostnameVerifier
        {
            public bool Verify(string hostname, ISSLSession session)
            {
                if (HttpsURLConnection.DefaultHostnameVerifier.Verify(hostname, session) || hostname == "10.0.2.2")
                {
                    return true;
                }
                return false;
            }
        }
    } 
}

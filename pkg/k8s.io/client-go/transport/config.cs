/*
Copyright 2015 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.client_go;

using context = context_package;
using tls = crypto.tls_package;
using net = net_package;
using http = go.net.http_package;
using url = go.net.url_package;
using crypto;
using go.net;

partial class transport_package {

partial struct Config {
    public @string UserAgent;
    public TLSConfig TLS;
    public @string Username;
    public @string Password; /*`datapolicy:"password"`*/
    public @string BearerToken; /*`datapolicy:"token"`*/
    public @string BearerTokenFile;
    public ImpersonationConfig Impersonate;
    public bool DisableCompression;
    public http.RoundTripper Transport;
    public WrapperFunc WrapTransport;
    public ж<DialHolder> DialHolder;
    public Func<ж<http.Request>, (ж<url.URL>, error)> Proxy;
}

partial struct DialHolder {
    public Func<context.Context, @string, @string, (net.Conn, error)> Dial;
}

partial struct ImpersonationConfig {
    public @string UserName;
    public @string UID;
    public slice<@string> Groups;
    public map<@string, slice<@string>> Extra;
}

internal static bool HasCA⁔(/*this*/ ref Config c) {
    return len(c.TLS.CAData) > 0 || len(c.TLS.CAFile) > 0;
}

internal static bool HasBasicAuth⁔(/*this*/ ref Config c) {
    return len(c.Username) != 0;
}

internal static bool HasTokenAuth⁔(/*this*/ ref Config c) {
    return len(c.BearerToken) != 0 || len(c.BearerTokenFile) != 0;
}

internal static bool HasCertAuth⁔(/*this*/ ref Config c) {
    return (len(c.TLS.CertData) != 0 || len(c.TLS.CertFile) != 0) && (len(c.TLS.KeyData) != 0 || len(c.TLS.KeyFile) != 0);
}

internal static bool HasCertCallback⁔(/*this*/ ref Config c) {
    return c.TLS.GetCertHolder != nil;
}

internal static void Wrap⁔(/*this*/ ref Config c, WrapperFunc fn) {
    c.WrapTransport = Wrappers(c.WrapTransport, fn);
}

partial struct TLSConfig {
    public @string CAFile;
    public @string CertFile;
    public @string KeyFile;
    public bool ReloadTLSFiles;
    public bool ReloadCAFiles;
    public bool Insecure;
    public @string ServerName;
    public slice<byte> CAData;
    public slice<byte> CertData;
    public slice<byte> KeyData;
    public slice<@string> NextProtos;
    public ж<GetCertHolder> GetCertHolder;
}

partial struct GetCertHolder {
    public Func<(ж<tls.Certificate>, error)> GetCert;
}

} // end transport_package

/*
Copyright 2014 The Kubernetes Authors.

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

using tls = crypto.tls_package;
using errors = errors_package;
using http = global::go.net.http_package;
using clientauthentication = global::go.k8s.io.client_go.pkg.apis.clientauthentication_package;
using exec = global::go.k8s.io.client_go.plugin.pkg.client.auth.exec_package;
using metrics = global::go.k8s.io.client_go.tools.metrics_package;
using transport = global::go.k8s.io.client_go.transport_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using crypto;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.pkg.apis;
using global::go.k8s.io.client_go.plugin.pkg.client.auth;
using global::go.k8s.io.client_go.tools;
using global::go.net;

partial class rest_package {

public static (ж<http.Client>, error) HTTPClientFor(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var (transport, err) = TransportFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }
    ж<http.Client> httpClient = default;
    if (!AreEqual(transport, http.DefaultTransport) || config.Timeout > 0) {
        httpClient = Ꮡ(new http.Client(
            Transport: transport,
            Timeout: config.Timeout
        ));
    } else {
        httpClient = http.DefaultClient;
    }

    return (httpClient, default);
}

public static (ж<tls.Config>, error) TLSConfigFor(ж<Config> config) {
    var (cfg, err) = config.TransportConfig();
    if (err != nil) {
        return (default, err);
    }
    return transport.TLSConfigFor(cfg);
}

public static (http.RoundTripper, error) TransportFor(ж<Config> config) {
    var (cfg, err) = config.TransportConfig();
    if (err != nil) {
        return (default, err);
    }
    return transport.New(cfg);
}

public static (http.RoundTripper, error) HTTPWrappersForConfig(ж<Config> config, http.RoundTripper rt) {
    var (cfg, err) = config.TransportConfig();
    if (err != nil) {
        return (default, err);
    }
    return transport.HTTPWrappersForConfig(cfg, rt);
}

internal static (ж<transport.Config>, error) TransportConfig⁔(/*this*/ ж<Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    metrics.EnsureRegistered();
    var conf = Ꮡ(new transport.Config(
        UserAgent: c.UserAgent,
        Transport: c.Transport,
        WrapTransport: c.WrapTransport,
        DisableCompression: c.DisableCompression,
        TLS: new transport.TLSConfig(
            Insecure: c.Insecure,
            ServerName: c.ServerName,
            CAFile: c.CAFile,
            CAData: c.CAData,
            CertFile: c.CertFile,
            CertData: c.CertData,
            KeyFile: c.KeyFile,
            KeyData: c.KeyData,
            NextProtos: c.NextProtos
        ),
        Username: c.Username,
        Password: c.Password,
        BearerToken: c.BearerToken,
        BearerTokenFile: c.BearerTokenFile,
        Impersonate: new transport.ImpersonationConfig(
            UserName: c.Impersonate.UserName,
            UID: c.Impersonate.UID,
            Groups: c.Impersonate.Groups,
            Extra: c.Impersonate.Extra
        ),
        Proxy: c.Proxy
    ));

    if (c.Dial != nil) {
        conf.DialHolder = Ꮡ(new transport.DialHolder(Dial: c.Dial));
    }

    if (c.ExecProvider != nil && c.AuthProvider != nil) {
        return (default, errors.New("execProvider and authProvider cannot be used in combination"));
    }

    if (c.ExecProvider != nil) {
        ж<clientauthentication.Cluster> cluster = default;
        if (c.ExecProvider.ProvideClusterInfo) {
            error errΔ1 = default;
            (cluster, errΔ1) = ConfigToExecCluster(Ꮡc);
            if (errΔ1 != nil) {
                return (default, errΔ1);
            }
        }
        var (provider, err) = exec.GetAuthenticator(c.ExecProvider, cluster);
        if (err != nil) {
            return (default, err);
        }
        {
            var errΔ1 = provider.UpdateTransportConfig(conf); if (errΔ1 != nil) {
                return (default, errΔ1);
            }
        }
    }
    if (c.AuthProvider != nil) {
        var (provider, err) = GetAuthProvider(c.Host, c.AuthProvider, c.AuthConfigPersister);
        if (err != nil) {
            return (default, err);
        }
        conf.Wrap(new transport.WrapperFunc(provider.WrapTransport));
    }
    return (conf, default);
}

internal static void Wrap⁔(/*this*/ ref Config c, transport.WrapperFunc fn) {
    c.WrapTransport = transport.Wrappers(c.WrapTransport, fn);
}

} // end rest_package

/*
Copyright 2020 The Kubernetes Authors.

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

using fmt = fmt_package;
using http = global::go.net.http_package;
using url = global::go.net.url_package;
using clientauthenticationapi = global::go.k8s.io.client_go.pkg.apis.clientauthentication_package;
using clientauthentication = global::go.k8s.io.client_go.pkg.apis.clientauthentication_package;
using global::go.net;
using io = io_package;

partial class rest_package {

public static partial (ж<clientauthenticationapi.Cluster>, error) ConfigToExecCluster(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var (caData, err) = dataFromSliceOrFile(config.CAData, config.CAFile);
    if (err != nil) {
        return (default, fmt.Errorf("failed to load CA bundle for execProvider: %v"u8, err));
    }

    ref var proxyURL = ref heap(new @string(), out var ᏑproxyURL);
    if (config.Proxy != nil) {
        var (req, errΔ1) = http.NewRequest("", config.Host, default);
        if (errΔ1 != nil) {
            return (default, fmt.Errorf("failed to create proxy URL request for execProvider: %w"u8, errΔ1));
        }
        (var url, errΔ1) = config.Proxy(req);
        if (errΔ1 != nil) {
            return (default, fmt.Errorf("failed to get proxy URL for execProvider: %w"u8, errΔ1));
        }
        if (url != nil) {
            proxyURL = url.String();
        }
    }

    return (Ꮡ(new clientauthenticationapi.Cluster(
        Server: config.Host,
        TLSServerName: config.ServerName,
        InsecureSkipTLSVerify: config.Insecure,
        CertificateAuthorityData: caData,
        ProxyURL: proxyURL,
        DisableCompression: config.DisableCompression,
        Config: config.ExecProvider.Config
    )), default);
}

public static (ж<Config>, error) ExecClusterToConfig(ж<clientauthenticationapi.Cluster> Ꮡcluster) {
    ref var cluster = ref Ꮡcluster.DerefOrNull();

    Func<ж<http.Request>, (ж<url.URL>, error)> proxy = default;
    if (cluster.ProxyURL != ""u8) {
        var (proxyURL, err) = url.Parse(cluster.ProxyURL);
        if (err != nil) {
            return (default, fmt.Errorf("cannot parse proxy URL: %w"u8, err));
        }
        proxy = http.ProxyURL(proxyURL);
    }

    return (Ꮡ(new Config(
        Host: cluster.Server,
        TLSClientConfig: new TLSClientConfig(
            Insecure: cluster.InsecureSkipTLSVerify,
            ServerName: cluster.TLSServerName,
            CAData: cluster.CertificateAuthorityData
        ),
        Proxy: proxy,
        DisableCompression: cluster.DisableCompression
    )), default);
}

} // end rest_package

/*
Copyright 2016 The Kubernetes Authors.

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
using url = global::go.net.url_package;
using path = path_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.net;

partial class rest_package {

public static (ж<url.URL>, @string, error) DefaultServerURL(@string host, @string apiPath, schema.GroupVersion groupVersion, bool defaultTLS) {
    if (host == ""u8) {
        return (default, "", fmt.Errorf("host must be a URL or a host:port pair"u8));
    }
    @string @base = host;
    var (hostURL, err) = url.Parse(@base);
    if (err != nil || hostURL.Scheme == ""u8 || hostURL.Host == ""u8) {
        @string scheme = "http://";
        if (defaultTLS) {
            scheme = "https://";
        }
        (hostURL, err) = url.Parse(scheme + @base);
        if (err != nil) {
            return (default, "", err);
        }
        if (hostURL.Path != ""u8 && hostURL.Path != "/"u8) {
            return (default, "", fmt.Errorf("host must be a URL or a host:port pair: %q"u8, @base));
        }
    }

    @string versionedAPIPath = DefaultVersionedAPIPath(apiPath, groupVersion);

    return (hostURL, versionedAPIPath, default);
}

public static @string DefaultVersionedAPIPath(@string apiPath, schema.GroupVersion groupVersion) {
    @string versionedAPIPath = path.Join("/", apiPath);

    if (len(groupVersion.Group) > 0) {
        versionedAPIPath = path.Join(versionedAPIPath, groupVersion.Group, groupVersion.Version);
    } else {
        versionedAPIPath = path.Join(versionedAPIPath, groupVersion.Version);
    }

    return versionedAPIPath;
}

public static (ж<url.URL>, @string, error) DefaultServerUrlFor(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var hasCA = len(config.CAFile) != 0 || len(config.CAData) != 0;
    var hasCert = len(config.CertFile) != 0 || len(config.CertData) != 0;
    var defaultTLS = hasCA || hasCert || config.Insecure;
    @string host = config.Host;
    if (host == ""u8) {
        host = "localhost";
    }

    if (config.GroupVersion != nil) {
        return DefaultServerURL(host, config.APIPath, config.GroupVersion.Value, defaultTLS);
    }
    return DefaultServerURL(host, config.APIPath, new schema.GroupVersion(), defaultTLS);
}

} // end rest_package

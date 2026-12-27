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

namespace go.k8s.io.client_go.tools;

using fmt = fmt_package;
using url = net.url_package;
using strconv = strconv_package;
using time = time_package;
using net;

partial class clientcmd_package {

public static (time.Duration, error) ParseTimeout(@string duration) {
    {
        var (i, err) = strconv.ParseInt(duration, 10, 64); if (err == nil && i >= 0) {
            return ((((time.Duration)i) * time.Second), default);
        }
    }
    {
        var (requestTimeout, err) = time.ParseDuration(duration); if (err == nil) {
            return (requestTimeout, default);
        }
    }
    return (0, fmt.Errorf("Invalid timeout value. Timeout must be a single integer in seconds, or an integer followed by a corresponding time unit (e.g. 1s | 2m | 3h)"u8));
}

internal static (ж<url.URL>, error) parseProxyURL(@string proxyURL) {
    var (u, err) = url.Parse(proxyURL);
    if (err != nil) {
        return (default, fmt.Errorf("could not parse: %v"u8, proxyURL));
    }

    var exprᴛ1 = u.Scheme;
    switch (ᐧ) {
    case {} when exprᴛ1 == "http"u8 || exprᴛ1 == "https"u8 || exprᴛ1 == "socks5"u8: {
        break;
    }
    default: {
        return (default, fmt.Errorf("unsupported scheme %q, must be http, https, or socks5"u8, u.Scheme));
    }}

    return (u, default);
}

} // end clientcmd_package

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
using http = global::go.net.http_package;
using sync = sync_package;
using clientcmdapi = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using global::go.net;

partial class rest_package {

partial interface AuthProvider {
    http.RoundTripper WrapTransport(http.RoundTripper _);
    error Login();
}

public delegate (AuthProvider, error) Factory(@string clusterAddress, map<@string, @string> config, AuthProviderConfigPersister persister);

partial interface AuthProviderConfigPersister {
    error Persist(map<@string, @string> _);
}

partial struct noopPersister {
}

internal static error Persist⁔(/*this*/ ref noopPersister n, map<@string, @string> _) {
    return default;
}

internal static readonly ж<sync.Mutex> ᏑpluginsLock = new StaticBox<sync.Mutex>(default(sync.Mutex));
internal static ref sync.Mutex pluginsLock => ref ((StaticBox<sync.Mutex>)ᏑpluginsLock).ValueSlot;
internal static map<@string, Factory> plugins = new map<@string, Factory>();

public static error RegisterAuthProviderPlugin(@string name, Factory plugin) { GoFrame ᒐ = default; try {
    ᏑpluginsLock.Lock();
    defer(ᏑpluginsLock.Unlock, ref ᒐ);
    var (_, found) = plugins[name, ꟷ]; if (found) {
        return fmt.Errorf("auth Provider Plugin %q was registered twice"u8, name);
    }
    plugins[name] = plugin;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (AuthProvider, error) GetAuthProvider(@string clusterAddress, ж<clientcmdapi.AuthProviderConfig> Ꮡapc, AuthProviderConfigPersister persister) { GoFrame ᒐ = default; try {
    ref var apc = ref Ꮡapc.DerefOrNull();

    ᏑpluginsLock.Lock();
    defer(ᏑpluginsLock.Unlock, ref ᒐ);
    var (p, ok) = plugins[apc.Name, ꟷ];
    if (!ok) {
        return (default, fmt.Errorf("no Auth Provider found for name %q"u8, apc.Name));
    }
    if (persister == nil) {
        persister = new noopPersisterжAuthProviderConfigPersister(Ꮡ(new noopPersister()));
    }
    return p(clusterAddress, apc.Config, persister);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end rest_package

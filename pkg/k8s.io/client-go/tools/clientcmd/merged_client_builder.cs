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

namespace go.k8s.io.client_go.tools;

using io = io_package;
using sync = sync_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using clientcmdapi = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using global::go.k8s.io.klog.v2;
using rest = global::go.k8s.io.client_go.rest_package;

partial class clientcmd_package {

partial struct DeferredLoadingClientConfig {
    internal ClientConfigLoader loader;
    internal ж<ConfigOverrides> overrides;
    internal io.Reader fallbackReader;
    internal ClientConfig clientConfig;
    internal sync.Mutex loadingLock;
    internal InClusterConfig icc;
}

partial interface InClusterConfig :
    ClientConfig
{
    bool Possible();
}

public static ClientConfig NewNonInteractiveDeferredLoadingClientConfig(ClientConfigLoader loader, ж<ConfigOverrides> overrides) {
    return new DeferredLoadingClientConfigжClientConfig(Ꮡ(new DeferredLoadingClientConfig(loader: loader, overrides: overrides, icc: new inClusterClientConfigжInClusterConfig(Ꮡ(new inClusterClientConfig(overrides: overrides))))));
}

public static ClientConfig NewInteractiveDeferredLoadingClientConfig(ClientConfigLoader loader, ж<ConfigOverrides> overrides, io.Reader fallbackReader) {
    return new DeferredLoadingClientConfigжClientConfig(Ꮡ(new DeferredLoadingClientConfig(loader: loader, overrides: overrides, icc: new inClusterClientConfigжInClusterConfig(Ꮡ(new inClusterClientConfig(overrides: overrides))), fallbackReader: fallbackReader)));
}

internal static (ClientConfig, error) createClientConfig⁔(/*this*/ ж<DeferredLoadingClientConfig> Ꮡconfig) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var config = ref Ꮡconfig.DerefOrNull();

    config.loadingLock.Lock();
    /* defer config.loadingLock.Unlock() */ ᒐd1 = true;

    if (config.clientConfig != nil) {
        return (config.clientConfig, default);
    }
    var (mergedConfig, err) = config.loader.Load();
    if (err != nil) {
        return (default, err);
    }

    @string currentContext = default;
    if (config.overrides != nil) {
        currentContext = config.overrides.CurrentContext;
    }
    if (config.fallbackReader != nil) {
        config.clientConfig = NewInteractiveClientConfig(mergedConfig.Value, currentContext, config.overrides, config.fallbackReader, config.loader);
    } else {
        config.clientConfig = NewNonInteractiveClientConfig(mergedConfig.Value, currentContext, config.overrides, config.loader);
    }
    return (config.clientConfig, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡconfig.DerefOrNull().loadingLock.Unlock(); ᒐ.Run(); } }

internal static partial (clientcmdapi.Config, error) RawConfig⁔(/*this*/ ж<DeferredLoadingClientConfig> Ꮡconfig) {
    var (mergedConfig, err) = Ꮡconfig.createClientConfig();
    if (err != nil) {
        return (new clientcmdapi.Config(), err);
    }

    return mergedConfig.RawConfig();
}

internal static (ж<restclient.Config>, error) ClientConfig⁔(/*this*/ ж<DeferredLoadingClientConfig> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var (mergedClientConfig, err) = Ꮡconfig.createClientConfig();
    if (err != nil) {
        return (default, err);
    }

    (var mergedConfig, err) = mergedClientConfig.ClientConfig();
    switch (ᐧ) {
    case {} when err != nil: {
        if (!IsEmptyConfig(err)) {
            return (default, err);
        }
        break;
    }
    case {} when mergedConfig != nil: {
        if (!config.loader.IsDefaultConfig(mergedConfig)) {
            return (mergedConfig, default);
        }
        break;
    }}

    if (config.icc.Possible()) {
        klog.V(4).Infof("Using in-cluster configuration");
        return config.icc.ClientConfig();
    }

    return (mergedConfig, err);
}

internal static partial (@string, bool, error) Namespace⁔(/*this*/ ж<DeferredLoadingClientConfig> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var (mergedKubeConfig, err) = Ꮡconfig.createClientConfig();
    if (err != nil) {
        return ("", false, err);
    }

    (var ns, var overridden, err) = mergedKubeConfig.Namespace();
    if ((err != nil && !IsEmptyConfig(err)) || overridden || !config.icc.Possible()) {
        return (ns, overridden, err);
    }

    if (len(ns) > 0) {
        if (ns != "default"u8) {
            return (ns, false, default);
        }

        var (raw, errΔ1) = mergedKubeConfig.RawConfig(); if (errΔ1 == nil) {
            @string currentContext = raw.CurrentContext;
            if (config.overrides != nil && len(config.overrides.CurrentContext) > 0) {
                currentContext = config.overrides.CurrentContext;
            }
            var context = raw.Contexts[currentContext]; if (context != nil && len(context.Namespace) > 0) {
                return (ns, false, default);
            }
        }
    }

    klog.V(4).Infof("Using in-cluster namespace");

    return config.icc.Namespace();
}

internal static ConfigAccess ConfigAccess⁔(/*this*/ ref DeferredLoadingClientConfig config) {
    return config.loader;
}

} // end clientcmd_package

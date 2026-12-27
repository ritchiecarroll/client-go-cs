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

using errors = errors_package;
using fmt = fmt_package;
using os = os_package;
using reflect = reflect_package;
using strings = strings_package;
using utilerrors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using validation = global::go.k8s.io.apimachinery.pkg.util.validation_package;
using authexec = global::go.k8s.io.client_go.plugin.pkg.client.auth.exec_package;
using clientcmdapi = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using global::go.k8s.io.apimachinery.pkg.util;
using url = net.url_package;

partial class clientcmd_package {

public static error ErrNoContext = errors.New("no context chosen");
public static error ErrEmptyConfig;
internal static void initᴛErrEmptyConfig() { ErrEmptyConfig = NewEmptyConfigError("no configuration has been provided, try setting KUBERNETES_MASTER environment variable"); }
public static error ErrEmptyCluster = errors.New("cluster has no server defined");

public static error NewEmptyConfigError(@string message) {
    return new errEmptyConfigжerror(Ꮡ(new errEmptyConfig(message)));
}

partial struct errEmptyConfig {
    internal @string message;
}

internal static @string Error⁔(/*this*/ ref errEmptyConfig e) {
    return e.message;
}

partial struct errContextNotFound {
    public @string ContextName;
}

internal static @string Error⁔(/*this*/ ref errContextNotFound e) {
    return fmt.Sprintf("context was not found for specified context: %v"u8, e.ContextName);
}

public static partial bool IsContextNotFound(error err) {
    if (err == nil) {
        return false;
    }
    var (_, ok) = err._<ж<errContextNotFound>>(ᐧ); if (ok || AreEqual(err, ErrNoContext)) {
        return true;
    }
    return strings.Contains(err.Error(), "context was not found for specified context");
}

public static bool IsEmptyConfig(error err) {
    switch (err.type()) {
    case errConfigurationInvalid t: {
        if (len(t) != 1) {
            return false;
        }
        var (_, okΔ1) = t[0]._<ж<errEmptyConfig>>(ᐧ);
        return okΔ1;
    }}
    var (_, ok) = err._<ж<errEmptyConfig>>(ᐧ);
    return ok;
}

partial struct errConfigurationInvalid /*[]error*/;

internal static error _ᴛ4ʗ = new errConfigurationInvalid(new error[]{}.slice());
internal static utilerrors.Aggregate _ᴛ5ʗ = new errConfigurationInvalid(new error[]{}.slice());

internal static error newErrConfigurationInvalid(slice<error> errs) {
    switch (len(errs)) {
    case 0: {
        return default;
    }
    default: {
        return ((errConfigurationInvalid)errs);
    }}

}

internal static partial @string Error⁔(/*this*/ errConfigurationInvalid e) {
    return fmt.Sprintf("invalid configuration: %v"u8, utilerrors.NewAggregate(e).Error());
}

internal static slice<error> Errors⁔(/*this*/ errConfigurationInvalid e) {
    return e;
}

internal static bool Is⁔(/*this*/ errConfigurationInvalid e, error target) {
    return e.visit([GoFunc("errConfigurationInvalid.Is.func1")] (error err) => errors.Is(err, target));
}

internal static bool visit⁔(/*this*/ errConfigurationInvalid e, Func<error, bool> f) {
    foreach (var (_, err) in range<error>(e)) {
        switch (err.type()) {
        case errConfigurationInvalid errΔ1: {
            {
                var match = errΔ1.visit(f); if (match) {
                    return match;
                }
            }
            break;
        }
        case {} ΔerrΔ1 when ΔerrΔ1._<utilerrors.Aggregate>(out var errΔ1): {
            foreach (var (_, nestedErr) in range(errΔ1.Errors())) {
                var match = f(nestedErr); if (match) {
                    return match;
                }
            }
            break;
        }
        default: {
            var errΔ1 = err;
            {
                var match = f(errΔ1); if (match) {
                    return match;
                }
            }
            break;
        }}
    }

    return false;
}

public static bool IsConfigurationInvalid(error err) {
    switch (err.type()) {
    case ж<errContextNotFound> _:
    case errConfigurationInvalid _: {
        return true;
    }}

    return IsContextNotFound(err);
}

public static error Validate(clientcmdapi.Config configʗp) {
    ref var config = ref heap(configʗp, out var Ꮡconfig);

    var validationErrors = new slice<error>(0);

    if (clientcmdapi.IsConfigEmpty(Ꮡconfig)) {
        return newErrConfigurationInvalid([ErrEmptyConfig]);
    }

    if (len(config.CurrentContext) != 0) {
        var (_, exists) = config.Contexts[config.CurrentContext, ꟷ]; if (!exists) {
            validationErrors = append(validationErrors, (error)(new errContextNotFoundжerror(Ꮡ(new errContextNotFound(config.CurrentContext)))));
        }
    }

    foreach (var (contextName, context) in config.Contexts) {
        validationErrors = appendꓸꓸꓸ(validationErrors, validateContext(contextName, context.Value, config));
    }

    foreach (var (authInfoName, authInfo) in config.AuthInfos) {
        validationErrors = appendꓸꓸꓸ(validationErrors, validateAuthInfo(authInfoName, authInfo.Value));
    }

    foreach (var (clusterName, clusterInfo) in config.Clusters) {
        validationErrors = appendꓸꓸꓸ(validationErrors, validateClusterInfo(clusterName, clusterInfo.Value));
    }

    return newErrConfigurationInvalid(validationErrors);
}

public static error ConfirmUsable(clientcmdapi.Config configʗp, @string passedContextName) {
    ref var config = ref heap(configʗp, out var Ꮡconfig);

    var validationErrors = new slice<error>(0);

    if (clientcmdapi.IsConfigEmpty(Ꮡconfig)) {
        return newErrConfigurationInvalid([ErrEmptyConfig]);
    }

    ref var contextName = ref heap(new @string(), out var ᏑcontextName);
    if (len(passedContextName) != 0) {
        contextName = passedContextName;
    } else {
        contextName = config.CurrentContext;
    }

    if (len(contextName) == 0) {
        return ErrNoContext;
    }

    var (context, exists) = config.Contexts[contextName, ꟷ];
    if (!exists) {
        validationErrors = append(validationErrors, (error)(new errContextNotFoundжerror(Ꮡ(new errContextNotFound(contextName)))));
    }

    if (exists) {
        validationErrors = appendꓸꓸꓸ(validationErrors, validateContext(contextName, context.Value, config));

        var authInfo = config.AuthInfos[context.AuthInfo];
        if (authInfo == nil) {
            authInfo = Ꮡ(new clientcmdapi.AuthInfo());
        }
        validationErrors = appendꓸꓸꓸ(validationErrors, validateAuthInfo(context.AuthInfo, authInfo.Value));

        var cluster = config.Clusters[context.Cluster];
        if (cluster == nil) {
            cluster = Ꮡ(new clientcmdapi.Cluster());
        }
        validationErrors = appendꓸꓸꓸ(validationErrors, validateClusterInfo(context.Cluster, cluster.Value));
    }

    return newErrConfigurationInvalid(validationErrors);
}

internal static slice<error> validateClusterInfo(@string clusterName, clientcmdapi.Cluster clusterInfo) { GoFrame ᒐ = default; try {
    var validationErrors = new slice<error>(0);

    var emptyCluster = clientcmdapi.NewCluster();
    if (reflect.DeepEqual(emptyCluster.Value, clusterInfo)) {
        return [ErrEmptyCluster];
    }

    if (len(clusterInfo.Server) == 0) {
        if (len(clusterName) == 0) {
            validationErrors = append(validationErrors, fmt.Errorf("default cluster has no server defined"u8));
        } else {
            validationErrors = append(validationErrors, fmt.Errorf("no server found for cluster %q"u8, clusterName));
        }
    }
    @string proxyURL = clusterInfo.ProxyURL; if (proxyURL != ""u8) {
        var (_, err) = parseProxyURL(proxyURL); if (err != nil) {
            validationErrors = append(validationErrors, fmt.Errorf("invalid 'proxy-url' %q for cluster %q: %w"u8, proxyURL, clusterName, err));
        }
    }
    if (len(clusterInfo.CertificateAuthority) != 0 && len(clusterInfo.CertificateAuthorityData) != 0) {
        validationErrors = append(validationErrors, fmt.Errorf("certificate-authority-data and certificate-authority are both specified for %v. certificate-authority-data will override."u8, clusterName));
    }
    if (len(clusterInfo.CertificateAuthority) != 0) {
        var (clientCertCA, err) = os.Open(clusterInfo.CertificateAuthority);
        if (err != nil) {
            validationErrors = append(validationErrors, fmt.Errorf("unable to read certificate-authority %v for %v due to %w"u8, clusterInfo.CertificateAuthority, clusterName, err));
        } else {
            var clientCertCAʗ1 = clientCertCA;
            defer(() => clientCertCAʗ1.Close(), ref ᒐ);
        }
    }

    return validationErrors;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static slice<error> validateAuthInfo(@string authInfoName, clientcmdapi.AuthInfo authInfo) { GoFrame ᒐ = default; try {
    var validationErrors = new slice<error>(0);

    var usingAuthPath = false;
    var methods = new slice<@string>(0, 3);
    if (len(authInfo.Token) != 0) {
        methods = append(methods, (@string)"token");
    }
    if (len(authInfo.Username) != 0 || len(authInfo.Password) != 0) {
        methods = append(methods, (@string)"basicAuth");
    }

    if (len(authInfo.ClientCertificate) != 0 || len(authInfo.ClientCertificateData) != 0) {
        if (len(authInfo.ClientCertificate) != 0 && len(authInfo.ClientCertificateData) != 0) {
            validationErrors = append(validationErrors, fmt.Errorf("client-cert-data and client-cert are both specified for %v. client-cert-data will override."u8, authInfoName));
        }
        if (len(authInfo.ClientKey) != 0 && len(authInfo.ClientKeyData) != 0) {
            validationErrors = append(validationErrors, fmt.Errorf("client-key-data and client-key are both specified for %v; client-key-data will override"u8, authInfoName));
        }
        if (len(authInfo.ClientKey) == 0 && len(authInfo.ClientKeyData) == 0) {
            validationErrors = append(validationErrors, fmt.Errorf("client-key-data or client-key must be specified for %v to use the clientCert authentication method."u8, authInfoName));
        }

        if (len(authInfo.ClientCertificate) != 0) {
            var (clientCertFile, err) = os.Open(authInfo.ClientCertificate);
            if (err != nil) {
                validationErrors = append(validationErrors, fmt.Errorf("unable to read client-cert %v for %v due to %w"u8, authInfo.ClientCertificate, authInfoName, err));
            } else {
                var clientCertFileʗ1 = clientCertFile;
                defer(() => clientCertFileʗ1.Close(), ref ᒐ);
            }
        }
        if (len(authInfo.ClientKey) != 0) {
            var (clientKeyFile, err) = os.Open(authInfo.ClientKey);
            if (err != nil) {
                validationErrors = append(validationErrors, fmt.Errorf("unable to read client-key %v for %v due to %w"u8, authInfo.ClientKey, authInfoName, err));
            } else {
                var clientKeyFileʗ1 = clientKeyFile;
                defer(() => clientKeyFileʗ1.Close(), ref ᒐ);
            }
        }
    }

    if (authInfo.Exec != nil) {
        if (authInfo.AuthProvider != nil) {
            validationErrors = append(validationErrors, fmt.Errorf("authProvider cannot be provided in combination with an exec plugin for %s"u8, authInfoName));
        }
        if (len(authInfo.Exec.Command) == 0) {
            validationErrors = append(validationErrors, fmt.Errorf("command must be specified for %v to use exec authentication plugin"u8, authInfoName));
        }
        if (len(authInfo.Exec.APIVersion) == 0) {
            validationErrors = append(validationErrors, fmt.Errorf("apiVersion must be specified for %v to use exec authentication plugin"u8, authInfoName));
        }
        foreach (var (_, v) in range(authInfo.Exec.Env)) {
            if (len(v.Name) == 0) {
                validationErrors = append(validationErrors, fmt.Errorf("env variable name must be specified for %v to use exec authentication plugin"u8, authInfoName));
            }
        }
        var exprᴛ1 = authInfo.Exec.InteractiveMode;
        switch (ᐧ) {
        case {} when exprᴛ1 == (clientcmdapi.ExecInteractiveMode)(""u8): {
            validationErrors = append(validationErrors, fmt.Errorf("interactiveMode must be specified for %v to use exec authentication plugin"u8, authInfoName));
            break;
        }
        case {} when exprᴛ1 == clientcmdapi.NeverExecInteractiveMode || exprᴛ1 == clientcmdapi.IfAvailableExecInteractiveMode || exprᴛ1 == clientcmdapi.AlwaysExecInteractiveMode: {
            break;
        }
        default: {
            validationErrors = append(validationErrors, fmt.Errorf("invalid interactiveMode for %v: %q"u8, authInfoName, authInfo.Exec.InteractiveMode));
            break;
        }}

        var err = authexec.ValidatePluginPolicy(authInfo.Exec.PluginPolicy); if (err != nil) {
            validationErrors = append(validationErrors, fmt.Errorf("allowlist misconfiguration: %w"u8, err));
        }
    }

    if ((len(methods) > 1) && (!usingAuthPath)) {
        validationErrors = append(validationErrors, fmt.Errorf("more than one authentication method found for %v; found %v, only one is allowed"u8, authInfoName, methods));
    }

    if ((len(authInfo.ImpersonateUID) > 0 || len(authInfo.ImpersonateGroups) > 0 || len(authInfo.ImpersonateUserExtra) > 0) && (len(authInfo.Impersonate) == 0)) {
        validationErrors = append(validationErrors, fmt.Errorf("requesting uid, groups or user-extra for %v without impersonating a user"u8, authInfoName));
    }
    return validationErrors;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static slice<error> validateContext(@string contextName, clientcmdapi.Context context, clientcmdapi.Config config) {
    var validationErrors = new slice<error>(0);

    if (len(contextName) == 0) {
        validationErrors = append(validationErrors, fmt.Errorf("empty context name for %#v is not allowed"u8, context));
    }

    if (len(context.AuthInfo) == 0) {
        validationErrors = append(validationErrors, fmt.Errorf("user was not specified for context %q"u8, contextName));
    } else if (config.AuthInfos[context.AuthInfo, ꟷ] is not (_, true)) {
        validationErrors = append(validationErrors, fmt.Errorf("user %q was not found for context %q"u8, context.AuthInfo, contextName));
    }

    if (len(context.Cluster) == 0) {
        validationErrors = append(validationErrors, fmt.Errorf("cluster was not specified for context %q"u8, contextName));
    } else if (config.Clusters[context.Cluster, ꟷ] is not (_, true)) {
        validationErrors = append(validationErrors, fmt.Errorf("cluster %q was not found for context %q"u8, context.Cluster, contextName));
    }

    if (len(context.Namespace) != 0) {
        if (len(validation.IsDNS1123Label(context.Namespace)) != 0) {
            validationErrors = append(validationErrors, fmt.Errorf("namespace %q for context %q does not conform to the kubernetes DNS_LABEL rules"u8, context.Namespace, contextName));
        }
    }

    return validationErrors;
}

} // end clientcmd_package

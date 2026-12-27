/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools.clientcmd.api;

using @unsafe = unsafe_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

internal static void initΔ1() {
    localSchemeBuilder.Register(RegisterConversions);
}

public static error RegisterConversions(ж<runtime.Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddGeneratedConversionFunc((ж<AuthInfo>)nil, (ж<api.AuthInfo>)nil, [GoFunc("RegisterConversions.func1")] (any a, any b, conversion.Scope scope) => Convert_v1_AuthInfo_To_api_AuthInfo(a._<ж<AuthInfo>>(), b._<ж<api.AuthInfo>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<api.AuthInfo>)nil, (ж<AuthInfo>)nil, [GoFunc("RegisterConversions.func2")] (any a, any b, conversion.Scope scope) => Convert_api_AuthInfo_To_v1_AuthInfo(a._<ж<api.AuthInfo>>(), b._<ж<AuthInfo>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<AuthProviderConfig>)nil, (ж<api.AuthProviderConfig>)nil, [GoFunc("RegisterConversions.func3")] (any a, any b, conversion.Scope scope) => Convert_v1_AuthProviderConfig_To_api_AuthProviderConfig(a._<ж<AuthProviderConfig>>(), b._<ж<api.AuthProviderConfig>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<api.AuthProviderConfig>)nil, (ж<AuthProviderConfig>)nil, [GoFunc("RegisterConversions.func4")] (any a, any b, conversion.Scope scope) => Convert_api_AuthProviderConfig_To_v1_AuthProviderConfig(a._<ж<api.AuthProviderConfig>>(), b._<ж<AuthProviderConfig>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<Cluster>)nil, (ж<api.Cluster>)nil, [GoFunc("RegisterConversions.func5")] (any a, any b, conversion.Scope scope) => Convert_v1_Cluster_To_api_Cluster(a._<ж<Cluster>>(), b._<ж<api.Cluster>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<api.Cluster>)nil, (ж<Cluster>)nil, [GoFunc("RegisterConversions.func6")] (any a, any b, conversion.Scope scope) => Convert_api_Cluster_To_v1_Cluster(a._<ж<api.Cluster>>(), b._<ж<Cluster>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<Config>)nil, (ж<api.Config>)nil, [GoFunc("RegisterConversions.func7")] (any a, any b, conversion.Scope scope) => Convert_v1_Config_To_api_Config(a._<ж<Config>>(), b._<ж<api.Config>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<api.Config>)nil, (ж<Config>)nil, [GoFunc("RegisterConversions.func8")] (any a, any b, conversion.Scope scope) => Convert_api_Config_To_v1_Config(a._<ж<api.Config>>(), b._<ж<Config>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<Context>)nil, (ж<api.Context>)nil, [GoFunc("RegisterConversions.func9")] (any a, any b, conversion.Scope scope) => Convert_v1_Context_To_api_Context(a._<ж<Context>>(), b._<ж<api.Context>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<api.Context>)nil, (ж<Context>)nil, [GoFunc("RegisterConversions.func10")] (any a, any b, conversion.Scope scope) => Convert_api_Context_To_v1_Context(a._<ж<api.Context>>(), b._<ж<Context>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<ExecConfig>)nil, (ж<api.ExecConfig>)nil, [GoFunc("RegisterConversions.func11")] (any a, any b, conversion.Scope scope) => Convert_v1_ExecConfig_To_api_ExecConfig(a._<ж<ExecConfig>>(), b._<ж<api.ExecConfig>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<api.ExecConfig>)nil, (ж<ExecConfig>)nil, [GoFunc("RegisterConversions.func12")] (any a, any b, conversion.Scope scope) => Convert_api_ExecConfig_To_v1_ExecConfig(a._<ж<api.ExecConfig>>(), b._<ж<ExecConfig>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<ExecEnvVar>)nil, (ж<api.ExecEnvVar>)nil, [GoFunc("RegisterConversions.func13")] (any a, any b, conversion.Scope scope) => Convert_v1_ExecEnvVar_To_api_ExecEnvVar(a._<ж<ExecEnvVar>>(), b._<ж<api.ExecEnvVar>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<api.ExecEnvVar>)nil, (ж<ExecEnvVar>)nil, [GoFunc("RegisterConversions.func14")] (any a, any b, conversion.Scope scope) => Convert_api_ExecEnvVar_To_v1_ExecEnvVar(a._<ж<api.ExecEnvVar>>(), b._<ж<ExecEnvVar>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<Preferences>)nil, (ж<api.Preferences>)nil, [GoFunc("RegisterConversions.func15")] (any a, any b, conversion.Scope scope) => Convert_v1_Preferences_To_api_Preferences(a._<ж<Preferences>>(), b._<ж<api.Preferences>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<api.Preferences>)nil, (ж<Preferences>)nil, [GoFunc("RegisterConversions.func16")] (any a, any b, conversion.Scope scope) => Convert_api_Preferences_To_v1_Preferences(a._<ж<api.Preferences>>(), b._<ж<Preferences>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<map<@string, ж<api.AuthInfo>>>)nil, (ж<slice<NamedAuthInfo>>)nil, [GoFunc("RegisterConversions.func17")] (any a, any b, conversion.Scope scope) => Convert_Map_string_To_Pointer_api_AuthInfo_To_Slice_v1_NamedAuthInfo(a._<ж<map<@string, ж<api.AuthInfo>>>>(), b._<ж<slice<NamedAuthInfo>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<map<@string, ж<api.Cluster>>>)nil, (ж<slice<NamedCluster>>)nil, [GoFunc("RegisterConversions.func18")] (any a, any b, conversion.Scope scope) => Convert_Map_string_To_Pointer_api_Cluster_To_Slice_v1_NamedCluster(a._<ж<map<@string, ж<api.Cluster>>>>(), b._<ж<slice<NamedCluster>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<map<@string, ж<api.Context>>>)nil, (ж<slice<NamedContext>>)nil, [GoFunc("RegisterConversions.func19")] (any a, any b, conversion.Scope scope) => Convert_Map_string_To_Pointer_api_Context_To_Slice_v1_NamedContext(a._<ж<map<@string, ж<api.Context>>>>(), b._<ж<slice<NamedContext>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<map<@string, runtime.Object>>)nil, (ж<slice<NamedExtension>>)nil, [GoFunc("RegisterConversions.func20")] (any a, any b, conversion.Scope scope) => Convert_Map_string_To_runtime_Object_To_Slice_v1_NamedExtension(a._<ж<map<@string, runtime.Object>>>(), b._<ж<slice<NamedExtension>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<NamedAuthInfo>>)nil, (ж<map<@string, ж<api.AuthInfo>>>)nil, [GoFunc("RegisterConversions.func21")] (any a, any b, conversion.Scope scope) => Convert_Slice_v1_NamedAuthInfo_To_Map_string_To_Pointer_api_AuthInfo(a._<ж<slice<NamedAuthInfo>>>(), b._<ж<map<@string, ж<api.AuthInfo>>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<NamedCluster>>)nil, (ж<map<@string, ж<api.Cluster>>>)nil, [GoFunc("RegisterConversions.func22")] (any a, any b, conversion.Scope scope) => Convert_Slice_v1_NamedCluster_To_Map_string_To_Pointer_api_Cluster(a._<ж<slice<NamedCluster>>>(), b._<ж<map<@string, ж<api.Cluster>>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<NamedContext>>)nil, (ж<map<@string, ж<api.Context>>>)nil, [GoFunc("RegisterConversions.func23")] (any a, any b, conversion.Scope scope) => Convert_Slice_v1_NamedContext_To_Map_string_To_Pointer_api_Context(a._<ж<slice<NamedContext>>>(), b._<ж<map<@string, ж<api.Context>>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<NamedExtension>>)nil, (ж<map<@string, runtime.Object>>)nil, [GoFunc("RegisterConversions.func24")] (any a, any b, conversion.Scope scope) => Convert_Slice_v1_NamedExtension_To_Map_string_To_runtime_Object(a._<ж<slice<NamedExtension>>>(), b._<ж<map<@string, runtime.Object>>>(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error autoConvert_v1_AuthInfo_To_api_AuthInfo(ж<AuthInfo> Ꮡin, ж<api.AuthInfo> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ClientCertificate = @in.ClientCertificate;
    @out.ClientCertificateData = ~Ꮡin.ᏑClientCertificateData;
    @out.ClientKey = @in.ClientKey;
    @out.ClientKeyData = ~Ꮡin.ᏑClientKeyData;
    @out.Token = @in.Token;
    @out.TokenFile = @in.TokenFile;
    @out.Impersonate = @in.Impersonate;
    @out.ImpersonateUID = @in.ImpersonateUID;
    @out.ImpersonateGroups = ~Ꮡin.ᏑImpersonateGroups;
    @out.ImpersonateUserExtra = ~Ꮡin.ᏑImpersonateUserExtra;
    @out.Username = @in.Username;
    @out.Password = @in.Password;
    @out.AuthProvider = @in.AuthProvider.Reinterpret<AuthProviderConfig, api.AuthProviderConfig>();
    if (@in.Exec != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExec, Ꮡout.ᏑExec);
        outΔ1.ValueSlot = @new<api.ExecConfig>();
        var err = Convert_v1_ExecConfig_To_api_ExecConfig(inΔ1.ValueSlot, outΔ1.ValueSlot, s); if (err != nil) {
            return err;
        }
    } else {
        @out.Exec = default;
    }
    {
        var err = Convert_Slice_v1_NamedExtension_To_Map_string_To_runtime_Object(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

public static error Convert_v1_AuthInfo_To_api_AuthInfo(ж<AuthInfo> @in, ж<api.AuthInfo> @out, conversion.Scope s) {
    return autoConvert_v1_AuthInfo_To_api_AuthInfo(@in, @out, s);
}

internal static error autoConvert_api_AuthInfo_To_v1_AuthInfo(ж<api.AuthInfo> Ꮡin, ж<AuthInfo> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ClientCertificate = @in.ClientCertificate;
    @out.ClientCertificateData = ~Ꮡin.ᏑClientCertificateData;
    @out.ClientKey = @in.ClientKey;
    @out.ClientKeyData = ~Ꮡin.ᏑClientKeyData;
    @out.Token = @in.Token;
    @out.TokenFile = @in.TokenFile;
    @out.Impersonate = @in.Impersonate;
    @out.ImpersonateUID = @in.ImpersonateUID;
    @out.ImpersonateGroups = ~Ꮡin.ᏑImpersonateGroups;
    @out.ImpersonateUserExtra = ~Ꮡin.ᏑImpersonateUserExtra;
    @out.Username = @in.Username;
    @out.Password = @in.Password;
    @out.AuthProvider = @in.AuthProvider.Reinterpret<api.AuthProviderConfig, AuthProviderConfig>();
    if (@in.Exec != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExec, Ꮡout.ᏑExec);
        outΔ1.ValueSlot = @new<ExecConfig>();
        var err = Convert_api_ExecConfig_To_v1_ExecConfig(inΔ1.ValueSlot, outΔ1.ValueSlot, s); if (err != nil) {
            return err;
        }
    } else {
        @out.Exec = default;
    }
    {
        var err = Convert_Map_string_To_runtime_Object_To_Slice_v1_NamedExtension(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

public static error Convert_api_AuthInfo_To_v1_AuthInfo(ж<api.AuthInfo> @in, ж<AuthInfo> @out, conversion.Scope s) {
    return autoConvert_api_AuthInfo_To_v1_AuthInfo(@in, @out, s);
}

internal static error autoConvert_v1_AuthProviderConfig_To_api_AuthProviderConfig(ж<AuthProviderConfig> @in, ref api.AuthProviderConfig @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<AuthProviderConfig, api.AuthProviderConfig>();
    return default;
}

public static error Convert_v1_AuthProviderConfig_To_api_AuthProviderConfig(ж<AuthProviderConfig> @in, ж<api.AuthProviderConfig> @out, conversion.Scope s) {
    return autoConvert_v1_AuthProviderConfig_To_api_AuthProviderConfig(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_api_AuthProviderConfig_To_v1_AuthProviderConfig(ж<api.AuthProviderConfig> @in, ref AuthProviderConfig @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<api.AuthProviderConfig, AuthProviderConfig>();
    return default;
}

public static error Convert_api_AuthProviderConfig_To_v1_AuthProviderConfig(ж<api.AuthProviderConfig> @in, ж<AuthProviderConfig> @out, conversion.Scope s) {
    return autoConvert_api_AuthProviderConfig_To_v1_AuthProviderConfig(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_v1_Cluster_To_api_Cluster(ж<Cluster> Ꮡin, ж<api.Cluster> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Server = @in.Server;
    @out.TLSServerName = @in.TLSServerName;
    @out.InsecureSkipTLSVerify = @in.InsecureSkipTLSVerify;
    @out.CertificateAuthority = @in.CertificateAuthority;
    @out.CertificateAuthorityData = ~Ꮡin.ᏑCertificateAuthorityData;
    @out.ProxyURL = @in.ProxyURL;
    @out.DisableCompression = @in.DisableCompression;
    var err = Convert_Slice_v1_NamedExtension_To_Map_string_To_runtime_Object(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
        return err;
    }
    return default;
}

public static error Convert_v1_Cluster_To_api_Cluster(ж<Cluster> @in, ж<api.Cluster> @out, conversion.Scope s) {
    return autoConvert_v1_Cluster_To_api_Cluster(@in, @out, s);
}

internal static error autoConvert_api_Cluster_To_v1_Cluster(ж<api.Cluster> Ꮡin, ж<Cluster> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Server = @in.Server;
    @out.TLSServerName = @in.TLSServerName;
    @out.InsecureSkipTLSVerify = @in.InsecureSkipTLSVerify;
    @out.CertificateAuthority = @in.CertificateAuthority;
    @out.CertificateAuthorityData = ~Ꮡin.ᏑCertificateAuthorityData;
    @out.ProxyURL = @in.ProxyURL;
    @out.DisableCompression = @in.DisableCompression;
    var err = Convert_Map_string_To_runtime_Object_To_Slice_v1_NamedExtension(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
        return err;
    }
    return default;
}

public static error Convert_api_Cluster_To_v1_Cluster(ж<api.Cluster> @in, ж<Cluster> @out, conversion.Scope s) {
    return autoConvert_api_Cluster_To_v1_Cluster(@in, @out, s);
}

internal static error autoConvert_v1_Config_To_api_Config(ж<Config> Ꮡin, ж<api.Config> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        var err = Convert_v1_Preferences_To_api_Preferences(Ꮡin.ᏑPreferences, Ꮡout.ᏑPreferences, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_Slice_v1_NamedCluster_To_Map_string_To_Pointer_api_Cluster(Ꮡin.ᏑClusters, Ꮡout.ᏑClusters, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_Slice_v1_NamedAuthInfo_To_Map_string_To_Pointer_api_AuthInfo(Ꮡin.ᏑAuthInfos, Ꮡout.ᏑAuthInfos, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_Slice_v1_NamedContext_To_Map_string_To_Pointer_api_Context(Ꮡin.ᏑContexts, Ꮡout.ᏑContexts, s); if (err != nil) {
            return err;
        }
    }
    @out.CurrentContext = @in.CurrentContext;
    {
        var err = Convert_Slice_v1_NamedExtension_To_Map_string_To_runtime_Object(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

public static error Convert_v1_Config_To_api_Config(ж<Config> @in, ж<api.Config> @out, conversion.Scope s) {
    return autoConvert_v1_Config_To_api_Config(@in, @out, s);
}

internal static error autoConvert_api_Config_To_v1_Config(ж<api.Config> Ꮡin, ж<Config> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    {
        var err = Convert_api_Preferences_To_v1_Preferences(Ꮡin.ᏑPreferences, Ꮡout.ᏑPreferences, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_Map_string_To_Pointer_api_Cluster_To_Slice_v1_NamedCluster(Ꮡin.ᏑClusters, Ꮡout.ᏑClusters, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_Map_string_To_Pointer_api_AuthInfo_To_Slice_v1_NamedAuthInfo(Ꮡin.ᏑAuthInfos, Ꮡout.ᏑAuthInfos, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_Map_string_To_Pointer_api_Context_To_Slice_v1_NamedContext(Ꮡin.ᏑContexts, Ꮡout.ᏑContexts, s); if (err != nil) {
            return err;
        }
    }
    @out.CurrentContext = @in.CurrentContext;
    {
        var err = Convert_Map_string_To_runtime_Object_To_Slice_v1_NamedExtension(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

public static error Convert_api_Config_To_v1_Config(ж<api.Config> @in, ж<Config> @out, conversion.Scope s) {
    return autoConvert_api_Config_To_v1_Config(@in, @out, s);
}

internal static error autoConvert_v1_Context_To_api_Context(ж<Context> Ꮡin, ж<api.Context> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Cluster = @in.Cluster;
    @out.AuthInfo = @in.AuthInfo;
    @out.Namespace = @in.Namespace;
    var err = Convert_Slice_v1_NamedExtension_To_Map_string_To_runtime_Object(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
        return err;
    }
    return default;
}

public static error Convert_v1_Context_To_api_Context(ж<Context> @in, ж<api.Context> @out, conversion.Scope s) {
    return autoConvert_v1_Context_To_api_Context(@in, @out, s);
}

internal static error autoConvert_api_Context_To_v1_Context(ж<api.Context> Ꮡin, ж<Context> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Cluster = @in.Cluster;
    @out.AuthInfo = @in.AuthInfo;
    @out.Namespace = @in.Namespace;
    var err = Convert_Map_string_To_runtime_Object_To_Slice_v1_NamedExtension(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
        return err;
    }
    return default;
}

public static error Convert_api_Context_To_v1_Context(ж<api.Context> @in, ж<Context> @out, conversion.Scope s) {
    return autoConvert_api_Context_To_v1_Context(@in, @out, s);
}

internal static error autoConvert_v1_ExecConfig_To_api_ExecConfig(ж<ExecConfig> Ꮡin, ref api.ExecConfig @out, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();

    @out.Command = @in.Command;
    @out.Args = ~Ꮡin.ᏑArgs;
    @out.Env = ~Ꮡin.ᏑEnv.Reinterpret<slice<ExecEnvVar>, slice<api.ExecEnvVar>>();
    @out.APIVersion = @in.APIVersion;
    @out.InstallHint = @in.InstallHint;
    @out.ProvideClusterInfo = @in.ProvideClusterInfo;
    @out.InteractiveMode = (api.ExecInteractiveMode)(@string)@in.InteractiveMode;
    return default;
}

public static error Convert_v1_ExecConfig_To_api_ExecConfig(ж<ExecConfig> @in, ж<api.ExecConfig> @out, conversion.Scope s) {
    return autoConvert_v1_ExecConfig_To_api_ExecConfig(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_api_ExecConfig_To_v1_ExecConfig(ж<api.ExecConfig> Ꮡin, ref ExecConfig @out, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();

    @out.Command = @in.Command;
    @out.Args = ~Ꮡin.ᏑArgs;
    @out.Env = ~Ꮡin.ᏑEnv.Reinterpret<slice<api.ExecEnvVar>, slice<ExecEnvVar>>();
    @out.APIVersion = @in.APIVersion;
    @out.InstallHint = @in.InstallHint;
    @out.ProvideClusterInfo = @in.ProvideClusterInfo;
    @out.InteractiveMode = (ExecInteractiveMode)(@string)@in.InteractiveMode;
    return default;
}

public static error Convert_api_ExecConfig_To_v1_ExecConfig(ж<api.ExecConfig> @in, ж<ExecConfig> @out, conversion.Scope s) {
    return autoConvert_api_ExecConfig_To_v1_ExecConfig(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_v1_ExecEnvVar_To_api_ExecEnvVar(ж<ExecEnvVar> @in, ref api.ExecEnvVar @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<ExecEnvVar, api.ExecEnvVar>();
    return default;
}

public static error Convert_v1_ExecEnvVar_To_api_ExecEnvVar(ж<ExecEnvVar> @in, ж<api.ExecEnvVar> @out, conversion.Scope s) {
    return autoConvert_v1_ExecEnvVar_To_api_ExecEnvVar(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_api_ExecEnvVar_To_v1_ExecEnvVar(ж<api.ExecEnvVar> @in, ref ExecEnvVar @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<api.ExecEnvVar, ExecEnvVar>();
    return default;
}

public static error Convert_api_ExecEnvVar_To_v1_ExecEnvVar(ж<api.ExecEnvVar> @in, ж<ExecEnvVar> @out, conversion.Scope s) {
    return autoConvert_api_ExecEnvVar_To_v1_ExecEnvVar(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_v1_Preferences_To_api_Preferences(ж<Preferences> Ꮡin, ж<api.Preferences> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Colors = @in.Colors;
    var err = Convert_Slice_v1_NamedExtension_To_Map_string_To_runtime_Object(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
        return err;
    }
    return default;
}

public static error Convert_v1_Preferences_To_api_Preferences(ж<Preferences> @in, ж<api.Preferences> @out, conversion.Scope s) {
    return autoConvert_v1_Preferences_To_api_Preferences(@in, @out, s);
}

internal static error autoConvert_api_Preferences_To_v1_Preferences(ж<api.Preferences> Ꮡin, ж<Preferences> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Colors = @in.Colors;
    var err = Convert_Map_string_To_runtime_Object_To_Slice_v1_NamedExtension(Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions, s); if (err != nil) {
        return err;
    }
    return default;
}

public static error Convert_api_Preferences_To_v1_Preferences(ж<api.Preferences> @in, ж<Preferences> @out, conversion.Scope s) {
    return autoConvert_api_Preferences_To_v1_Preferences(@in, @out, s);
}

} // end v1_package

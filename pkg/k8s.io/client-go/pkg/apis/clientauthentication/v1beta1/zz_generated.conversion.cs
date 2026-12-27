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

namespace go.k8s.io.client_go.pkg.apis.clientauthentication;

using @unsafe = unsafe_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using clientauthentication = global::go.k8s.io.client_go.pkg.apis.clientauthentication_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1beta1_package {

internal static void initΔ1() {
    localSchemeBuilder.Register(RegisterConversions);
}

public static error RegisterConversions(ж<runtime.Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddGeneratedConversionFunc((ж<Cluster>)nil, (ж<clientauthentication.Cluster>)nil, [GoFunc("RegisterConversions.func1")] (any a, any b, conversion.Scope scope) => Convert_v1beta1_Cluster_To_clientauthentication_Cluster(a._<ж<Cluster>>(), b._<ж<clientauthentication.Cluster>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<clientauthentication.Cluster>)nil, (ж<Cluster>)nil, [GoFunc("RegisterConversions.func2")] (any a, any b, conversion.Scope scope) => Convert_clientauthentication_Cluster_To_v1beta1_Cluster(a._<ж<clientauthentication.Cluster>>(), b._<ж<Cluster>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<ExecCredential>)nil, (ж<clientauthentication.ExecCredential>)nil, [GoFunc("RegisterConversions.func3")] (any a, any b, conversion.Scope scope) => Convert_v1beta1_ExecCredential_To_clientauthentication_ExecCredential(a._<ж<ExecCredential>>(), b._<ж<clientauthentication.ExecCredential>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<clientauthentication.ExecCredential>)nil, (ж<ExecCredential>)nil, [GoFunc("RegisterConversions.func4")] (any a, any b, conversion.Scope scope) => Convert_clientauthentication_ExecCredential_To_v1beta1_ExecCredential(a._<ж<clientauthentication.ExecCredential>>(), b._<ж<ExecCredential>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<ExecCredentialSpec>)nil, (ж<clientauthentication.ExecCredentialSpec>)nil, [GoFunc("RegisterConversions.func5")] (any a, any b, conversion.Scope scope) => Convert_v1beta1_ExecCredentialSpec_To_clientauthentication_ExecCredentialSpec(a._<ж<ExecCredentialSpec>>(), b._<ж<clientauthentication.ExecCredentialSpec>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<clientauthentication.ExecCredentialSpec>)nil, (ж<ExecCredentialSpec>)nil, [GoFunc("RegisterConversions.func6")] (any a, any b, conversion.Scope scope) => Convert_clientauthentication_ExecCredentialSpec_To_v1beta1_ExecCredentialSpec(a._<ж<clientauthentication.ExecCredentialSpec>>(), b._<ж<ExecCredentialSpec>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<ExecCredentialStatus>)nil, (ж<clientauthentication.ExecCredentialStatus>)nil, [GoFunc("RegisterConversions.func7")] (any a, any b, conversion.Scope scope) => Convert_v1beta1_ExecCredentialStatus_To_clientauthentication_ExecCredentialStatus(a._<ж<ExecCredentialStatus>>(), b._<ж<clientauthentication.ExecCredentialStatus>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<clientauthentication.ExecCredentialStatus>)nil, (ж<ExecCredentialStatus>)nil, [GoFunc("RegisterConversions.func8")] (any a, any b, conversion.Scope scope) => Convert_clientauthentication_ExecCredentialStatus_To_v1beta1_ExecCredentialStatus(a._<ж<clientauthentication.ExecCredentialStatus>>(), b._<ж<ExecCredentialStatus>>(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error autoConvert_v1beta1_Cluster_To_clientauthentication_Cluster(ж<Cluster> Ꮡin, ж<clientauthentication.Cluster> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Server = @in.Server;
    @out.TLSServerName = @in.TLSServerName;
    @out.InsecureSkipTLSVerify = @in.InsecureSkipTLSVerify;
    @out.CertificateAuthorityData = ~Ꮡin.ᏑCertificateAuthorityData;
    @out.ProxyURL = @in.ProxyURL;
    @out.DisableCompression = @in.DisableCompression;
    var err = runtime.Convert_runtime_RawExtension_To_runtime_Object(Ꮡin.ᏑConfig, Ꮡout.ᏑConfig, s); if (err != nil) {
        return err;
    }
    return default;
}

public static error Convert_v1beta1_Cluster_To_clientauthentication_Cluster(ж<Cluster> @in, ж<clientauthentication.Cluster> @out, conversion.Scope s) {
    return autoConvert_v1beta1_Cluster_To_clientauthentication_Cluster(@in, @out, s);
}

internal static error autoConvert_clientauthentication_Cluster_To_v1beta1_Cluster(ж<clientauthentication.Cluster> Ꮡin, ж<Cluster> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Server = @in.Server;
    @out.TLSServerName = @in.TLSServerName;
    @out.InsecureSkipTLSVerify = @in.InsecureSkipTLSVerify;
    @out.CertificateAuthorityData = ~Ꮡin.ᏑCertificateAuthorityData;
    @out.ProxyURL = @in.ProxyURL;
    @out.DisableCompression = @in.DisableCompression;
    var err = runtime.Convert_runtime_Object_To_runtime_RawExtension(Ꮡin.ᏑConfig, Ꮡout.ᏑConfig, s); if (err != nil) {
        return err;
    }
    return default;
}

public static error Convert_clientauthentication_Cluster_To_v1beta1_Cluster(ж<clientauthentication.Cluster> @in, ж<Cluster> @out, conversion.Scope s) {
    return autoConvert_clientauthentication_Cluster_To_v1beta1_Cluster(@in, @out, s);
}

internal static error autoConvert_v1beta1_ExecCredential_To_clientauthentication_ExecCredential(ж<ExecCredential> Ꮡin, ж<clientauthentication.ExecCredential> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    var err = Convert_v1beta1_ExecCredentialSpec_To_clientauthentication_ExecCredentialSpec(Ꮡin.ᏑSpec, Ꮡout.ᏑSpec, s); if (err != nil) {
        return err;
    }
    @out.Status = @in.Status.Reinterpret<ExecCredentialStatus, clientauthentication.ExecCredentialStatus>();
    return default;
}

public static error Convert_v1beta1_ExecCredential_To_clientauthentication_ExecCredential(ж<ExecCredential> @in, ж<clientauthentication.ExecCredential> @out, conversion.Scope s) {
    return autoConvert_v1beta1_ExecCredential_To_clientauthentication_ExecCredential(@in, @out, s);
}

internal static error autoConvert_clientauthentication_ExecCredential_To_v1beta1_ExecCredential(ж<clientauthentication.ExecCredential> Ꮡin, ж<ExecCredential> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    var err = Convert_clientauthentication_ExecCredentialSpec_To_v1beta1_ExecCredentialSpec(Ꮡin.ᏑSpec, Ꮡout.ᏑSpec, s); if (err != nil) {
        return err;
    }
    @out.Status = @in.Status.Reinterpret<clientauthentication.ExecCredentialStatus, ExecCredentialStatus>();
    return default;
}

public static error Convert_clientauthentication_ExecCredential_To_v1beta1_ExecCredential(ж<clientauthentication.ExecCredential> @in, ж<ExecCredential> @out, conversion.Scope s) {
    return autoConvert_clientauthentication_ExecCredential_To_v1beta1_ExecCredential(@in, @out, s);
}

internal static error autoConvert_v1beta1_ExecCredentialSpec_To_clientauthentication_ExecCredentialSpec(ж<ExecCredentialSpec> Ꮡin, ж<clientauthentication.ExecCredentialSpec> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (@in.Cluster != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCluster, Ꮡout.ᏑCluster);
        outΔ1.ValueSlot = @new<clientauthentication.Cluster>();
        var err = Convert_v1beta1_Cluster_To_clientauthentication_Cluster(inΔ1.ValueSlot, outΔ1.ValueSlot, s); if (err != nil) {
            return err;
        }
    } else {
        @out.Cluster = default;
    }
    @out.Interactive = @in.Interactive;
    return default;
}

public static error Convert_v1beta1_ExecCredentialSpec_To_clientauthentication_ExecCredentialSpec(ж<ExecCredentialSpec> @in, ж<clientauthentication.ExecCredentialSpec> @out, conversion.Scope s) {
    return autoConvert_v1beta1_ExecCredentialSpec_To_clientauthentication_ExecCredentialSpec(@in, @out, s);
}

internal static error autoConvert_clientauthentication_ExecCredentialSpec_To_v1beta1_ExecCredentialSpec(ж<clientauthentication.ExecCredentialSpec> Ꮡin, ж<ExecCredentialSpec> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Interactive = @in.Interactive;
    if (@in.Cluster != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCluster, Ꮡout.ᏑCluster);
        outΔ1.ValueSlot = @new<Cluster>();
        var err = Convert_clientauthentication_Cluster_To_v1beta1_Cluster(inΔ1.ValueSlot, outΔ1.ValueSlot, s); if (err != nil) {
            return err;
        }
    } else {
        @out.Cluster = default;
    }
    return default;
}

public static error Convert_clientauthentication_ExecCredentialSpec_To_v1beta1_ExecCredentialSpec(ж<clientauthentication.ExecCredentialSpec> @in, ж<ExecCredentialSpec> @out, conversion.Scope s) {
    return autoConvert_clientauthentication_ExecCredentialSpec_To_v1beta1_ExecCredentialSpec(@in, @out, s);
}

internal static error autoConvert_v1beta1_ExecCredentialStatus_To_clientauthentication_ExecCredentialStatus(ж<ExecCredentialStatus> @in, ref clientauthentication.ExecCredentialStatus @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<ExecCredentialStatus, clientauthentication.ExecCredentialStatus>();
    return default;
}

public static error Convert_v1beta1_ExecCredentialStatus_To_clientauthentication_ExecCredentialStatus(ж<ExecCredentialStatus> @in, ж<clientauthentication.ExecCredentialStatus> @out, conversion.Scope s) {
    return autoConvert_v1beta1_ExecCredentialStatus_To_clientauthentication_ExecCredentialStatus(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_clientauthentication_ExecCredentialStatus_To_v1beta1_ExecCredentialStatus(ж<clientauthentication.ExecCredentialStatus> @in, ref ExecCredentialStatus @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<clientauthentication.ExecCredentialStatus, ExecCredentialStatus>();
    return default;
}

public static error Convert_clientauthentication_ExecCredentialStatus_To_v1beta1_ExecCredentialStatus(ж<clientauthentication.ExecCredentialStatus> @in, ж<ExecCredentialStatus> @out, conversion.Scope s) {
    return autoConvert_clientauthentication_ExecCredentialStatus_To_v1beta1_ExecCredentialStatus(@in, ref (@out).DerefOrNull(), s);
}

} // end v1beta1_package

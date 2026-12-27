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

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<AuthInfo> Ꮡin, ж<AuthInfo> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ClientCertificateData != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑClientCertificateData, Ꮡout.ᏑClientCertificateData);
        outΔ1.ValueSlot = new slice<byte>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.ClientKeyData != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑClientKeyData, Ꮡout.ᏑClientKeyData);
        outΔ2.ValueSlot = new slice<byte>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.ImpersonateGroups != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑImpersonateGroups, Ꮡout.ᏑImpersonateGroups);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.ImpersonateUserExtra != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑImpersonateUserExtra, Ꮡout.ᏑImpersonateUserExtra);
        outΔ4.ValueSlot = new map<@string, slice<@string>>(len(inΔ4.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ4.ValueSlot) {
            ref var val = ref heap<slice<@string>>(out var Ꮡval);
            val = vᴛ1;

            ref var outVal = ref heap<slice<@string>>(out var ᏑoutVal);
            if (val == nil) {
                (outΔ4.ValueSlot)[key] = default;
            } else {
                var (inΔ5, outΔ5) = (Ꮡval, ᏑoutVal);
                outΔ5.ValueSlot = new slice<@string>(len(inΔ5.ValueSlot));
                copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
            }
            (outΔ4.ValueSlot)[key] = outVal;
        }
    }
    if (@in.AuthProvider != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑAuthProvider, Ꮡout.ᏑAuthProvider);
        outΔ6.ValueSlot = @new<AuthProviderConfig>();
        (inΔ6.ValueSlot).DeepCopyInto(outΔ6.ValueSlot);
    }
    if (@in.Exec != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑExec, Ꮡout.ᏑExec);
        outΔ7.ValueSlot = @new<ExecConfig>();
        (inΔ7.ValueSlot).DeepCopyInto(outΔ7.ValueSlot);
    }
    if (@in.Extensions != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions);
        outΔ8.ValueSlot = new slice<NamedExtension>(len(inΔ8.ValueSlot));
        foreach (var i in range(len(inΔ8.ValueSlot))) {
            Ꮡ((inΔ8.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ8.ValueSlot), i));
        }
    }
    return;
}

internal static ж<AuthInfo> DeepCopy⁔(/*this*/ ж<AuthInfo> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AuthInfo>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<AuthProviderConfig> Ꮡin, ж<AuthProviderConfig> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Config != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConfig, Ꮡout.ᏑConfig);
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    return;
}

internal static ж<AuthProviderConfig> DeepCopy⁔(/*this*/ ж<AuthProviderConfig> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AuthProviderConfig>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Cluster> Ꮡin, ж<Cluster> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CertificateAuthorityData != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCertificateAuthorityData, Ꮡout.ᏑCertificateAuthorityData);
        outΔ1.ValueSlot = new slice<byte>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Extensions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions);
        outΔ2.ValueSlot = new slice<NamedExtension>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<Cluster> DeepCopy⁔(/*this*/ ж<Cluster> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Cluster>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Config> Ꮡin, ж<Config> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑPreferences.DeepCopyInto(Ꮡout.ᏑPreferences);
    if (@in.Clusters != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑClusters, Ꮡout.ᏑClusters);
        outΔ1.ValueSlot = new slice<NamedCluster>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.AuthInfos != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAuthInfos, Ꮡout.ᏑAuthInfos);
        outΔ2.ValueSlot = new slice<NamedAuthInfo>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.Contexts != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑContexts, Ꮡout.ᏑContexts);
        outΔ3.ValueSlot = new slice<NamedContext>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.Extensions != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions);
        outΔ4.ValueSlot = new slice<NamedExtension>(len(inΔ4.ValueSlot));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    return;
}

internal static ж<Config> DeepCopy⁔(/*this*/ ж<Config> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Config>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Config> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ConfigжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Context> Ꮡin, ж<Context> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Extensions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions);
        outΔ1.ValueSlot = new slice<NamedExtension>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<Context> DeepCopy⁔(/*this*/ ж<Context> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Context>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExecConfig> Ꮡin, ж<ExecConfig> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Args != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑArgs, Ꮡout.ᏑArgs);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Env != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑEnv, Ꮡout.ᏑEnv);
        outΔ2.ValueSlot = new slice<ExecEnvVar>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<ExecConfig> DeepCopy⁔(/*this*/ ж<ExecConfig> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExecConfig>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ExecEnvVar @in, ж<ExecEnvVar> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ExecEnvVar> DeepCopy⁔(/*this*/ ж<ExecEnvVar> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExecEnvVar>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NamedAuthInfo> Ꮡin, ж<NamedAuthInfo> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑAuthInfo.DeepCopyInto(Ꮡout.ᏑAuthInfo);
    return;
}

internal static ж<NamedAuthInfo> DeepCopy⁔(/*this*/ ж<NamedAuthInfo> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NamedAuthInfo>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NamedCluster> Ꮡin, ж<NamedCluster> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑCluster.DeepCopyInto(Ꮡout.ᏑCluster);
    return;
}

internal static ж<NamedCluster> DeepCopy⁔(/*this*/ ж<NamedCluster> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NamedCluster>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NamedContext> Ꮡin, ж<NamedContext> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑContext.DeepCopyInto(Ꮡout.ᏑContext);
    return;
}

internal static ж<NamedContext> DeepCopy⁔(/*this*/ ж<NamedContext> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NamedContext>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NamedExtension> Ꮡin, ж<NamedExtension> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑExtension.DeepCopyInto(Ꮡout.ᏑExtension);
    return;
}

internal static ж<NamedExtension> DeepCopy⁔(/*this*/ ж<NamedExtension> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NamedExtension>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Preferences> Ꮡin, ж<Preferences> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Extensions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExtensions, Ꮡout.ᏑExtensions);
        outΔ1.ValueSlot = new slice<NamedExtension>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<Preferences> DeepCopy⁔(/*this*/ ж<Preferences> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Preferences>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1_package

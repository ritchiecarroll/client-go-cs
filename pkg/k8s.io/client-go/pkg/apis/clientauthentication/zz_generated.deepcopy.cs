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

namespace go.k8s.io.client_go.pkg.apis;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class clientauthentication_package {

internal static partial void DeepCopyInto⁔(/*this*/ ж<Cluster> Ꮡin, ж<Cluster> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CertificateAuthorityData != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCertificateAuthorityData, Ꮡout.ᏑCertificateAuthorityData);
        outΔ1.ValueSlot = new slice<byte>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Config != nil) {
        @out.Config = @in.Config.DeepCopyObject();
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

internal static void DeepCopyInto⁔(/*this*/ ж<ExecCredential> Ꮡin, ж<ExecCredential> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    if (@in.Status != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑStatus, Ꮡout.ᏑStatus);
        outΔ1.ValueSlot = @new<ExecCredentialStatus>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<ExecCredential> DeepCopy⁔(/*this*/ ж<ExecCredential> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExecCredential>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ExecCredential> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ExecCredentialжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExecCredentialSpec> Ꮡin, ж<ExecCredentialSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Cluster != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCluster, Ꮡout.ᏑCluster);
        outΔ1.ValueSlot = @new<Cluster>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<ExecCredentialSpec> DeepCopy⁔(/*this*/ ж<ExecCredentialSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExecCredentialSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExecCredentialStatus> Ꮡin, ж<ExecCredentialStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ExpirationTimestamp != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExpirationTimestamp, Ꮡout.ᏑExpirationTimestamp);
        outΔ1.ValueSlot = (inΔ1.ValueSlot).DeepCopy();
    }
    return;
}

internal static ж<ExecCredentialStatus> DeepCopy⁔(/*this*/ ж<ExecCredentialStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExecCredentialStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end clientauthentication_package

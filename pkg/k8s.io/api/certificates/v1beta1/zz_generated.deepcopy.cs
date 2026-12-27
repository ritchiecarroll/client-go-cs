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

namespace go.k8s.io.api.certificates;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1beta1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<CertificateSigningRequest> Ꮡin, ж<CertificateSigningRequest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<CertificateSigningRequest> DeepCopy⁔(/*this*/ ж<CertificateSigningRequest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CertificateSigningRequest>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CertificateSigningRequest> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CertificateSigningRequestжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref CertificateSigningRequestCondition @in, ж<CertificateSigningRequestCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastUpdateTime.DeepCopyInto(Ꮡout.ᏑLastUpdateTime);
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<CertificateSigningRequestCondition> DeepCopy⁔(/*this*/ ж<CertificateSigningRequestCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CertificateSigningRequestCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CertificateSigningRequestList> Ꮡin, ж<CertificateSigningRequestList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<CertificateSigningRequest>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CertificateSigningRequestList> DeepCopy⁔(/*this*/ ж<CertificateSigningRequestList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CertificateSigningRequestList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CertificateSigningRequestList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CertificateSigningRequestListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CertificateSigningRequestSpec> Ꮡin, ж<CertificateSigningRequestSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Request != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequest, Ꮡout.ᏑRequest);
        outΔ1.ValueSlot = new slice<byte>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.SignerName != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSignerName, Ꮡout.ᏑSignerName);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.ExpirationSeconds != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑExpirationSeconds, Ꮡout.ᏑExpirationSeconds);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.Usages != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑUsages, Ꮡout.ᏑUsages);
        outΔ4.ValueSlot = new slice<KeyUsage>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    if (@in.Groups != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑGroups, Ꮡout.ᏑGroups);
        outΔ5.ValueSlot = new slice<@string>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    if (@in.Extra != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑExtra, Ꮡout.ᏑExtra);
        outΔ6.ValueSlot = new map<@string, ExtraValue>(len(inΔ6.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ6.ValueSlot) {
            ref var val = ref heap<ExtraValue>(out var Ꮡval);
            val = vᴛ1;

            ref var outVal = ref heap<slice<@string>>(out var ᏑoutVal);
            if (val == nil) {
                (outΔ6.ValueSlot)[key] = default;
            } else {
                var (inΔ7, outΔ7) = (Ꮡval, ᏑoutVal);
                outΔ7.ValueSlot = new ExtraValue(len(inΔ7.ValueSlot));
                copy(outΔ7.ValueSlot, inΔ7.ValueSlot);
            }
            (outΔ6.ValueSlot)[key] = outVal;
        }
    }
    return;
}

internal static ж<CertificateSigningRequestSpec> DeepCopy⁔(/*this*/ ж<CertificateSigningRequestSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CertificateSigningRequestSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CertificateSigningRequestStatus> Ꮡin, ж<CertificateSigningRequestStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<CertificateSigningRequestCondition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Certificate != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑCertificate, Ꮡout.ᏑCertificate);
        outΔ2.ValueSlot = new slice<byte>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<CertificateSigningRequestStatus> DeepCopy⁔(/*this*/ ж<CertificateSigningRequestStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CertificateSigningRequestStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ClusterTrustBundle> Ꮡin, ж<ClusterTrustBundle> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @out.Spec = @in.Spec;
    return;
}

internal static ж<ClusterTrustBundle> DeepCopy⁔(/*this*/ ж<ClusterTrustBundle> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterTrustBundle>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ClusterTrustBundle> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ClusterTrustBundleжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ClusterTrustBundleList> Ꮡin, ж<ClusterTrustBundleList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ClusterTrustBundle>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ClusterTrustBundleList> DeepCopy⁔(/*this*/ ж<ClusterTrustBundleList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterTrustBundleList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ClusterTrustBundleList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ClusterTrustBundleListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ClusterTrustBundleSpec @in, ж<ClusterTrustBundleSpec> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ClusterTrustBundleSpec> DeepCopy⁔(/*this*/ ж<ClusterTrustBundleSpec> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterTrustBundleSpec>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ExtraValue @inʗp, ж<ExtraValue> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();
    ref var @in = ref heap(@inʗp, out var Ꮡin);

    {
        var inΔ1 = Ꮡin;
        @out = new ExtraValue(len(inΔ1.ValueSlot));
        copy(@out, inΔ1.ValueSlot);
        return;
    }
}

internal static ExtraValue DeepCopy⁔(/*this*/ ExtraValue @in) {
    if (@in == nil) {
        return default;
    }
    var @out = @new<ExtraValue>();
    @in.DeepCopyInto(@out);
    return @out.ValueSlot;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodCertificateRequest> Ꮡin, ж<PodCertificateRequest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<PodCertificateRequest> DeepCopy⁔(/*this*/ ж<PodCertificateRequest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodCertificateRequest>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodCertificateRequest> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodCertificateRequestжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodCertificateRequestList> Ꮡin, ж<PodCertificateRequestList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<PodCertificateRequest>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodCertificateRequestList> DeepCopy⁔(/*this*/ ж<PodCertificateRequestList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodCertificateRequestList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodCertificateRequestList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodCertificateRequestListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodCertificateRequestSpec> Ꮡin, ж<PodCertificateRequestSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MaxExpirationSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMaxExpirationSeconds, Ꮡout.ᏑMaxExpirationSeconds);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.PKIXPublicKey != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPKIXPublicKey, Ꮡout.ᏑPKIXPublicKey);
        outΔ2.ValueSlot = new slice<byte>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.ProofOfPossession != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑProofOfPossession, Ꮡout.ᏑProofOfPossession);
        outΔ3.ValueSlot = new slice<byte>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.StubPKCS10Request != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑStubPKCS10Request, Ꮡout.ᏑStubPKCS10Request);
        outΔ4.ValueSlot = new slice<byte>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    if (@in.UnverifiedUserAnnotations != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑUnverifiedUserAnnotations, Ꮡout.ᏑUnverifiedUserAnnotations);
        outΔ5.ValueSlot = new map<@string, @string>(len(inΔ5.ValueSlot));
        foreach (var (key, val) in inΔ5.ValueSlot) {
            (outΔ5.ValueSlot)[key] = val;
        }
    }
    return;
}

internal static ж<PodCertificateRequestSpec> DeepCopy⁔(/*this*/ ж<PodCertificateRequestSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodCertificateRequestSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodCertificateRequestStatus> Ꮡin, ж<PodCertificateRequestStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<v1.Condition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.NotBefore != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNotBefore, Ꮡout.ᏑNotBefore);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    if (@in.BeginRefreshAt != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑBeginRefreshAt, Ꮡout.ᏑBeginRefreshAt);
        outΔ3.ValueSlot = (inΔ3.ValueSlot).DeepCopy();
    }
    if (@in.NotAfter != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNotAfter, Ꮡout.ᏑNotAfter);
        outΔ4.ValueSlot = (inΔ4.ValueSlot).DeepCopy();
    }
    return;
}

internal static ж<PodCertificateRequestStatus> DeepCopy⁔(/*this*/ ж<PodCertificateRequestStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodCertificateRequestStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1beta1_package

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

namespace go.k8s.io.api.admission;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.api.authentication;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.api.authentication.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<AdmissionRequest> Ꮡin, ж<AdmissionRequest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Kind = @in.Kind;
    @out.Resource = @in.Resource;
    if (@in.RequestKind != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequestKind, Ꮡout.ᏑRequestKind);
        outΔ1.ValueSlot = @new<metav1.GroupVersionKind>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.RequestResource != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRequestResource, Ꮡout.ᏑRequestResource);
        outΔ2.ValueSlot = @new<metav1.GroupVersionResource>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    Ꮡin.ᏑUserInfo.DeepCopyInto(Ꮡout.ᏑUserInfo);
    Ꮡin.ᏑObject.DeepCopyInto(Ꮡout.ᏑObject);
    Ꮡin.ᏑOldObject.DeepCopyInto(Ꮡout.ᏑOldObject);
    if (@in.DryRun != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDryRun, Ꮡout.ᏑDryRun);
        outΔ3.ValueSlot = @new<bool>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    Ꮡin.ᏑOptions.DeepCopyInto(Ꮡout.ᏑOptions);
    return;
}

internal static ж<AdmissionRequest> DeepCopy⁔(/*this*/ ж<AdmissionRequest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AdmissionRequest>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<AdmissionResponse> Ꮡin, ж<AdmissionResponse> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Result != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResult, Ꮡout.ᏑResult);
        outΔ1.ValueSlot = @new<metav1.Status>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Patch != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPatch, Ꮡout.ᏑPatch);
        outΔ2.ValueSlot = new slice<byte>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.PatchType != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPatchType, Ꮡout.ᏑPatchType);
        outΔ3.ValueSlot = @new<PatchType>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.AuditAnnotations != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑAuditAnnotations, Ꮡout.ᏑAuditAnnotations);
        outΔ4.ValueSlot = new map<@string, @string>(len(inΔ4.ValueSlot));
        foreach (var (key, val) in inΔ4.ValueSlot) {
            (outΔ4.ValueSlot)[key] = val;
        }
    }
    if (@in.Warnings != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑWarnings, Ꮡout.ᏑWarnings);
        outΔ5.ValueSlot = new slice<@string>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    return;
}

internal static ж<AdmissionResponse> DeepCopy⁔(/*this*/ ж<AdmissionResponse> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AdmissionResponse>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<AdmissionReview> Ꮡin, ж<AdmissionReview> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Request != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequest, Ꮡout.ᏑRequest);
        outΔ1.ValueSlot = @new<AdmissionRequest>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Response != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResponse, Ꮡout.ᏑResponse);
        outΔ2.ValueSlot = @new<AdmissionResponse>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<AdmissionReview> DeepCopy⁔(/*this*/ ж<AdmissionReview> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AdmissionReview>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<AdmissionReview> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new AdmissionReviewжObject(c);
    }
    return default;
}

} // end v1_package

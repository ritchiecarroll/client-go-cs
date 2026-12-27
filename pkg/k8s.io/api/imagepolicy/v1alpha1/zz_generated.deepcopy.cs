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

namespace go.k8s.io.api.imagepolicy;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<ImageReview> Ꮡin, ж<ImageReview> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<ImageReview> DeepCopy⁔(/*this*/ ж<ImageReview> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ImageReview>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ImageReview> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ImageReviewжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ImageReviewContainerSpec @in, ж<ImageReviewContainerSpec> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ImageReviewContainerSpec> DeepCopy⁔(/*this*/ ж<ImageReviewContainerSpec> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ImageReviewContainerSpec>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ImageReviewSpec> Ꮡin, ж<ImageReviewSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Containers != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑContainers, Ꮡout.ᏑContainers);
        outΔ1.ValueSlot = new slice<ImageReviewContainerSpec>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Annotations != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAnnotations, Ꮡout.ᏑAnnotations);
        outΔ2.ValueSlot = new map<@string, @string>(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            (outΔ2.ValueSlot)[key] = val;
        }
    }
    return;
}

internal static ж<ImageReviewSpec> DeepCopy⁔(/*this*/ ж<ImageReviewSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ImageReviewSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ImageReviewStatus> Ꮡin, ж<ImageReviewStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.AuditAnnotations != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAuditAnnotations, Ꮡout.ᏑAuditAnnotations);
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    return;
}

internal static ж<ImageReviewStatus> DeepCopy⁔(/*this*/ ж<ImageReviewStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ImageReviewStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1alpha1_package

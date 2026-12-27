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

namespace go.k8s.io.api.authentication;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.api.authentication;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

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

internal static void DeepCopyInto⁔(/*this*/ ж<SelfSubjectReview> Ꮡin, ж<SelfSubjectReview> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<SelfSubjectReview> DeepCopy⁔(/*this*/ ж<SelfSubjectReview> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SelfSubjectReview>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<SelfSubjectReview> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new SelfSubjectReviewжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SelfSubjectReviewStatus> Ꮡin, ж<SelfSubjectReviewStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑUserInfo.DeepCopyInto(Ꮡout.ᏑUserInfo);
    return;
}

internal static ж<SelfSubjectReviewStatus> DeepCopy⁔(/*this*/ ж<SelfSubjectReviewStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SelfSubjectReviewStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TokenReview> Ꮡin, ж<TokenReview> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<TokenReview> DeepCopy⁔(/*this*/ ж<TokenReview> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TokenReview>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<TokenReview> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new TokenReviewжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TokenReviewSpec> Ꮡin, ж<TokenReviewSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Audiences != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAudiences, Ꮡout.ᏑAudiences);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<TokenReviewSpec> DeepCopy⁔(/*this*/ ж<TokenReviewSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TokenReviewSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TokenReviewStatus> Ꮡin, ж<TokenReviewStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑUser.DeepCopyInto(Ꮡout.ᏑUser);
    if (@in.Audiences != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAudiences, Ꮡout.ᏑAudiences);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<TokenReviewStatus> DeepCopy⁔(/*this*/ ж<TokenReviewStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TokenReviewStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<UserInfo> Ꮡin, ж<UserInfo> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Groups != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑGroups, Ꮡout.ᏑGroups);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Extra != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑExtra, Ꮡout.ᏑExtra);
        outΔ2.ValueSlot = new map<@string, ExtraValue>(len(inΔ2.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ2.ValueSlot) {
            ref var val = ref heap<ExtraValue>(out var Ꮡval);
            val = vᴛ1;

            ref var outVal = ref heap<slice<@string>>(out var ᏑoutVal);
            if (val == nil) {
                (outΔ2.ValueSlot)[key] = default;
            } else {
                var (inΔ3, outΔ3) = (Ꮡval, ᏑoutVal);
                outΔ3.ValueSlot = new ExtraValue(len(inΔ3.ValueSlot));
                copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
            }
            (outΔ2.ValueSlot)[key] = outVal;
        }
    }
    return;
}

internal static ж<UserInfo> DeepCopy⁔(/*this*/ ж<UserInfo> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<UserInfo>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1beta1_package

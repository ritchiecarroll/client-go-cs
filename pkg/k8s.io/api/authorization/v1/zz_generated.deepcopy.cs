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

namespace go.k8s.io.api.authorization;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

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

internal static void DeepCopyInto⁔(/*this*/ ж<FieldSelectorAttributes> Ꮡin, ж<FieldSelectorAttributes> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Requirements != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequirements, Ꮡout.ᏑRequirements);
        outΔ1.ValueSlot = new slice<metav1.FieldSelectorRequirement>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<FieldSelectorAttributes> DeepCopy⁔(/*this*/ ж<FieldSelectorAttributes> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FieldSelectorAttributes>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LabelSelectorAttributes> Ꮡin, ж<LabelSelectorAttributes> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Requirements != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequirements, Ꮡout.ᏑRequirements);
        outΔ1.ValueSlot = new slice<metav1.LabelSelectorRequirement>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<LabelSelectorAttributes> DeepCopy⁔(/*this*/ ж<LabelSelectorAttributes> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LabelSelectorAttributes>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LocalSubjectAccessReview> Ꮡin, ж<LocalSubjectAccessReview> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    @out.Status = @in.Status;
    return;
}

internal static ж<LocalSubjectAccessReview> DeepCopy⁔(/*this*/ ж<LocalSubjectAccessReview> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LocalSubjectAccessReview>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<LocalSubjectAccessReview> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new LocalSubjectAccessReviewжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref NonResourceAttributes @in, ж<NonResourceAttributes> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<NonResourceAttributes> DeepCopy⁔(/*this*/ ж<NonResourceAttributes> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NonResourceAttributes>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NonResourceRule> Ꮡin, ж<NonResourceRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Verbs != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVerbs, Ꮡout.ᏑVerbs);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.NonResourceURLs != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNonResourceURLs, Ꮡout.ᏑNonResourceURLs);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<NonResourceRule> DeepCopy⁔(/*this*/ ж<NonResourceRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NonResourceRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceAttributes> Ꮡin, ж<ResourceAttributes> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.FieldSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑFieldSelector, Ꮡout.ᏑFieldSelector);
        outΔ1.ValueSlot = @new<FieldSelectorAttributes>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.LabelSelector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑLabelSelector, Ꮡout.ᏑLabelSelector);
        outΔ2.ValueSlot = @new<LabelSelectorAttributes>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<ResourceAttributes> DeepCopy⁔(/*this*/ ж<ResourceAttributes> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceAttributes>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceRule> Ꮡin, ж<ResourceRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Verbs != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVerbs, Ꮡout.ᏑVerbs);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.APIGroups != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAPIGroups, Ꮡout.ᏑAPIGroups);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.Resources != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑResources, Ꮡout.ᏑResources);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.ResourceNames != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑResourceNames, Ꮡout.ᏑResourceNames);
        outΔ4.ValueSlot = new slice<@string>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    return;
}

internal static ж<ResourceRule> DeepCopy⁔(/*this*/ ж<ResourceRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SelfSubjectAccessReview> Ꮡin, ж<SelfSubjectAccessReview> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    @out.Status = @in.Status;
    return;
}

internal static ж<SelfSubjectAccessReview> DeepCopy⁔(/*this*/ ж<SelfSubjectAccessReview> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SelfSubjectAccessReview>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<SelfSubjectAccessReview> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new SelfSubjectAccessReviewжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SelfSubjectAccessReviewSpec> Ꮡin, ж<SelfSubjectAccessReviewSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceAttributes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceAttributes, Ꮡout.ᏑResourceAttributes);
        outΔ1.ValueSlot = @new<ResourceAttributes>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.NonResourceAttributes != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNonResourceAttributes, Ꮡout.ᏑNonResourceAttributes);
        outΔ2.ValueSlot = @new<NonResourceAttributes>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<SelfSubjectAccessReviewSpec> DeepCopy⁔(/*this*/ ж<SelfSubjectAccessReviewSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SelfSubjectAccessReviewSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SelfSubjectRulesReview> Ꮡin, ж<SelfSubjectRulesReview> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @out.Spec = @in.Spec;
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<SelfSubjectRulesReview> DeepCopy⁔(/*this*/ ж<SelfSubjectRulesReview> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SelfSubjectRulesReview>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<SelfSubjectRulesReview> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new SelfSubjectRulesReviewжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref SelfSubjectRulesReviewSpec @in, ж<SelfSubjectRulesReviewSpec> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<SelfSubjectRulesReviewSpec> DeepCopy⁔(/*this*/ ж<SelfSubjectRulesReviewSpec> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SelfSubjectRulesReviewSpec>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SubjectAccessReview> Ꮡin, ж<SubjectAccessReview> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    @out.Status = @in.Status;
    return;
}

internal static ж<SubjectAccessReview> DeepCopy⁔(/*this*/ ж<SubjectAccessReview> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SubjectAccessReview>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<SubjectAccessReview> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new SubjectAccessReviewжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SubjectAccessReviewSpec> Ꮡin, ж<SubjectAccessReviewSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceAttributes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceAttributes, Ꮡout.ᏑResourceAttributes);
        outΔ1.ValueSlot = @new<ResourceAttributes>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.NonResourceAttributes != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNonResourceAttributes, Ꮡout.ᏑNonResourceAttributes);
        outΔ2.ValueSlot = @new<NonResourceAttributes>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Groups != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑGroups, Ꮡout.ᏑGroups);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.Extra != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑExtra, Ꮡout.ᏑExtra);
        outΔ4.ValueSlot = new map<@string, ExtraValue>(len(inΔ4.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ4.ValueSlot) {
            ref var val = ref heap<ExtraValue>(out var Ꮡval);
            val = vᴛ1;

            ref var outVal = ref heap<slice<@string>>(out var ᏑoutVal);
            if (val == nil) {
                (outΔ4.ValueSlot)[key] = default;
            } else {
                var (inΔ5, outΔ5) = (Ꮡval, ᏑoutVal);
                outΔ5.ValueSlot = new ExtraValue(len(inΔ5.ValueSlot));
                copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
            }
            (outΔ4.ValueSlot)[key] = outVal;
        }
    }
    return;
}

internal static ж<SubjectAccessReviewSpec> DeepCopy⁔(/*this*/ ж<SubjectAccessReviewSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SubjectAccessReviewSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref SubjectAccessReviewStatus @in, ж<SubjectAccessReviewStatus> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<SubjectAccessReviewStatus> DeepCopy⁔(/*this*/ ж<SubjectAccessReviewStatus> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SubjectAccessReviewStatus>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SubjectRulesReviewStatus> Ꮡin, ж<SubjectRulesReviewStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceRules != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceRules, Ꮡout.ᏑResourceRules);
        outΔ1.ValueSlot = new slice<ResourceRule>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.NonResourceRules != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNonResourceRules, Ꮡout.ᏑNonResourceRules);
        outΔ2.ValueSlot = new slice<NonResourceRule>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<SubjectRulesReviewStatus> DeepCopy⁔(/*this*/ ж<SubjectRulesReviewStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SubjectRulesReviewStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1_package

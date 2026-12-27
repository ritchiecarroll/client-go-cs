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

namespace go.k8s.io.api.admissionregistration;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ref ApplyConfiguration @in, ж<ApplyConfiguration> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ApplyConfiguration> DeepCopy⁔(/*this*/ ж<ApplyConfiguration> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ApplyConfiguration>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref AuditAnnotation @in, ж<AuditAnnotation> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<AuditAnnotation> DeepCopy⁔(/*this*/ ж<AuditAnnotation> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AuditAnnotation>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ExpressionWarning @in, ж<ExpressionWarning> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ExpressionWarning> DeepCopy⁔(/*this*/ ж<ExpressionWarning> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExpressionWarning>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref JSONPatch @in, ж<JSONPatch> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<JSONPatch> DeepCopy⁔(/*this*/ ж<JSONPatch> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<JSONPatch>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref MatchCondition @in, ж<MatchCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<MatchCondition> DeepCopy⁔(/*this*/ ж<MatchCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MatchCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MatchResources> Ꮡin, ж<MatchResources> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.NamespaceSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNamespaceSelector, Ꮡout.ᏑNamespaceSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.ObjectSelector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑObjectSelector, Ꮡout.ᏑObjectSelector);
        outΔ2.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.ResourceRules != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑResourceRules, Ꮡout.ᏑResourceRules);
        outΔ3.ValueSlot = new slice<NamedRuleWithOperations>(len(inΔ3.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.ExcludeResourceRules != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑExcludeResourceRules, Ꮡout.ᏑExcludeResourceRules);
        outΔ4.ValueSlot = new slice<NamedRuleWithOperations>(len(inΔ4.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    if (@in.MatchPolicy != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑMatchPolicy, Ꮡout.ᏑMatchPolicy);
        outΔ5.ValueSlot = @new<MatchPolicyType>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    return;
}

internal static ж<MatchResources> DeepCopy⁔(/*this*/ ж<MatchResources> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MatchResources>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MutatingAdmissionPolicy> Ꮡin, ж<MutatingAdmissionPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<MutatingAdmissionPolicy> DeepCopy⁔(/*this*/ ж<MutatingAdmissionPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MutatingAdmissionPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<MutatingAdmissionPolicy> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new MutatingAdmissionPolicyжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MutatingAdmissionPolicyBinding> Ꮡin, ж<MutatingAdmissionPolicyBinding> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<MutatingAdmissionPolicyBinding> DeepCopy⁔(/*this*/ ж<MutatingAdmissionPolicyBinding> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MutatingAdmissionPolicyBinding>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<MutatingAdmissionPolicyBinding> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new MutatingAdmissionPolicyBindingжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MutatingAdmissionPolicyBindingList> Ꮡin, ж<MutatingAdmissionPolicyBindingList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<MutatingAdmissionPolicyBinding>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<MutatingAdmissionPolicyBindingList> DeepCopy⁔(/*this*/ ж<MutatingAdmissionPolicyBindingList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MutatingAdmissionPolicyBindingList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<MutatingAdmissionPolicyBindingList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new MutatingAdmissionPolicyBindingListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MutatingAdmissionPolicyBindingSpec> Ꮡin, ж<MutatingAdmissionPolicyBindingSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ParamRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParamRef, Ꮡout.ᏑParamRef);
        outΔ1.ValueSlot = @new<ParamRef>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.MatchResources != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMatchResources, Ꮡout.ᏑMatchResources);
        outΔ2.ValueSlot = @new<MatchResources>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<MutatingAdmissionPolicyBindingSpec> DeepCopy⁔(/*this*/ ж<MutatingAdmissionPolicyBindingSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MutatingAdmissionPolicyBindingSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MutatingAdmissionPolicyList> Ꮡin, ж<MutatingAdmissionPolicyList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<MutatingAdmissionPolicy>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<MutatingAdmissionPolicyList> DeepCopy⁔(/*this*/ ж<MutatingAdmissionPolicyList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MutatingAdmissionPolicyList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<MutatingAdmissionPolicyList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new MutatingAdmissionPolicyListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MutatingAdmissionPolicySpec> Ꮡin, ж<MutatingAdmissionPolicySpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ParamKind != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParamKind, Ꮡout.ᏑParamKind);
        outΔ1.ValueSlot = @new<ParamKind>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.MatchConstraints != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMatchConstraints, Ꮡout.ᏑMatchConstraints);
        outΔ2.ValueSlot = @new<MatchResources>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.Variables != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑVariables, Ꮡout.ᏑVariables);
        outΔ3.ValueSlot = new slice<Variable>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.Mutations != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑMutations, Ꮡout.ᏑMutations);
        outΔ4.ValueSlot = new slice<Mutation>(len(inΔ4.ValueSlot));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    if (@in.FailurePolicy != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑFailurePolicy, Ꮡout.ᏑFailurePolicy);
        outΔ5.ValueSlot = @new<FailurePolicyType>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.MatchConditions != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑMatchConditions, Ꮡout.ᏑMatchConditions);
        outΔ6.ValueSlot = new slice<MatchCondition>(len(inΔ6.ValueSlot));
        copy(outΔ6.ValueSlot, inΔ6.ValueSlot);
    }
    return;
}

internal static ж<MutatingAdmissionPolicySpec> DeepCopy⁔(/*this*/ ж<MutatingAdmissionPolicySpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MutatingAdmissionPolicySpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MutatingWebhook> Ꮡin, ж<MutatingWebhook> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑClientConfig.DeepCopyInto(Ꮡout.ᏑClientConfig);
    if (@in.Rules != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRules, Ꮡout.ᏑRules);
        outΔ1.ValueSlot = new slice<RuleWithOperations>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.FailurePolicy != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑFailurePolicy, Ꮡout.ᏑFailurePolicy);
        outΔ2.ValueSlot = @new<FailurePolicyType>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.MatchPolicy != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑMatchPolicy, Ꮡout.ᏑMatchPolicy);
        outΔ3.ValueSlot = @new<MatchPolicyType>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.NamespaceSelector != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNamespaceSelector, Ꮡout.ᏑNamespaceSelector);
        outΔ4.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.ObjectSelector != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑObjectSelector, Ꮡout.ᏑObjectSelector);
        outΔ5.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    if (@in.SideEffects != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑSideEffects, Ꮡout.ᏑSideEffects);
        outΔ6.ValueSlot = @new<SideEffectClass>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.TimeoutSeconds != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑTimeoutSeconds, Ꮡout.ᏑTimeoutSeconds);
        outΔ7.ValueSlot = @new<int32>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.AdmissionReviewVersions != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑAdmissionReviewVersions, Ꮡout.ᏑAdmissionReviewVersions);
        outΔ8.ValueSlot = new slice<@string>(len(inΔ8.ValueSlot));
        copy(outΔ8.ValueSlot, inΔ8.ValueSlot);
    }
    if (@in.ReinvocationPolicy != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑReinvocationPolicy, Ꮡout.ᏑReinvocationPolicy);
        outΔ9.ValueSlot = @new<ReinvocationPolicyType>();
        (outΔ9.ValueSlot).Value = (inΔ9.ValueSlot).Value;
    }
    if (@in.MatchConditions != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑMatchConditions, Ꮡout.ᏑMatchConditions);
        outΔ10.ValueSlot = new slice<MatchCondition>(len(inΔ10.ValueSlot));
        copy(outΔ10.ValueSlot, inΔ10.ValueSlot);
    }
    return;
}

internal static ж<MutatingWebhook> DeepCopy⁔(/*this*/ ж<MutatingWebhook> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MutatingWebhook>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MutatingWebhookConfiguration> Ꮡin, ж<MutatingWebhookConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Webhooks != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑWebhooks, Ꮡout.ᏑWebhooks);
        outΔ1.ValueSlot = new slice<MutatingWebhook>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<MutatingWebhookConfiguration> DeepCopy⁔(/*this*/ ж<MutatingWebhookConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MutatingWebhookConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<MutatingWebhookConfiguration> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new MutatingWebhookConfigurationжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MutatingWebhookConfigurationList> Ꮡin, ж<MutatingWebhookConfigurationList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<MutatingWebhookConfiguration>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<MutatingWebhookConfigurationList> DeepCopy⁔(/*this*/ ж<MutatingWebhookConfigurationList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MutatingWebhookConfigurationList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<MutatingWebhookConfigurationList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new MutatingWebhookConfigurationListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Mutation> Ꮡin, ж<Mutation> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ApplyConfiguration != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑApplyConfiguration, Ꮡout.ᏑApplyConfiguration);
        outΔ1.ValueSlot = @new<ApplyConfiguration>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.JSONPatch != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑJSONPatch, Ꮡout.ᏑJSONPatch);
        outΔ2.ValueSlot = @new<JSONPatch>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<Mutation> DeepCopy⁔(/*this*/ ж<Mutation> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Mutation>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NamedRuleWithOperations> Ꮡin, ж<NamedRuleWithOperations> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceNames != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceNames, Ꮡout.ᏑResourceNames);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    Ꮡin.ᏑRuleWithOperations.DeepCopyInto(Ꮡout.ᏑRuleWithOperations);
    return;
}

internal static ж<NamedRuleWithOperations> DeepCopy⁔(/*this*/ ж<NamedRuleWithOperations> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NamedRuleWithOperations>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ParamKind @in, ж<ParamKind> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ParamKind> DeepCopy⁔(/*this*/ ж<ParamKind> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ParamKind>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ParamRef> Ꮡin, ж<ParamRef> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Selector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.ParameterNotFoundAction != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑParameterNotFoundAction, Ꮡout.ᏑParameterNotFoundAction);
        outΔ2.ValueSlot = @new<ParameterNotFoundActionType>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<ParamRef> DeepCopy⁔(/*this*/ ж<ParamRef> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ParamRef>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Rule> Ꮡin, ж<Rule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.APIGroups != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAPIGroups, Ꮡout.ᏑAPIGroups);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.APIVersions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAPIVersions, Ꮡout.ᏑAPIVersions);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.Resources != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑResources, Ꮡout.ᏑResources);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.Scope != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑScope, Ꮡout.ᏑScope);
        outΔ4.ValueSlot = @new<ScopeType>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<Rule> DeepCopy⁔(/*this*/ ж<Rule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Rule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RuleWithOperations> Ꮡin, ж<RuleWithOperations> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Operations != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑOperations, Ꮡout.ᏑOperations);
        outΔ1.ValueSlot = new slice<OperationType>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    Ꮡin.ᏑRule.DeepCopyInto(Ꮡout.ᏑRule);
    return;
}

internal static ж<RuleWithOperations> DeepCopy⁔(/*this*/ ж<RuleWithOperations> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RuleWithOperations>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceReference> Ꮡin, ж<ServiceReference> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Path != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPath, Ꮡout.ᏑPath);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Port != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPort, Ꮡout.ᏑPort);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<ServiceReference> DeepCopy⁔(/*this*/ ж<ServiceReference> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceReference>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TypeChecking> Ꮡin, ж<TypeChecking> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ExpressionWarnings != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExpressionWarnings, Ꮡout.ᏑExpressionWarnings);
        outΔ1.ValueSlot = new slice<ExpressionWarning>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<TypeChecking> DeepCopy⁔(/*this*/ ж<TypeChecking> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TypeChecking>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingAdmissionPolicy> Ꮡin, ж<ValidatingAdmissionPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<ValidatingAdmissionPolicy> DeepCopy⁔(/*this*/ ж<ValidatingAdmissionPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingAdmissionPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ValidatingAdmissionPolicy> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ValidatingAdmissionPolicyжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingAdmissionPolicyBinding> Ꮡin, ж<ValidatingAdmissionPolicyBinding> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<ValidatingAdmissionPolicyBinding> DeepCopy⁔(/*this*/ ж<ValidatingAdmissionPolicyBinding> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingAdmissionPolicyBinding>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ValidatingAdmissionPolicyBinding> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ValidatingAdmissionPolicyBindingжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingAdmissionPolicyBindingList> Ꮡin, ж<ValidatingAdmissionPolicyBindingList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ValidatingAdmissionPolicyBinding>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ValidatingAdmissionPolicyBindingList> DeepCopy⁔(/*this*/ ж<ValidatingAdmissionPolicyBindingList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingAdmissionPolicyBindingList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ValidatingAdmissionPolicyBindingList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ValidatingAdmissionPolicyBindingListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingAdmissionPolicyBindingSpec> Ꮡin, ж<ValidatingAdmissionPolicyBindingSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ParamRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParamRef, Ꮡout.ᏑParamRef);
        outΔ1.ValueSlot = @new<ParamRef>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.MatchResources != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMatchResources, Ꮡout.ᏑMatchResources);
        outΔ2.ValueSlot = @new<MatchResources>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.ValidationActions != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑValidationActions, Ꮡout.ᏑValidationActions);
        outΔ3.ValueSlot = new slice<ValidationAction>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    return;
}

internal static ж<ValidatingAdmissionPolicyBindingSpec> DeepCopy⁔(/*this*/ ж<ValidatingAdmissionPolicyBindingSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingAdmissionPolicyBindingSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingAdmissionPolicyList> Ꮡin, ж<ValidatingAdmissionPolicyList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ValidatingAdmissionPolicy>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ValidatingAdmissionPolicyList> DeepCopy⁔(/*this*/ ж<ValidatingAdmissionPolicyList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingAdmissionPolicyList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ValidatingAdmissionPolicyList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ValidatingAdmissionPolicyListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingAdmissionPolicySpec> Ꮡin, ж<ValidatingAdmissionPolicySpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ParamKind != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParamKind, Ꮡout.ᏑParamKind);
        outΔ1.ValueSlot = @new<ParamKind>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.MatchConstraints != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMatchConstraints, Ꮡout.ᏑMatchConstraints);
        outΔ2.ValueSlot = @new<MatchResources>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.Validations != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑValidations, Ꮡout.ᏑValidations);
        outΔ3.ValueSlot = new slice<Validation>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.FailurePolicy != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑFailurePolicy, Ꮡout.ᏑFailurePolicy);
        outΔ4.ValueSlot = @new<FailurePolicyType>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.AuditAnnotations != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑAuditAnnotations, Ꮡout.ᏑAuditAnnotations);
        outΔ5.ValueSlot = new slice<AuditAnnotation>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    if (@in.MatchConditions != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑMatchConditions, Ꮡout.ᏑMatchConditions);
        outΔ6.ValueSlot = new slice<MatchCondition>(len(inΔ6.ValueSlot));
        copy(outΔ6.ValueSlot, inΔ6.ValueSlot);
    }
    if (@in.Variables != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑVariables, Ꮡout.ᏑVariables);
        outΔ7.ValueSlot = new slice<Variable>(len(inΔ7.ValueSlot));
        copy(outΔ7.ValueSlot, inΔ7.ValueSlot);
    }
    return;
}

internal static ж<ValidatingAdmissionPolicySpec> DeepCopy⁔(/*this*/ ж<ValidatingAdmissionPolicySpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingAdmissionPolicySpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingAdmissionPolicyStatus> Ꮡin, ж<ValidatingAdmissionPolicyStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TypeChecking != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTypeChecking, Ꮡout.ᏑTypeChecking);
        outΔ1.ValueSlot = @new<TypeChecking>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Conditions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ2.ValueSlot = new slice<metav1.Condition>(len(inΔ2.ValueSlot), () => new());
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            (inΔ2.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ValidatingAdmissionPolicyStatus> DeepCopy⁔(/*this*/ ж<ValidatingAdmissionPolicyStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingAdmissionPolicyStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingWebhook> Ꮡin, ж<ValidatingWebhook> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑClientConfig.DeepCopyInto(Ꮡout.ᏑClientConfig);
    if (@in.Rules != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRules, Ꮡout.ᏑRules);
        outΔ1.ValueSlot = new slice<RuleWithOperations>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.FailurePolicy != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑFailurePolicy, Ꮡout.ᏑFailurePolicy);
        outΔ2.ValueSlot = @new<FailurePolicyType>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.MatchPolicy != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑMatchPolicy, Ꮡout.ᏑMatchPolicy);
        outΔ3.ValueSlot = @new<MatchPolicyType>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.NamespaceSelector != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNamespaceSelector, Ꮡout.ᏑNamespaceSelector);
        outΔ4.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.ObjectSelector != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑObjectSelector, Ꮡout.ᏑObjectSelector);
        outΔ5.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    if (@in.SideEffects != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑSideEffects, Ꮡout.ᏑSideEffects);
        outΔ6.ValueSlot = @new<SideEffectClass>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.TimeoutSeconds != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑTimeoutSeconds, Ꮡout.ᏑTimeoutSeconds);
        outΔ7.ValueSlot = @new<int32>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.AdmissionReviewVersions != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑAdmissionReviewVersions, Ꮡout.ᏑAdmissionReviewVersions);
        outΔ8.ValueSlot = new slice<@string>(len(inΔ8.ValueSlot));
        copy(outΔ8.ValueSlot, inΔ8.ValueSlot);
    }
    if (@in.MatchConditions != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑMatchConditions, Ꮡout.ᏑMatchConditions);
        outΔ9.ValueSlot = new slice<MatchCondition>(len(inΔ9.ValueSlot));
        copy(outΔ9.ValueSlot, inΔ9.ValueSlot);
    }
    return;
}

internal static ж<ValidatingWebhook> DeepCopy⁔(/*this*/ ж<ValidatingWebhook> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingWebhook>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingWebhookConfiguration> Ꮡin, ж<ValidatingWebhookConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Webhooks != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑWebhooks, Ꮡout.ᏑWebhooks);
        outΔ1.ValueSlot = new slice<ValidatingWebhook>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ValidatingWebhookConfiguration> DeepCopy⁔(/*this*/ ж<ValidatingWebhookConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingWebhookConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ValidatingWebhookConfiguration> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ValidatingWebhookConfigurationжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ValidatingWebhookConfigurationList> Ꮡin, ж<ValidatingWebhookConfigurationList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ValidatingWebhookConfiguration>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ValidatingWebhookConfigurationList> DeepCopy⁔(/*this*/ ж<ValidatingWebhookConfigurationList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ValidatingWebhookConfigurationList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ValidatingWebhookConfigurationList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ValidatingWebhookConfigurationListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Validation> Ꮡin, ж<Validation> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Reason != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑReason, Ꮡout.ᏑReason);
        outΔ1.ValueSlot = @new<metav1.StatusReason>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<Validation> DeepCopy⁔(/*this*/ ж<Validation> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Validation>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref Variable @in, ж<Variable> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<Variable> DeepCopy⁔(/*this*/ ж<Variable> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Variable>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WebhookClientConfig> Ꮡin, ж<WebhookClientConfig> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.URL != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑURL, Ꮡout.ᏑURL);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Service != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑService, Ꮡout.ᏑService);
        outΔ2.ValueSlot = @new<ServiceReference>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.CABundle != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCABundle, Ꮡout.ᏑCABundle);
        outΔ3.ValueSlot = new slice<byte>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    return;
}

internal static ж<WebhookClientConfig> DeepCopy⁔(/*this*/ ж<WebhookClientConfig> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WebhookClientConfig>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1_package

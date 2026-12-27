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

namespace go.k8s.io.api.flowcontrol;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<ExemptPriorityLevelConfiguration> Ꮡin, ж<ExemptPriorityLevelConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.NominalConcurrencyShares != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNominalConcurrencyShares, Ꮡout.ᏑNominalConcurrencyShares);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.LendablePercent != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑLendablePercent, Ꮡout.ᏑLendablePercent);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<ExemptPriorityLevelConfiguration> DeepCopy⁔(/*this*/ ж<ExemptPriorityLevelConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExemptPriorityLevelConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref FlowDistinguisherMethod @in, ж<FlowDistinguisherMethod> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<FlowDistinguisherMethod> DeepCopy⁔(/*this*/ ж<FlowDistinguisherMethod> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FlowDistinguisherMethod>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<FlowSchema> Ꮡin, ж<FlowSchema> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<FlowSchema> DeepCopy⁔(/*this*/ ж<FlowSchema> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FlowSchema>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<FlowSchema> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new FlowSchemaжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref FlowSchemaCondition @in, ж<FlowSchemaCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<FlowSchemaCondition> DeepCopy⁔(/*this*/ ж<FlowSchemaCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FlowSchemaCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<FlowSchemaList> Ꮡin, ж<FlowSchemaList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<FlowSchema>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<FlowSchemaList> DeepCopy⁔(/*this*/ ж<FlowSchemaList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FlowSchemaList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<FlowSchemaList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new FlowSchemaListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<FlowSchemaSpec> Ꮡin, ж<FlowSchemaSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.PriorityLevelConfiguration = @in.PriorityLevelConfiguration;
    if (@in.DistinguisherMethod != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDistinguisherMethod, Ꮡout.ᏑDistinguisherMethod);
        outΔ1.ValueSlot = @new<FlowDistinguisherMethod>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Rules != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRules, Ꮡout.ᏑRules);
        outΔ2.ValueSlot = new slice<PolicyRulesWithSubjects>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<FlowSchemaSpec> DeepCopy⁔(/*this*/ ж<FlowSchemaSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FlowSchemaSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<FlowSchemaStatus> Ꮡin, ж<FlowSchemaStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<FlowSchemaCondition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<FlowSchemaStatus> DeepCopy⁔(/*this*/ ж<FlowSchemaStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FlowSchemaStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GroupSubject @in, ж<GroupSubject> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GroupSubject> DeepCopy⁔(/*this*/ ж<GroupSubject> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GroupSubject>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LimitResponse> Ꮡin, ж<LimitResponse> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Queuing != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑQueuing, Ꮡout.ᏑQueuing);
        outΔ1.ValueSlot = @new<QueuingConfiguration>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<LimitResponse> DeepCopy⁔(/*this*/ ж<LimitResponse> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LimitResponse>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LimitedPriorityLevelConfiguration> Ꮡin, ж<LimitedPriorityLevelConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.NominalConcurrencyShares != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNominalConcurrencyShares, Ꮡout.ᏑNominalConcurrencyShares);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    Ꮡin.ᏑLimitResponse.DeepCopyInto(Ꮡout.ᏑLimitResponse);
    if (@in.LendablePercent != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑLendablePercent, Ꮡout.ᏑLendablePercent);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.BorrowingLimitPercent != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑBorrowingLimitPercent, Ꮡout.ᏑBorrowingLimitPercent);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<LimitedPriorityLevelConfiguration> DeepCopy⁔(/*this*/ ж<LimitedPriorityLevelConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LimitedPriorityLevelConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NonResourcePolicyRule> Ꮡin, ж<NonResourcePolicyRule> Ꮡout) {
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

internal static ж<NonResourcePolicyRule> DeepCopy⁔(/*this*/ ж<NonResourcePolicyRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NonResourcePolicyRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PolicyRulesWithSubjects> Ꮡin, ж<PolicyRulesWithSubjects> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Subjects != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSubjects, Ꮡout.ᏑSubjects);
        outΔ1.ValueSlot = new slice<Subject>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.ResourceRules != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResourceRules, Ꮡout.ᏑResourceRules);
        outΔ2.ValueSlot = new slice<ResourcePolicyRule>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.NonResourceRules != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑNonResourceRules, Ꮡout.ᏑNonResourceRules);
        outΔ3.ValueSlot = new slice<NonResourcePolicyRule>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PolicyRulesWithSubjects> DeepCopy⁔(/*this*/ ж<PolicyRulesWithSubjects> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PolicyRulesWithSubjects>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PriorityLevelConfiguration> Ꮡin, ж<PriorityLevelConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<PriorityLevelConfiguration> DeepCopy⁔(/*this*/ ж<PriorityLevelConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PriorityLevelConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PriorityLevelConfiguration> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PriorityLevelConfigurationжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref PriorityLevelConfigurationCondition @in, ж<PriorityLevelConfigurationCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<PriorityLevelConfigurationCondition> DeepCopy⁔(/*this*/ ж<PriorityLevelConfigurationCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PriorityLevelConfigurationCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PriorityLevelConfigurationList> Ꮡin, ж<PriorityLevelConfigurationList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<PriorityLevelConfiguration>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PriorityLevelConfigurationList> DeepCopy⁔(/*this*/ ж<PriorityLevelConfigurationList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PriorityLevelConfigurationList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PriorityLevelConfigurationList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PriorityLevelConfigurationListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref PriorityLevelConfigurationReference @in, ж<PriorityLevelConfigurationReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<PriorityLevelConfigurationReference> DeepCopy⁔(/*this*/ ж<PriorityLevelConfigurationReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PriorityLevelConfigurationReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PriorityLevelConfigurationSpec> Ꮡin, ж<PriorityLevelConfigurationSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Limited != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLimited, Ꮡout.ᏑLimited);
        outΔ1.ValueSlot = @new<LimitedPriorityLevelConfiguration>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Exempt != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑExempt, Ꮡout.ᏑExempt);
        outΔ2.ValueSlot = @new<ExemptPriorityLevelConfiguration>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<PriorityLevelConfigurationSpec> DeepCopy⁔(/*this*/ ж<PriorityLevelConfigurationSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PriorityLevelConfigurationSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PriorityLevelConfigurationStatus> Ꮡin, ж<PriorityLevelConfigurationStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<PriorityLevelConfigurationCondition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PriorityLevelConfigurationStatus> DeepCopy⁔(/*this*/ ж<PriorityLevelConfigurationStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PriorityLevelConfigurationStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref QueuingConfiguration @in, ж<QueuingConfiguration> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<QueuingConfiguration> DeepCopy⁔(/*this*/ ж<QueuingConfiguration> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<QueuingConfiguration>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourcePolicyRule> Ꮡin, ж<ResourcePolicyRule> Ꮡout) {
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
    if (@in.Namespaces != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNamespaces, Ꮡout.ᏑNamespaces);
        outΔ4.ValueSlot = new slice<@string>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    return;
}

internal static ж<ResourcePolicyRule> DeepCopy⁔(/*this*/ ж<ResourcePolicyRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourcePolicyRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ServiceAccountSubject @in, ж<ServiceAccountSubject> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ServiceAccountSubject> DeepCopy⁔(/*this*/ ж<ServiceAccountSubject> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceAccountSubject>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Subject> Ꮡin, ж<Subject> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.User != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑUser, Ꮡout.ᏑUser);
        outΔ1.ValueSlot = @new<UserSubject>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Group != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑGroup, Ꮡout.ᏑGroup);
        outΔ2.ValueSlot = @new<GroupSubject>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.ServiceAccount != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑServiceAccount, Ꮡout.ᏑServiceAccount);
        outΔ3.ValueSlot = @new<ServiceAccountSubject>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<Subject> DeepCopy⁔(/*this*/ ж<Subject> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Subject>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref UserSubject @in, ж<UserSubject> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<UserSubject> DeepCopy⁔(/*this*/ ж<UserSubject> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<UserSubject>();
    @in.DeepCopyInto(@out);
    return @out;
}

} // end v1_package

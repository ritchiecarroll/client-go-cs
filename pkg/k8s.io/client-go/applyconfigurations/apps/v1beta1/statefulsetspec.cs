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

namespace go.k8s.io.client_go.applyconfigurations.apps;

using appsv1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using ꓸꓸꓸжv1ꓸPersistentVolumeClaimApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.PersistentVolumeClaimApplyConfiguration>>;

partial class v1beta1_package {

partial struct StatefulSetSpecApplyConfiguration {
    public ж<int32> Replicas; /*`json:"replicas,omitempty"`*/
    public ж<v1.LabelSelectorApplyConfiguration> Selector; /*`json:"selector,omitempty"`*/
    public ж<corev1.PodTemplateSpecApplyConfiguration> Template; /*`json:"template,omitempty"`*/
    public slice<corev1.PersistentVolumeClaimApplyConfiguration> VolumeClaimTemplates; /*`json:"volumeClaimTemplates,omitempty"`*/
    public ж<@string> ServiceName; /*`json:"serviceName,omitempty"`*/
    public ж<appsv1beta1.PodManagementPolicyType> PodManagementPolicy; /*`json:"podManagementPolicy,omitempty"`*/
    public ж<StatefulSetUpdateStrategyApplyConfiguration> UpdateStrategy; /*`json:"updateStrategy,omitempty"`*/
    public ж<int32> RevisionHistoryLimit; /*`json:"revisionHistoryLimit,omitempty"`*/
    public ж<int32> MinReadySeconds; /*`json:"minReadySeconds,omitempty"`*/
    public ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> PersistentVolumeClaimRetentionPolicy; /*`json:"persistentVolumeClaimRetentionPolicy,omitempty"`*/
    public ж<StatefulSetOrdinalsApplyConfiguration> Ordinals; /*`json:"ordinals,omitempty"`*/
}

public static ж<StatefulSetSpecApplyConfiguration> StatefulSetSpec() {
    return Ꮡ(new StatefulSetSpecApplyConfiguration());
}

internal static ж<StatefulSetSpecApplyConfiguration> WithReplicas⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Replicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithSelector⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<v1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Selector = value;
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithTemplate⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<corev1.PodTemplateSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Template = value;
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithVolumeClaimTemplates⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸPersistentVolumeClaimApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithVolumeClaimTemplates");
        }
        b.VolumeClaimTemplates = append(b.VolumeClaimTemplates, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithServiceName⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ServiceName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithPodManagementPolicy⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, appsv1beta1.PodManagementPolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PodManagementPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithUpdateStrategy⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<StatefulSetUpdateStrategyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.UpdateStrategy = value;
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithRevisionHistoryLimit⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RevisionHistoryLimit = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithMinReadySeconds⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MinReadySeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithPersistentVolumeClaimRetentionPolicy⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeClaimRetentionPolicy = value;
    return Ꮡb;
}

internal static ж<StatefulSetSpecApplyConfiguration> WithOrdinals⁔(/*this*/ ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<StatefulSetOrdinalsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Ordinals = value;
    return Ꮡb;
}

} // end v1beta1_package

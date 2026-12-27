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

namespace go.k8s.io.client_go.applyconfigurations.extensions;

using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;

partial class v1beta1_package {

partial struct DaemonSetSpecApplyConfiguration {
    public ж<v1.LabelSelectorApplyConfiguration> Selector; /*`json:"selector,omitempty"`*/
    public ж<corev1.PodTemplateSpecApplyConfiguration> Template; /*`json:"template,omitempty"`*/
    public ж<DaemonSetUpdateStrategyApplyConfiguration> UpdateStrategy; /*`json:"updateStrategy,omitempty"`*/
    public ж<int32> MinReadySeconds; /*`json:"minReadySeconds,omitempty"`*/
    public ж<int64> TemplateGeneration; /*`json:"templateGeneration,omitempty"`*/
    public ж<int32> RevisionHistoryLimit; /*`json:"revisionHistoryLimit,omitempty"`*/
}

public static ж<DaemonSetSpecApplyConfiguration> DaemonSetSpec() {
    return Ꮡ(new DaemonSetSpecApplyConfiguration());
}

internal static ж<DaemonSetSpecApplyConfiguration> WithSelector⁔(/*this*/ ж<DaemonSetSpecApplyConfiguration> Ꮡb, ж<v1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Selector = value;
    return Ꮡb;
}

internal static ж<DaemonSetSpecApplyConfiguration> WithTemplate⁔(/*this*/ ж<DaemonSetSpecApplyConfiguration> Ꮡb, ж<corev1.PodTemplateSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Template = value;
    return Ꮡb;
}

internal static ж<DaemonSetSpecApplyConfiguration> WithUpdateStrategy⁔(/*this*/ ж<DaemonSetSpecApplyConfiguration> Ꮡb, ж<DaemonSetUpdateStrategyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.UpdateStrategy = value;
    return Ꮡb;
}

internal static ж<DaemonSetSpecApplyConfiguration> WithMinReadySeconds⁔(/*this*/ ж<DaemonSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MinReadySeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetSpecApplyConfiguration> WithTemplateGeneration⁔(/*this*/ ж<DaemonSetSpecApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TemplateGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetSpecApplyConfiguration> WithRevisionHistoryLimit⁔(/*this*/ ж<DaemonSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RevisionHistoryLimit = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package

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

namespace go.k8s.io.client_go.applyconfigurations.core;

partial class v1_package {

partial struct ReplicationControllerSpecApplyConfiguration {
    public ж<int32> Replicas; /*`json:"replicas,omitempty"`*/
    public ж<int32> MinReadySeconds; /*`json:"minReadySeconds,omitempty"`*/
    public map<@string, @string> Selector; /*`json:"selector,omitempty"`*/
    public ж<PodTemplateSpecApplyConfiguration> Template; /*`json:"template,omitempty"`*/
}

public static ж<ReplicationControllerSpecApplyConfiguration> ReplicationControllerSpec() {
    return Ꮡ(new ReplicationControllerSpecApplyConfiguration());
}

internal static ж<ReplicationControllerSpecApplyConfiguration> WithReplicas⁔(/*this*/ ж<ReplicationControllerSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Replicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ReplicationControllerSpecApplyConfiguration> WithMinReadySeconds⁔(/*this*/ ж<ReplicationControllerSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MinReadySeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ReplicationControllerSpecApplyConfiguration> WithSelector⁔(/*this*/ ж<ReplicationControllerSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Selector == nil && len(entries) > 0) {
        b.Selector = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Selector[k] = v;
    }
    return Ꮡb;
}

internal static ж<ReplicationControllerSpecApplyConfiguration> WithTemplate⁔(/*this*/ ж<ReplicationControllerSpecApplyConfiguration> Ꮡb, ж<PodTemplateSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Template = value;
    return Ꮡb;
}

} // end v1_package

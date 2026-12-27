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

partial struct AffinityApplyConfiguration {
    public ж<NodeAffinityApplyConfiguration> NodeAffinity; /*`json:"nodeAffinity,omitempty"`*/
    public ж<PodAffinityApplyConfiguration> PodAffinity; /*`json:"podAffinity,omitempty"`*/
    public ж<PodAntiAffinityApplyConfiguration> PodAntiAffinity; /*`json:"podAntiAffinity,omitempty"`*/
}

public static ж<AffinityApplyConfiguration> Affinity() {
    return Ꮡ(new AffinityApplyConfiguration());
}

internal static ж<AffinityApplyConfiguration> WithNodeAffinity⁔(/*this*/ ж<AffinityApplyConfiguration> Ꮡb, ж<NodeAffinityApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodeAffinity = value;
    return Ꮡb;
}

internal static ж<AffinityApplyConfiguration> WithPodAffinity⁔(/*this*/ ж<AffinityApplyConfiguration> Ꮡb, ж<PodAffinityApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PodAffinity = value;
    return Ꮡb;
}

internal static ж<AffinityApplyConfiguration> WithPodAntiAffinity⁔(/*this*/ ж<AffinityApplyConfiguration> Ꮡb, ж<PodAntiAffinityApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PodAntiAffinity = value;
    return Ꮡb;
}

} // end v1_package

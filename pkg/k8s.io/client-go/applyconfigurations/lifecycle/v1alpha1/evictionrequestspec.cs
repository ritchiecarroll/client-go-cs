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

namespace go.k8s.io.client_go.applyconfigurations.lifecycle;

using lifecyclev1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using v1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;

partial class v1alpha1_package {

partial struct EvictionRequestSpecApplyConfiguration {
    public ж<EvictionRequestTargetApplyConfiguration> Target; /*`json:"target,omitempty"`*/
    public ж<@string> Requester; /*`json:"requester,omitempty"`*/
    public ж<lifecyclev1alpha1.EvictionRequestIntent> Intent; /*`json:"intent,omitempty"`*/
}

public static ж<EvictionRequestSpecApplyConfiguration> EvictionRequestSpec() {
    return Ꮡ(new EvictionRequestSpecApplyConfiguration());
}

internal static ж<EvictionRequestSpecApplyConfiguration> WithTarget⁔(/*this*/ ж<EvictionRequestSpecApplyConfiguration> Ꮡb, ж<EvictionRequestTargetApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Target = value;
    return Ꮡb;
}

internal static ж<EvictionRequestSpecApplyConfiguration> WithRequester⁔(/*this*/ ж<EvictionRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Requester = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EvictionRequestSpecApplyConfiguration> WithIntent⁔(/*this*/ ж<EvictionRequestSpecApplyConfiguration> Ꮡb, lifecyclev1alpha1.EvictionRequestIntent valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Intent = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package

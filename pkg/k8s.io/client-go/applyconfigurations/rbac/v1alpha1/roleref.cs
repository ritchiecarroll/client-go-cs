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

namespace go.k8s.io.client_go.applyconfigurations.rbac;

partial class v1alpha1_package {

partial struct RoleRefApplyConfiguration {
    public ж<@string> APIGroup; /*`json:"apiGroup,omitempty"`*/
    public ж<@string> Kind; /*`json:"kind,omitempty"`*/
    public ж<@string> Name; /*`json:"name,omitempty"`*/
}

public static ж<RoleRefApplyConfiguration> RoleRef() {
    return Ꮡ(new RoleRefApplyConfiguration());
}

internal static ж<RoleRefApplyConfiguration> WithAPIGroup⁔(/*this*/ ж<RoleRefApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.APIGroup = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RoleRefApplyConfiguration> WithKind⁔(/*this*/ ж<RoleRefApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RoleRefApplyConfiguration> WithName⁔(/*this*/ ж<RoleRefApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package

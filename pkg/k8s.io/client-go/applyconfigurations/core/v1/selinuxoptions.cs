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

partial struct SELinuxOptionsApplyConfiguration {
    public ж<@string> User; /*`json:"user,omitempty"`*/
    public ж<@string> Role; /*`json:"role,omitempty"`*/
    public ж<@string> Type; /*`json:"type,omitempty"`*/
    public ж<@string> Level; /*`json:"level,omitempty"`*/
}

public static ж<SELinuxOptionsApplyConfiguration> SELinuxOptions() {
    return Ꮡ(new SELinuxOptionsApplyConfiguration());
}

internal static ж<SELinuxOptionsApplyConfiguration> WithUser⁔(/*this*/ ж<SELinuxOptionsApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.User = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SELinuxOptionsApplyConfiguration> WithRole⁔(/*this*/ ж<SELinuxOptionsApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Role = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SELinuxOptionsApplyConfiguration> WithType⁔(/*this*/ ж<SELinuxOptionsApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SELinuxOptionsApplyConfiguration> WithLevel⁔(/*this*/ ж<SELinuxOptionsApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Level = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package

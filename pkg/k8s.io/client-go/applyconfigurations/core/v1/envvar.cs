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

partial struct EnvVarApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<@string> Value; /*`json:"value,omitempty"`*/
    public ж<EnvVarSourceApplyConfiguration> ValueFrom; /*`json:"valueFrom,omitempty"`*/
}

public static ж<EnvVarApplyConfiguration> EnvVar() {
    return Ꮡ(new EnvVarApplyConfiguration());
}

internal static ж<EnvVarApplyConfiguration> WithName⁔(/*this*/ ж<EnvVarApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EnvVarApplyConfiguration> WithValue⁔(/*this*/ ж<EnvVarApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Value = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EnvVarApplyConfiguration> WithValueFrom⁔(/*this*/ ж<EnvVarApplyConfiguration> Ꮡb, ж<EnvVarSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ValueFrom = value;
    return Ꮡb;
}

} // end v1_package

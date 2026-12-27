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

partial struct SecretEnvSourceApplyConfiguration {
    /*embed*/ public LocalObjectReferenceApplyConfiguration LocalObjectReferenceApplyConfiguration; /*`json:""`*/
    public ж<bool> Optional; /*`json:"optional,omitempty"`*/
}

public static ж<SecretEnvSourceApplyConfiguration> SecretEnvSource() {
    return Ꮡ(new SecretEnvSourceApplyConfiguration());
}

internal static ж<SecretEnvSourceApplyConfiguration> WithName⁔(/*this*/ ж<SecretEnvSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LocalObjectReferenceApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SecretEnvSourceApplyConfiguration> WithOptional⁔(/*this*/ ж<SecretEnvSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Optional = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package

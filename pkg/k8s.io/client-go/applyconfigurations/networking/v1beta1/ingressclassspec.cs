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

namespace go.k8s.io.client_go.applyconfigurations.networking;

partial class v1beta1_package {

partial struct IngressClassSpecApplyConfiguration {
    public ж<@string> Controller; /*`json:"controller,omitempty"`*/
    public ж<IngressClassParametersReferenceApplyConfiguration> Parameters; /*`json:"parameters,omitempty"`*/
}

public static ж<IngressClassSpecApplyConfiguration> IngressClassSpec() {
    return Ꮡ(new IngressClassSpecApplyConfiguration());
}

internal static ж<IngressClassSpecApplyConfiguration> WithController⁔(/*this*/ ж<IngressClassSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Controller = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressClassSpecApplyConfiguration> WithParameters⁔(/*this*/ ж<IngressClassSpecApplyConfiguration> Ꮡb, ж<IngressClassParametersReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Parameters = value;
    return Ꮡb;
}

} // end v1beta1_package

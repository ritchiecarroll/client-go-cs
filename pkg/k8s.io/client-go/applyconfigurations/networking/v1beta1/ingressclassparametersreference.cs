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

partial struct IngressClassParametersReferenceApplyConfiguration {
    public ж<@string> APIGroup; /*`json:"apiGroup,omitempty"`*/
    public ж<@string> Kind; /*`json:"kind,omitempty"`*/
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<@string> Scope; /*`json:"scope,omitempty"`*/
    public ж<@string> Namespace; /*`json:"namespace,omitempty"`*/
}

public static ж<IngressClassParametersReferenceApplyConfiguration> IngressClassParametersReference() {
    return Ꮡ(new IngressClassParametersReferenceApplyConfiguration());
}

internal static ж<IngressClassParametersReferenceApplyConfiguration> WithAPIGroup⁔(/*this*/ ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.APIGroup = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressClassParametersReferenceApplyConfiguration> WithKind⁔(/*this*/ ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressClassParametersReferenceApplyConfiguration> WithName⁔(/*this*/ ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressClassParametersReferenceApplyConfiguration> WithScope⁔(/*this*/ ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Scope = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressClassParametersReferenceApplyConfiguration> WithNamespace⁔(/*this*/ ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Namespace = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package

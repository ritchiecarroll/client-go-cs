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

namespace go.k8s.io.client_go.applyconfigurations.admissionregistration;

using admissionregistrationv1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;

partial class v1alpha1_package {

partial struct ParamRefApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<@string> Namespace; /*`json:"namespace,omitempty"`*/
    public ж<v1.LabelSelectorApplyConfiguration> Selector; /*`json:"selector,omitempty"`*/
    public ж<admissionregistrationv1alpha1.ParameterNotFoundActionType> ParameterNotFoundAction; /*`json:"parameterNotFoundAction,omitempty"`*/
}

public static ж<ParamRefApplyConfiguration> ParamRef() {
    return Ꮡ(new ParamRefApplyConfiguration());
}

internal static ж<ParamRefApplyConfiguration> WithName⁔(/*this*/ ж<ParamRefApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ParamRefApplyConfiguration> WithNamespace⁔(/*this*/ ж<ParamRefApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ParamRefApplyConfiguration> WithSelector⁔(/*this*/ ж<ParamRefApplyConfiguration> Ꮡb, ж<v1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Selector = value;
    return Ꮡb;
}

internal static ж<ParamRefApplyConfiguration> WithParameterNotFoundAction⁔(/*this*/ ж<ParamRefApplyConfiguration> Ꮡb, admissionregistrationv1alpha1.ParameterNotFoundActionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ParameterNotFoundAction = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package

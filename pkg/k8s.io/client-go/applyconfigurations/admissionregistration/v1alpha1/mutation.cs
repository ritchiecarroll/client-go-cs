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
using v1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;

partial class v1alpha1_package {

partial struct MutationApplyConfiguration {
    public ж<admissionregistrationv1alpha1.PatchType> PatchType; /*`json:"patchType,omitempty"`*/
    public ж<ApplyConfigurationApplyConfiguration> ApplyConfiguration; /*`json:"applyConfiguration,omitempty"`*/
    public ж<JSONPatchApplyConfiguration> JSONPatch; /*`json:"jsonPatch,omitempty"`*/
}

public static ж<MutationApplyConfiguration> Mutation() {
    return Ꮡ(new MutationApplyConfiguration());
}

internal static ж<MutationApplyConfiguration> WithPatchType⁔(/*this*/ ж<MutationApplyConfiguration> Ꮡb, admissionregistrationv1alpha1.PatchType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PatchType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutationApplyConfiguration> WithApplyConfiguration⁔(/*this*/ ж<MutationApplyConfiguration> Ꮡb, ж<ApplyConfigurationApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ApplyConfiguration = value;
    return Ꮡb;
}

internal static ж<MutationApplyConfiguration> WithJSONPatch⁔(/*this*/ ж<MutationApplyConfiguration> Ꮡb, ж<JSONPatchApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.JSONPatch = value;
    return Ꮡb;
}

} // end v1alpha1_package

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

namespace go.k8s.io.client_go.applyconfigurations.scheduling;

using ꓸꓸꓸжCompositePodGroupTemplateApplyConfiguration = variadic<ж<v1alpha3_package.CompositePodGroupTemplateApplyConfiguration>>;
using ꓸꓸꓸжPodGroupTemplateApplyConfiguration = variadic<ж<v1alpha3_package.PodGroupTemplateApplyConfiguration>>;

partial class v1alpha3_package {

partial struct WorkloadSpecApplyConfiguration {
    public ж<TypedLocalObjectReferenceApplyConfiguration> ControllerRef; /*`json:"controllerRef,omitempty"`*/
    public slice<PodGroupTemplateApplyConfiguration> PodGroupTemplates; /*`json:"podGroupTemplates,omitempty"`*/
    public slice<CompositePodGroupTemplateApplyConfiguration> CompositePodGroupTemplates; /*`json:"compositePodGroupTemplates,omitempty"`*/
}

public static ж<WorkloadSpecApplyConfiguration> WorkloadSpec() {
    return Ꮡ(new WorkloadSpecApplyConfiguration());
}

internal static ж<WorkloadSpecApplyConfiguration> WithControllerRef⁔(/*this*/ ж<WorkloadSpecApplyConfiguration> Ꮡb, ж<TypedLocalObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ControllerRef = value;
    return Ꮡb;
}

internal static ж<WorkloadSpecApplyConfiguration> WithPodGroupTemplates⁔(/*this*/ ж<WorkloadSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupTemplateApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPodGroupTemplates");
        }
        b.PodGroupTemplates = append(b.PodGroupTemplates, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<WorkloadSpecApplyConfiguration> WithCompositePodGroupTemplates⁔(/*this*/ ж<WorkloadSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжCompositePodGroupTemplateApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithCompositePodGroupTemplates");
        }
        b.CompositePodGroupTemplates = append(b.CompositePodGroupTemplates, values[i].Value);
    }
    return Ꮡb;
}

} // end v1alpha3_package

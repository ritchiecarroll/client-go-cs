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

partial class v1alpha3_package {

partial struct WorkloadReferenceApplyConfiguration {
    public ж<@string> WorkloadName; /*`json:"workloadName,omitempty"`*/
    public ж<@string> TemplateName; /*`json:"templateName,omitempty"`*/
}

public static ж<WorkloadReferenceApplyConfiguration> WorkloadReference() {
    return Ꮡ(new WorkloadReferenceApplyConfiguration());
}

internal static ж<WorkloadReferenceApplyConfiguration> WithWorkloadName⁔(/*this*/ ж<WorkloadReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.WorkloadName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<WorkloadReferenceApplyConfiguration> WithTemplateName⁔(/*this*/ ж<WorkloadReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TemplateName = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package

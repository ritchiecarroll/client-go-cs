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

partial class v1alpha1_package {

partial struct AuditAnnotationApplyConfiguration {
    public ж<@string> Key; /*`json:"key,omitempty"`*/
    public ж<@string> ValueExpression; /*`json:"valueExpression,omitempty"`*/
}

public static ж<AuditAnnotationApplyConfiguration> AuditAnnotation() {
    return Ꮡ(new AuditAnnotationApplyConfiguration());
}

internal static ж<AuditAnnotationApplyConfiguration> WithKey⁔(/*this*/ ж<AuditAnnotationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Key = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AuditAnnotationApplyConfiguration> WithValueExpression⁔(/*this*/ ж<AuditAnnotationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ValueExpression = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package

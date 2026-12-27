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

namespace go.k8s.io.client_go.applyconfigurations.flowcontrol;

using flowcontrolv1beta1 = global::go.k8s.io.api.flowcontrol.v1beta1_package;
using v1beta1 = global::go.k8s.io.api.flowcontrol.v1beta1_package;

partial class v1beta1_package {

partial struct SubjectApplyConfiguration {
    public ж<flowcontrolv1beta1.SubjectKind> Kind; /*`json:"kind,omitempty"`*/
    public ж<UserSubjectApplyConfiguration> User; /*`json:"user,omitempty"`*/
    public ж<GroupSubjectApplyConfiguration> Group; /*`json:"group,omitempty"`*/
    public ж<ServiceAccountSubjectApplyConfiguration> ServiceAccount; /*`json:"serviceAccount,omitempty"`*/
}

public static ж<SubjectApplyConfiguration> Subject() {
    return Ꮡ(new SubjectApplyConfiguration());
}

internal static ж<SubjectApplyConfiguration> WithKind⁔(/*this*/ ж<SubjectApplyConfiguration> Ꮡb, flowcontrolv1beta1.SubjectKind valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SubjectApplyConfiguration> WithUser⁔(/*this*/ ж<SubjectApplyConfiguration> Ꮡb, ж<UserSubjectApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.User = value;
    return Ꮡb;
}

internal static ж<SubjectApplyConfiguration> WithGroup⁔(/*this*/ ж<SubjectApplyConfiguration> Ꮡb, ж<GroupSubjectApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Group = value;
    return Ꮡb;
}

internal static ж<SubjectApplyConfiguration> WithServiceAccount⁔(/*this*/ ж<SubjectApplyConfiguration> Ꮡb, ж<ServiceAccountSubjectApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ServiceAccount = value;
    return Ꮡb;
}

} // end v1beta1_package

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

namespace go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2;

using v1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;
using coordinationv1alpha2 = global::go.k8s.io.client_go.applyconfigurations.coordination.v1alpha2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedcoordinationv1alpha2 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeLeaseCandidates {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>, ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidateList>, ж<k8s.io.client_go.applyconfigurations.coordination.v1alpha2_package.LeaseCandidateApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidateList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.coordination.v1alpha2_package.LeaseCandidateApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoordinationV1alpha2> Fake;
}

internal static typedcoordinationv1alpha2.LeaseCandidateInterface newFakeLeaseCandidates(ж<FakeCoordinationV1alpha2> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha2.SchemeGroupVersion.WithResource("leasecandidates");
    var evalᴛ2 = v1alpha2.SchemeGroupVersion.WithKind("LeaseCandidate");
    return new fakeLeaseCandidatesжLeaseCandidateInterface(Ꮡ(new fakeLeaseCandidates(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha2.LeaseCandidate>, ж<v1alpha2.LeaseCandidateList>, ж<coordinationv1alpha2.LeaseCandidateApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha2.LeaseCandidate>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha2.LeaseCandidateList>>, gentype.namedObjectΔshapeDyn<ж<coordinationv1alpha2.LeaseCandidateApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeLeaseCandidates.func1")] () => Ꮡ(new v1alpha2.LeaseCandidate()),
            [GoFunc("newFakeLeaseCandidates.func2")] () => Ꮡ(new v1alpha2.LeaseCandidateList()),
            [GoFunc("newFakeLeaseCandidates.func3")] (ж<v1alpha2.LeaseCandidateList> dst, ж<v1alpha2.LeaseCandidateList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeLeaseCandidates.func4")] (ж<v1alpha2.LeaseCandidateList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeLeaseCandidates.func5")] (ж<v1alpha2.LeaseCandidateList> list, slice<ж<v1alpha2.LeaseCandidate>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package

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

namespace go.k8s.io.client_go.kubernetes.typed.apps.v1beta1;

using v1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using appsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.apps.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedappsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeControllerRevisions {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.apps.v1beta1_package.ControllerRevision>, ж<k8s.io.api.apps.v1beta1_package.ControllerRevisionList>, ж<k8s.io.client_go.applyconfigurations.apps.v1beta1_package.ControllerRevisionApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1beta1_package.ControllerRevision>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1beta1_package.ControllerRevisionList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1beta1_package.ControllerRevisionApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAppsV1beta1> Fake;
}

internal static typedappsv1beta1.ControllerRevisionInterface newFakeControllerRevisions(ж<FakeAppsV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("controllerrevisions");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("ControllerRevision");
    return new fakeControllerRevisionsжControllerRevisionInterface(Ꮡ(new fakeControllerRevisions(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.ControllerRevision>, ж<v1beta1.ControllerRevisionList>, ж<appsv1beta1.ControllerRevisionApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.ControllerRevision>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.ControllerRevisionList>>, gentype.namedObjectΔshapeDyn<ж<appsv1beta1.ControllerRevisionApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeControllerRevisions.func1")] () => Ꮡ(new v1beta1.ControllerRevision()),
            [GoFunc("newFakeControllerRevisions.func2")] () => Ꮡ(new v1beta1.ControllerRevisionList()),
            [GoFunc("newFakeControllerRevisions.func3")] (ж<v1beta1.ControllerRevisionList> dst, ж<v1beta1.ControllerRevisionList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeControllerRevisions.func4")] (ж<v1beta1.ControllerRevisionList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeControllerRevisions.func5")] (ж<v1beta1.ControllerRevisionList> list, slice<ж<v1beta1.ControllerRevision>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package

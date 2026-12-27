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

namespace go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1;

using v1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using lifecyclev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedlifecyclev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeEvictionRequests {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionRequestList>, ж<k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package.EvictionRequestApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionRequestList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package.EvictionRequestApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeLifecycleV1alpha1> Fake;
}

internal static typedlifecyclev1alpha1.EvictionRequestInterface newFakeEvictionRequests(ж<FakeLifecycleV1alpha1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("evictionrequests");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("EvictionRequest");
    return new fakeEvictionRequestsжEvictionRequestInterface(Ꮡ(new fakeEvictionRequests(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.EvictionRequest>, ж<v1alpha1.EvictionRequestList>, ж<lifecyclev1alpha1.EvictionRequestApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.EvictionRequest>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.EvictionRequestList>>, gentype.namedObjectΔshapeDyn<ж<lifecyclev1alpha1.EvictionRequestApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeEvictionRequests.func1")] () => Ꮡ(new v1alpha1.EvictionRequest()),
            [GoFunc("newFakeEvictionRequests.func2")] () => Ꮡ(new v1alpha1.EvictionRequestList()),
            [GoFunc("newFakeEvictionRequests.func3")] (ж<v1alpha1.EvictionRequestList> dst, ж<v1alpha1.EvictionRequestList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeEvictionRequests.func4")] (ж<v1alpha1.EvictionRequestList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeEvictionRequests.func5")] (ж<v1alpha1.EvictionRequestList> list, slice<ж<v1alpha1.EvictionRequest>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package

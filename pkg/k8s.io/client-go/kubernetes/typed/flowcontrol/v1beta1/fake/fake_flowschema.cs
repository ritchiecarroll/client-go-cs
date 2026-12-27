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

namespace go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1;

using v1beta1 = global::go.k8s.io.api.flowcontrol.v1beta1_package;
using flowcontrolv1beta1 = global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedflowcontrolv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeFlowSchemas {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.flowcontrol.v1beta1_package.FlowSchema>, ж<k8s.io.api.flowcontrol.v1beta1_package.FlowSchemaList>, ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta1_package.FlowSchemaApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta1_package.FlowSchema>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta1_package.FlowSchemaList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta1_package.FlowSchemaApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeFlowcontrolV1beta1> Fake;
}

internal static typedflowcontrolv1beta1.FlowSchemaInterface newFakeFlowSchemas(ж<FakeFlowcontrolV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("flowschemas");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("FlowSchema");
    return new fakeFlowSchemasжFlowSchemaInterface(Ꮡ(new fakeFlowSchemas(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.FlowSchema>, ж<v1beta1.FlowSchemaList>, ж<flowcontrolv1beta1.FlowSchemaApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.FlowSchema>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.FlowSchemaList>>, gentype.namedObjectΔshapeDyn<ж<flowcontrolv1beta1.FlowSchemaApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeFlowSchemas.func1")] () => Ꮡ(new v1beta1.FlowSchema()),
            [GoFunc("newFakeFlowSchemas.func2")] () => Ꮡ(new v1beta1.FlowSchemaList()),
            [GoFunc("newFakeFlowSchemas.func3")] (ж<v1beta1.FlowSchemaList> dst, ж<v1beta1.FlowSchemaList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeFlowSchemas.func4")] (ж<v1beta1.FlowSchemaList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeFlowSchemas.func5")] (ж<v1beta1.FlowSchemaList> list, slice<ж<v1beta1.FlowSchema>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package

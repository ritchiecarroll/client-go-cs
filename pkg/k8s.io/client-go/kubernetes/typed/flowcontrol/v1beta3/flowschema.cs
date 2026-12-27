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

namespace go.k8s.io.client_go.kubernetes.typed.flowcontrol;

using context = context_package;
using flowcontrolv1beta3 = global::go.k8s.io.api.flowcontrol.v1beta3_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsflowcontrolv1beta3 = global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta3_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta3_package {

partial interface FlowSchemasGetter {
    FlowSchemaInterface FlowSchemas();
}

partial interface FlowSchemaInterface {
    (ж<flowcontrolv1beta3.FlowSchema>, error) Create(context.Context ctx, ж<flowcontrolv1beta3.FlowSchema> flowSchema, v1.CreateOptions opts);
    (ж<flowcontrolv1beta3.FlowSchema>, error) Update(context.Context ctx, ж<flowcontrolv1beta3.FlowSchema> flowSchema, v1.UpdateOptions opts);
    (ж<flowcontrolv1beta3.FlowSchema>, error) UpdateStatus(context.Context ctx, ж<flowcontrolv1beta3.FlowSchema> flowSchema, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<flowcontrolv1beta3.FlowSchema>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<flowcontrolv1beta3.FlowSchemaList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<flowcontrolv1beta3.FlowSchema> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<flowcontrolv1beta3.FlowSchema> result, error err) Apply(context.Context ctx, ж<applyconfigurationsflowcontrolv1beta3.FlowSchemaApplyConfiguration> flowSchema, v1.ApplyOptions opts);
    (ж<flowcontrolv1beta3.FlowSchema> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsflowcontrolv1beta3.FlowSchemaApplyConfiguration> flowSchema, v1.ApplyOptions opts);
}

partial struct flowSchemas {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.flowcontrol.v1beta3_package.FlowSchema>, ж<k8s.io.api.flowcontrol.v1beta3_package.FlowSchemaList>, ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta3_package.FlowSchemaApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta3_package.FlowSchema>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta3_package.FlowSchemaList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta3_package.FlowSchemaApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<flowSchemas> newFlowSchemas(ж<FlowcontrolV1beta3Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<flowcontrolv1beta3.FlowSchema>, gentype.objectWithMetaΔshapeDyn<ж<flowcontrolv1beta3.FlowSchema>>>();
    return Ꮡ(new flowSchemas(
        gentype.NewClientWithListAndApply<ж<flowcontrolv1beta3.FlowSchema>, ж<flowcontrolv1beta3.FlowSchemaList>, ж<applyconfigurationsflowcontrolv1beta3.FlowSchemaApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<flowcontrolv1beta3.FlowSchema>>, gentype.runtimeꓸObjectΔshapeDyn<ж<flowcontrolv1beta3.FlowSchemaList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsflowcontrolv1beta3.FlowSchemaApplyConfiguration>>>(
            "flowschemas",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newFlowSchemas.func1")] () => Ꮡ(new flowcontrolv1beta3.FlowSchema()),
            [GoFunc("newFlowSchemas.func2")] () => Ꮡ(new flowcontrolv1beta3.FlowSchemaList()),
            evalᴛ2)
    ));
}

} // end v1beta3_package

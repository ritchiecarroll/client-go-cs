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
using flowcontrolv1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsflowcontrolv1beta2 = global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta2_package {

partial interface PriorityLevelConfigurationsGetter {
    PriorityLevelConfigurationInterface PriorityLevelConfigurations();
}

partial interface PriorityLevelConfigurationInterface {
    (ж<flowcontrolv1beta2.PriorityLevelConfiguration>, error) Create(context.Context ctx, ж<flowcontrolv1beta2.PriorityLevelConfiguration> priorityLevelConfiguration, v1.CreateOptions opts);
    (ж<flowcontrolv1beta2.PriorityLevelConfiguration>, error) Update(context.Context ctx, ж<flowcontrolv1beta2.PriorityLevelConfiguration> priorityLevelConfiguration, v1.UpdateOptions opts);
    (ж<flowcontrolv1beta2.PriorityLevelConfiguration>, error) UpdateStatus(context.Context ctx, ж<flowcontrolv1beta2.PriorityLevelConfiguration> priorityLevelConfiguration, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<flowcontrolv1beta2.PriorityLevelConfiguration>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<flowcontrolv1beta2.PriorityLevelConfigurationList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<flowcontrolv1beta2.PriorityLevelConfiguration> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<flowcontrolv1beta2.PriorityLevelConfiguration> result, error err) Apply(context.Context ctx, ж<applyconfigurationsflowcontrolv1beta2.PriorityLevelConfigurationApplyConfiguration> priorityLevelConfiguration, v1.ApplyOptions opts);
    (ж<flowcontrolv1beta2.PriorityLevelConfiguration> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsflowcontrolv1beta2.PriorityLevelConfigurationApplyConfiguration> priorityLevelConfiguration, v1.ApplyOptions opts);
}

partial struct priorityLevelConfigurations {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.flowcontrol.v1beta2_package.PriorityLevelConfiguration>, ж<k8s.io.api.flowcontrol.v1beta2_package.PriorityLevelConfigurationList>, ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package.PriorityLevelConfigurationApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta2_package.PriorityLevelConfiguration>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta2_package.PriorityLevelConfigurationList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package.PriorityLevelConfigurationApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<priorityLevelConfigurations> newPriorityLevelConfigurations(ж<FlowcontrolV1beta2Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<flowcontrolv1beta2.PriorityLevelConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<flowcontrolv1beta2.PriorityLevelConfiguration>>>();
    return Ꮡ(new priorityLevelConfigurations(
        gentype.NewClientWithListAndApply<ж<flowcontrolv1beta2.PriorityLevelConfiguration>, ж<flowcontrolv1beta2.PriorityLevelConfigurationList>, ж<applyconfigurationsflowcontrolv1beta2.PriorityLevelConfigurationApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<flowcontrolv1beta2.PriorityLevelConfiguration>>, gentype.runtimeꓸObjectΔshapeDyn<ж<flowcontrolv1beta2.PriorityLevelConfigurationList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsflowcontrolv1beta2.PriorityLevelConfigurationApplyConfiguration>>>(
            "prioritylevelconfigurations",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newPriorityLevelConfigurations.func1")] () => Ꮡ(new flowcontrolv1beta2.PriorityLevelConfiguration()),
            [GoFunc("newPriorityLevelConfigurations.func2")] () => Ꮡ(new flowcontrolv1beta2.PriorityLevelConfigurationList()),
            evalᴛ2)
    ));
}

} // end v1beta2_package

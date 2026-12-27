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

namespace go.k8s.io.client_go.kubernetes.typed.extensions;

using context = context_package;
using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsextensionsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface DaemonSetsGetter {
    DaemonSetInterface DaemonSets(@string @namespace);
}

partial interface DaemonSetInterface {
    (ж<extensionsv1beta1.DaemonSet>, error) Create(context.Context ctx, ж<extensionsv1beta1.DaemonSet> daemonSet, v1.CreateOptions opts);
    (ж<extensionsv1beta1.DaemonSet>, error) Update(context.Context ctx, ж<extensionsv1beta1.DaemonSet> daemonSet, v1.UpdateOptions opts);
    (ж<extensionsv1beta1.DaemonSet>, error) UpdateStatus(context.Context ctx, ж<extensionsv1beta1.DaemonSet> daemonSet, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<extensionsv1beta1.DaemonSet>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<extensionsv1beta1.DaemonSetList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<extensionsv1beta1.DaemonSet> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<extensionsv1beta1.DaemonSet> result, error err) Apply(context.Context ctx, ж<applyconfigurationsextensionsv1beta1.DaemonSetApplyConfiguration> daemonSet, v1.ApplyOptions opts);
    (ж<extensionsv1beta1.DaemonSet> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsextensionsv1beta1.DaemonSetApplyConfiguration> daemonSet, v1.ApplyOptions opts);
}

partial struct daemonSets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.extensions.v1beta1_package.DaemonSet>, ж<k8s.io.api.extensions.v1beta1_package.DaemonSetList>, ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.DaemonSetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.DaemonSet>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.DaemonSetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.DaemonSetApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<daemonSets> newDaemonSets(ж<ExtensionsV1beta1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<extensionsv1beta1.DaemonSet>, gentype.objectWithMetaΔshapeDyn<ж<extensionsv1beta1.DaemonSet>>>();
    return Ꮡ(new daemonSets(
        gentype.NewClientWithListAndApply<ж<extensionsv1beta1.DaemonSet>, ж<extensionsv1beta1.DaemonSetList>, ж<applyconfigurationsextensionsv1beta1.DaemonSetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<extensionsv1beta1.DaemonSet>>, gentype.runtimeꓸObjectΔshapeDyn<ж<extensionsv1beta1.DaemonSetList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsextensionsv1beta1.DaemonSetApplyConfiguration>>>(
            "daemonsets",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newDaemonSets.func1")] () => Ꮡ(new extensionsv1beta1.DaemonSet()),
            [GoFunc("newDaemonSets.func2")] () => Ꮡ(new extensionsv1beta1.DaemonSetList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package

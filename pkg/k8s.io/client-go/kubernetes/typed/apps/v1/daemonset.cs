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

namespace go.k8s.io.client_go.kubernetes.typed.apps;

using context = context_package;
using appsv1 = global::go.k8s.io.api.apps.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsappsv1 = global::go.k8s.io.client_go.applyconfigurations.apps.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface DaemonSetsGetter {
    DaemonSetInterface DaemonSets(@string @namespace);
}

partial interface DaemonSetInterface {
    (ж<appsv1.DaemonSet>, error) Create(context.Context ctx, ж<appsv1.DaemonSet> daemonSet, metav1.CreateOptions opts);
    (ж<appsv1.DaemonSet>, error) Update(context.Context ctx, ж<appsv1.DaemonSet> daemonSet, metav1.UpdateOptions opts);
    (ж<appsv1.DaemonSet>, error) UpdateStatus(context.Context ctx, ж<appsv1.DaemonSet> daemonSet, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<appsv1.DaemonSet>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<appsv1.DaemonSetList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<appsv1.DaemonSet> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<appsv1.DaemonSet> result, error err) Apply(context.Context ctx, ж<applyconfigurationsappsv1.DaemonSetApplyConfiguration> daemonSet, metav1.ApplyOptions opts);
    (ж<appsv1.DaemonSet> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsappsv1.DaemonSetApplyConfiguration> daemonSet, metav1.ApplyOptions opts);
}

partial struct daemonSets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.apps.v1_package.DaemonSet>, ж<k8s.io.api.apps.v1_package.DaemonSetList>, ж<k8s.io.client_go.applyconfigurations.apps.v1_package.DaemonSetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1_package.DaemonSet>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1_package.DaemonSetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1_package.DaemonSetApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<daemonSets> newDaemonSets(ж<AppsV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<appsv1.DaemonSet>, gentype.objectWithMetaΔshapeDyn<ж<appsv1.DaemonSet>>>();
    return Ꮡ(new daemonSets(
        gentype.NewClientWithListAndApply<ж<appsv1.DaemonSet>, ж<appsv1.DaemonSetList>, ж<applyconfigurationsappsv1.DaemonSetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<appsv1.DaemonSet>>, gentype.runtimeꓸObjectΔshapeDyn<ж<appsv1.DaemonSetList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsappsv1.DaemonSetApplyConfiguration>>>(
            "daemonsets",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newDaemonSets.func1")] () => Ꮡ(new appsv1.DaemonSet()),
            [GoFunc("newDaemonSets.func2")] () => Ꮡ(new appsv1.DaemonSetList()),
            evalᴛ2)
    ));
}

} // end v1_package

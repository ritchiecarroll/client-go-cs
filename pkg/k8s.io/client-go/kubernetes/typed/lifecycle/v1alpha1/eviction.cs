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

namespace go.k8s.io.client_go.kubernetes.typed.lifecycle;

using context = context_package;
using lifecyclev1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationslifecyclev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha1_package {

partial interface EvictionsGetter {
    EvictionInterface Evictions(@string @namespace);
}

partial interface EvictionInterface {
    (ж<lifecyclev1alpha1.Eviction>, error) Create(context.Context ctx, ж<lifecyclev1alpha1.Eviction> eviction, v1.CreateOptions opts);
    (ж<lifecyclev1alpha1.Eviction>, error) Update(context.Context ctx, ж<lifecyclev1alpha1.Eviction> eviction, v1.UpdateOptions opts);
    (ж<lifecyclev1alpha1.Eviction>, error) UpdateStatus(context.Context ctx, ж<lifecyclev1alpha1.Eviction> eviction, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<lifecyclev1alpha1.Eviction>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<lifecyclev1alpha1.EvictionList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<lifecyclev1alpha1.Eviction> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<lifecyclev1alpha1.Eviction> result, error err) Apply(context.Context ctx, ж<applyconfigurationslifecyclev1alpha1.EvictionApplyConfiguration> eviction, v1.ApplyOptions opts);
    (ж<lifecyclev1alpha1.Eviction> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationslifecyclev1alpha1.EvictionApplyConfiguration> eviction, v1.ApplyOptions opts);
}

partial struct evictions {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.lifecycle.v1alpha1_package.Eviction>, ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionList>, ж<k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package.EvictionApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.lifecycle.v1alpha1_package.Eviction>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package.EvictionApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<evictions> newEvictions(ж<LifecycleV1alpha1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<lifecyclev1alpha1.Eviction>, gentype.objectWithMetaΔshapeDyn<ж<lifecyclev1alpha1.Eviction>>>();
    return Ꮡ(new evictions(
        gentype.NewClientWithListAndApply<ж<lifecyclev1alpha1.Eviction>, ж<lifecyclev1alpha1.EvictionList>, ж<applyconfigurationslifecyclev1alpha1.EvictionApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<lifecyclev1alpha1.Eviction>>, gentype.runtimeꓸObjectΔshapeDyn<ж<lifecyclev1alpha1.EvictionList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationslifecyclev1alpha1.EvictionApplyConfiguration>>>(
            "evictions",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newEvictions.func1")] () => Ꮡ(new lifecyclev1alpha1.Eviction()),
            [GoFunc("newEvictions.func2")] () => Ꮡ(new lifecyclev1alpha1.EvictionList()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package

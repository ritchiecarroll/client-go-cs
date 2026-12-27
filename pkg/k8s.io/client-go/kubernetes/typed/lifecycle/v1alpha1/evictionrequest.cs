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

partial interface EvictionRequestsGetter {
    EvictionRequestInterface EvictionRequests(@string @namespace);
}

partial interface EvictionRequestInterface {
    (ж<lifecyclev1alpha1.EvictionRequest>, error) Create(context.Context ctx, ж<lifecyclev1alpha1.EvictionRequest> evictionRequest, v1.CreateOptions opts);
    (ж<lifecyclev1alpha1.EvictionRequest>, error) Update(context.Context ctx, ж<lifecyclev1alpha1.EvictionRequest> evictionRequest, v1.UpdateOptions opts);
    (ж<lifecyclev1alpha1.EvictionRequest>, error) UpdateStatus(context.Context ctx, ж<lifecyclev1alpha1.EvictionRequest> evictionRequest, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<lifecyclev1alpha1.EvictionRequest>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<lifecyclev1alpha1.EvictionRequestList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<lifecyclev1alpha1.EvictionRequest> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<lifecyclev1alpha1.EvictionRequest> result, error err) Apply(context.Context ctx, ж<applyconfigurationslifecyclev1alpha1.EvictionRequestApplyConfiguration> evictionRequest, v1.ApplyOptions opts);
    (ж<lifecyclev1alpha1.EvictionRequest> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationslifecyclev1alpha1.EvictionRequestApplyConfiguration> evictionRequest, v1.ApplyOptions opts);
}

partial struct evictionRequests {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionRequestList>, ж<k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package.EvictionRequestApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.lifecycle.v1alpha1_package.EvictionRequestList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package.EvictionRequestApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<evictionRequests> newEvictionRequests(ж<LifecycleV1alpha1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<lifecyclev1alpha1.EvictionRequest>, gentype.objectWithMetaΔshapeDyn<ж<lifecyclev1alpha1.EvictionRequest>>>();
    return Ꮡ(new evictionRequests(
        gentype.NewClientWithListAndApply<ж<lifecyclev1alpha1.EvictionRequest>, ж<lifecyclev1alpha1.EvictionRequestList>, ж<applyconfigurationslifecyclev1alpha1.EvictionRequestApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<lifecyclev1alpha1.EvictionRequest>>, gentype.runtimeꓸObjectΔshapeDyn<ж<lifecyclev1alpha1.EvictionRequestList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationslifecyclev1alpha1.EvictionRequestApplyConfiguration>>>(
            "evictionrequests",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newEvictionRequests.func1")] () => Ꮡ(new lifecyclev1alpha1.EvictionRequest()),
            [GoFunc("newEvictionRequests.func2")] () => Ꮡ(new lifecyclev1alpha1.EvictionRequestList()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package

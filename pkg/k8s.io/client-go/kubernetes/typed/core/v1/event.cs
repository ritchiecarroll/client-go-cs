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

namespace go.k8s.io.client_go.kubernetes.typed.core;

using context = context_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationscorev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface EventsGetter {
    EventInterface Events(@string @namespace);
}

partial interface EventInterface :
    EventExpansion
{
    (ж<corev1.Event>, error) Create(context.Context ctx, ж<corev1.Event> @event, metav1.CreateOptions opts);
    (ж<corev1.Event>, error) Update(context.Context ctx, ж<corev1.Event> @event, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<corev1.Event>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<corev1.EventList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<corev1.Event> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<corev1.Event> result, error err) Apply(context.Context ctx, ж<applyconfigurationscorev1.EventApplyConfiguration> @event, metav1.ApplyOptions opts);
}

partial struct events {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.core.v1_package.Event>, ж<k8s.io.api.core.v1_package.EventList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.EventApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.Event>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.EventList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.EventApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<events> newEvents(ж<CoreV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<corev1.Event>, gentype.objectWithMetaΔshapeDyn<ж<corev1.Event>>>();
    return Ꮡ(new events(
        gentype.NewClientWithListAndApply<ж<corev1.Event>, ж<corev1.EventList>, ж<applyconfigurationscorev1.EventApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<corev1.Event>>, gentype.runtimeꓸObjectΔshapeDyn<ж<corev1.EventList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationscorev1.EventApplyConfiguration>>>(
            "events",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newEvents.func1")] () => Ꮡ(new corev1.Event()),
            [GoFunc("newEvents.func2")] () => Ꮡ(new corev1.EventList()),
            evalᴛ2)
    ));
}

} // end v1_package

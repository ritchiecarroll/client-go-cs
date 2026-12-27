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

namespace go.k8s.io.client_go.kubernetes.typed.events;

using context = context_package;
using eventsv1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationseventsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.events.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface EventsGetter {
    EventInterface Events(@string @namespace);
}

partial interface EventInterface :
    EventExpansion
{
    (ж<eventsv1beta1.Event>, error) Create(context.Context ctx, ж<eventsv1beta1.Event> @event, v1.CreateOptions opts);
    (ж<eventsv1beta1.Event>, error) Update(context.Context ctx, ж<eventsv1beta1.Event> @event, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<eventsv1beta1.Event>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<eventsv1beta1.EventList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<eventsv1beta1.Event> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<eventsv1beta1.Event> result, error err) Apply(context.Context ctx, ж<applyconfigurationseventsv1beta1.EventApplyConfiguration> @event, v1.ApplyOptions opts);
}

partial struct events {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.events.v1beta1_package.Event>, ж<k8s.io.api.events.v1beta1_package.EventList>, ж<k8s.io.client_go.applyconfigurations.events.v1beta1_package.EventApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.events.v1beta1_package.Event>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.events.v1beta1_package.EventList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.events.v1beta1_package.EventApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<events> newEvents(ж<EventsV1beta1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<eventsv1beta1.Event>, gentype.objectWithMetaΔshapeDyn<ж<eventsv1beta1.Event>>>();
    return Ꮡ(new events(
        gentype.NewClientWithListAndApply<ж<eventsv1beta1.Event>, ж<eventsv1beta1.EventList>, ж<applyconfigurationseventsv1beta1.EventApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<eventsv1beta1.Event>>, gentype.runtimeꓸObjectΔshapeDyn<ж<eventsv1beta1.EventList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationseventsv1beta1.EventApplyConfiguration>>>(
            "events",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newEvents.func1")] () => Ꮡ(new eventsv1beta1.Event()),
            [GoFunc("newEvents.func2")] () => Ꮡ(new eventsv1beta1.EventList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package

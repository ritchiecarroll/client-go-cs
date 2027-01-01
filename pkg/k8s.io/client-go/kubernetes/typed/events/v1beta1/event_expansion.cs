/*
Copyright 2019 The Kubernetes Authors.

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
using fmt = fmt_package;
using v1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.api.events;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class v1beta1_package {

partial interface EventExpansion {
    (ж<v1beta1.Event>, error) CreateWithEventNamespace(ж<v1beta1.Event> @event);
    (ж<v1beta1.Event>, error) UpdateWithEventNamespace(ж<v1beta1.Event> @event);
    (ж<v1beta1.Event>, error) PatchWithEventNamespace(ж<v1beta1.Event> @event, slice<byte> data);
}

internal static partial (ж<v1beta1.Event>, error) CreateWithEventNamespace⁔(/*this*/ ref events e, ж<v1beta1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    if (e.GetNamespace() != ""u8 && ((e.GetNamespace()) is var evalᴛ1 && @event.Namespace != evalᴛ1)) {
        var evalᴛ2 = e.GetNamespace();
        return (default, fmt.Errorf("can't create an event with namespace '%v' in namespace '%v'"u8, @event.Namespace, evalᴛ2));
    }
    var result = Ꮡ(new v1beta1.Event());
    var err = e.GetClient().Post().NamespaceIfScoped(@event.Namespace, len(@event.Namespace) > 0).Resource("events").Body(Ꮡevent.OrTypedNil()).Do(context.Background()).Into(new v1beta1.EventжObject(result));
    return (result, err);
}

internal static partial (ж<v1beta1.Event>, error) UpdateWithEventNamespace⁔(/*this*/ ref events e, ж<v1beta1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    if (e.GetNamespace() != ""u8 && ((e.GetNamespace()) is var evalᴛ1 && @event.Namespace != evalᴛ1)) {
        var evalᴛ2 = e.GetNamespace();
        return (default, fmt.Errorf("can't update an event with namespace '%v' in namespace '%v'"u8, @event.Namespace, evalᴛ2));
    }
    var result = Ꮡ(new v1beta1.Event());
    var err = e.GetClient().Put().NamespaceIfScoped(@event.Namespace, len(@event.Namespace) > 0).Resource("events").Name(@event.Name).Body(Ꮡevent.OrTypedNil()).Do(context.Background()).Into(new v1beta1.EventжObject(result));
    return (result, err);
}

internal static partial (ж<v1beta1.Event>, error) PatchWithEventNamespace⁔(/*this*/ ref events e, ж<v1beta1.Event> Ꮡevent, slice<byte> data) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    if (e.GetNamespace() != ""u8 && ((e.GetNamespace()) is var evalᴛ1 && @event.Namespace != evalᴛ1)) {
        var evalᴛ2 = e.GetNamespace();
        return (default, fmt.Errorf("can't patch an event with namespace '%v' in namespace '%v'"u8, @event.Namespace, evalᴛ2));
    }
    var result = Ꮡ(new v1beta1.Event());
    var err = e.GetClient().Patch(types.StrategicMergePatchType).NamespaceIfScoped(@event.Namespace, len(@event.Namespace) > 0).Resource("events").Name(@event.Name).Body(data).Do(context.Background()).Into(new v1beta1.EventжObject(result));
    return (result, err);
}

} // end v1beta1_package

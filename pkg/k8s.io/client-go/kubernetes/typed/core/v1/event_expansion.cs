/*
Copyright 2016 The Kubernetes Authors.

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
using fmt = fmt_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using @ref = global::go.k8s.io.client_go.tools.reference_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;

partial class v1_package {

partial interface EventExpansion {
    (ж<v1.Event>, error) CreateWithEventNamespace(ж<v1.Event> @event);
    (ж<v1.Event>, error) UpdateWithEventNamespace(ж<v1.Event> @event);
    (ж<v1.Event>, error) PatchWithEventNamespace(ж<v1.Event> @event, slice<byte> data);
    (ж<v1.EventList>, error) Search(ж<runtime.Scheme> scheme, runtime.Object objOrRef);
    (ж<v1.Event>, error) CreateWithEventNamespaceWithContext(context.Context ctx, ж<v1.Event> @event);
    (ж<v1.Event>, error) UpdateWithEventNamespaceWithContext(context.Context ctx, ж<v1.Event> @event);
    (ж<v1.Event>, error) PatchWithEventNamespaceWithContext(context.Context ctx, ж<v1.Event> @event, slice<byte> data);
    (ж<v1.EventList>, error) SearchWithContext(context.Context ctx, ж<runtime.Scheme> scheme, runtime.Object objOrRef);
    fields.Selector GetFieldSelector(ж<@string> involvedObjectName, ж<@string> involvedObjectNamespace, ж<@string> involvedObjectKind, ж<@string> involvedObjectUID);
}

internal static partial (ж<v1.Event>, error) CreateWithEventNamespace⁔(/*this*/ ref events e, ж<v1.Event> @event) {
    return e.CreateWithEventNamespaceWithContext(context.Background(), @event);
}

internal static partial (ж<v1.Event>, error) CreateWithEventNamespaceWithContext⁔(/*this*/ ref events e, context.Context ctx, ж<v1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    if (e.GetNamespace() != ""u8 && ((e.GetNamespace()) is var evalᴛ1 && @event.Namespace != evalᴛ1)) {
        var evalᴛ2 = e.GetNamespace();
        return (default, fmt.Errorf("can't create an event with namespace '%v' in namespace '%v'"u8, @event.Namespace, evalᴛ2));
    }
    var result = Ꮡ(new v1.Event());
    var err = e.GetClient().Post().NamespaceIfScoped(@event.Namespace, len(@event.Namespace) > 0).Resource("events").Body(Ꮡevent.OrTypedNil()).Do(ctx).Into(new v1.EventжObject(result));
    return (result, err);
}

internal static partial (ж<v1.Event>, error) UpdateWithEventNamespace⁔(/*this*/ ref events e, ж<v1.Event> @event) {
    return e.UpdateWithEventNamespaceWithContext(context.Background(), @event);
}

internal static partial (ж<v1.Event>, error) UpdateWithEventNamespaceWithContext⁔(/*this*/ ref events e, context.Context ctx, ж<v1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    if (e.GetNamespace() != ""u8 && ((e.GetNamespace()) is var evalᴛ1 && @event.Namespace != evalᴛ1)) {
        var evalᴛ2 = e.GetNamespace();
        return (default, fmt.Errorf("can't update an event with namespace '%v' in namespace '%v'"u8, @event.Namespace, evalᴛ2));
    }
    var result = Ꮡ(new v1.Event());
    var err = e.GetClient().Put().NamespaceIfScoped(@event.Namespace, len(@event.Namespace) > 0).Resource("events").Name(@event.Name).Body(Ꮡevent.OrTypedNil()).Do(ctx).Into(new v1.EventжObject(result));
    return (result, err);
}

internal static partial (ж<v1.Event>, error) PatchWithEventNamespace⁔(/*this*/ ref events e, ж<v1.Event> incompleteEvent, slice<byte> data) {
    return e.PatchWithEventNamespaceWithContext(context.Background(), incompleteEvent, data);
}

internal static partial (ж<v1.Event>, error) PatchWithEventNamespaceWithContext⁔(/*this*/ ref events e, context.Context ctx, ж<v1.Event> ᏑincompleteEvent, slice<byte> data) {
    ref var incompleteEvent = ref ᏑincompleteEvent.DerefOrNull();

    if (e.GetNamespace() != ""u8 && ((e.GetNamespace()) is var evalᴛ1 && incompleteEvent.Namespace != evalᴛ1)) {
        var evalᴛ2 = e.GetNamespace();
        return (default, fmt.Errorf("can't patch an event with namespace '%v' in namespace '%v'"u8, incompleteEvent.Namespace, evalᴛ2));
    }
    var result = Ꮡ(new v1.Event());
    var err = e.GetClient().Patch(types.StrategicMergePatchType).NamespaceIfScoped(incompleteEvent.Namespace, len(incompleteEvent.Namespace) > 0).Resource("events").Name(incompleteEvent.Name).Body(data).Do(ctx).Into(new v1.EventжObject(result));
    return (result, err);
}

internal static partial (ж<v1.EventList>, error) Search⁔(/*this*/ ref events e, ж<runtime.Scheme> scheme, runtime.Object objOrRef) {
    return e.SearchWithContext(context.Background(), scheme, objOrRef);
}

internal static partial (ж<v1.EventList>, error) SearchWithContext⁔(/*this*/ ref events e, context.Context ctx, ж<runtime.Scheme> scheme, runtime.Object objOrRef) {
    var (refΔ1, err) = @ref.GetReference(scheme, objOrRef);
    if (err != nil) {
        return (default, err);
    }
    if (len(e.GetNamespace()) > 0 && ((e.GetNamespace()) is var evalᴛ1 && refΔ1.Namespace != evalᴛ1)) {
        var evalᴛ2 = e.GetNamespace();
        return (default, fmt.Errorf("won't be able to find any events of namespace '%v' in namespace '%v'"u8, refΔ1.Namespace, evalᴛ2));
    }
    ref var stringRefKind = ref heap<@string>((@string)refΔ1.Kind, out var ᏑstringRefKind);
    ж<@string> refKind = default;
    if (len(stringRefKind) > 0) {
        refKind = ᏑstringRefKind;
    }
    ref var stringRefUID = ref heap<@string>((@string)refΔ1.UID, out var ᏑstringRefUID);
    ж<@string> refUID = default;
    if (len(stringRefUID) > 0) {
        refUID = ᏑstringRefUID;
    }
    var fieldSelector = e.GetFieldSelector(refΔ1.ᏑName, refΔ1.ᏑNamespace, refKind, refUID);
    return e.ClientWithListAndApply.List(ctx, new metav1.ListOptions(FieldSelector: fieldSelector.String()));
}

internal static fields.Selector GetFieldSelector⁔(/*this*/ ref events e, ж<@string> ᏑinvolvedObjectName, ж<@string> ᏑinvolvedObjectNamespace, ж<@string> ᏑinvolvedObjectKind, ж<@string> ᏑinvolvedObjectUID) {
    ref var involvedObjectName = ref ᏑinvolvedObjectName.DerefOrNull();
    ref var involvedObjectNamespace = ref ᏑinvolvedObjectNamespace.DerefOrNull();
    ref var involvedObjectKind = ref ᏑinvolvedObjectKind.DerefOrNull();
    ref var involvedObjectUID = ref ᏑinvolvedObjectUID.DerefOrNull();

    var field = new fields.Set(new map<@string, @string>{});
    if (ᏑinvolvedObjectName != nil) {
        field["involvedObject.name"] = involvedObjectName;
    }
    if (ᏑinvolvedObjectNamespace != nil) {
        field["involvedObject.namespace"] = involvedObjectNamespace;
    }
    if (ᏑinvolvedObjectKind != nil) {
        field["involvedObject.kind"] = involvedObjectKind;
    }
    if (ᏑinvolvedObjectUID != nil) {
        field["involvedObject.uid"] = involvedObjectUID;
    }
    return field.AsSelector();
}

public static @string GetInvolvedObjectNameFieldLabel(@string version) {
    return "involvedObject.name";
}

partial struct EventSinkImpl {
    public EventInterface Interface;
}

internal static partial (ж<v1.Event>, error) Create⁔(/*this*/ ref EventSinkImpl e, ж<v1.Event> @event) {
    return e.Interface.CreateWithEventNamespace(@event);
}

internal static partial (ж<v1.Event>, error) Update⁔(/*this*/ ref EventSinkImpl e, ж<v1.Event> @event) {
    return e.Interface.UpdateWithEventNamespace(@event);
}

internal static partial (ж<v1.Event>, error) Patch⁔(/*this*/ ref EventSinkImpl e, ж<v1.Event> @event, slice<byte> data) {
    return e.Interface.PatchWithEventNamespace(@event, data);
}

} // end v1_package

/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.kubernetes.typed.core.v1;

using context = context_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using core = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.client_go;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

internal static (ж<v1.Event>, error) CreateWithEventNamespace⁔(/*this*/ ref fakeEvents c, ж<v1.Event> @event) {
    return c.CreateWithEventNamespaceWithContext(context.Background(), @event);
}

internal static (ж<v1.Event>, error) CreateWithEventNamespaceWithContext⁔(/*this*/ ref fakeEvents c, context.Context _, ж<v1.Event> @event) {
    core.CreateActionImpl action = new(nil);
    if (c.Namespace() != ""u8) {
        action = core.NewCreateAction(c.Resource(), c.Namespace(), new v1.EventжObject(@event));
    } else {
        action = core.NewCreateAction(c.Resource(), @event.of(v1.Event.ᏑObjectMeta).GetNamespace(), new v1.EventжObject(@event));
    }
    var (obj, err) = c.Fake.Value.Fake.Invokes(new testing_CreateActionImplᴠAction(action), new v1.EventжObject(@event));
    if (obj == nil) {
        return (default, err);
    }

    return (obj._<ж<v1.Event>>(), err);
}

internal static (ж<v1.Event>, error) UpdateWithEventNamespace⁔(/*this*/ ref fakeEvents c, ж<v1.Event> @event) {
    return c.UpdateWithEventNamespaceWithContext(context.Background(), @event);
}

internal static (ж<v1.Event>, error) UpdateWithEventNamespaceWithContext⁔(/*this*/ ref fakeEvents c, context.Context _, ж<v1.Event> @event) {
    core.UpdateActionImpl action = new(nil);
    if (c.Namespace() != ""u8) {
        action = core.NewUpdateAction(c.Resource(), c.Namespace(), new v1.EventжObject(@event));
    } else {
        action = core.NewUpdateAction(c.Resource(), @event.of(v1.Event.ᏑObjectMeta).GetNamespace(), new v1.EventжObject(@event));
    }
    var (obj, err) = c.Fake.Value.Fake.Invokes(new testing_UpdateActionImplᴠAction(action), new v1.EventжObject(@event));
    if (obj == nil) {
        return (default, err);
    }

    return (obj._<ж<v1.Event>>(), err);
}

internal static (ж<v1.Event>, error) PatchWithEventNamespace⁔(/*this*/ ref fakeEvents c, ж<v1.Event> @event, slice<byte> data) {
    return c.PatchWithEventNamespaceWithContext(context.Background(), @event, data);
}

internal static (ж<v1.Event>, error) PatchWithEventNamespaceWithContext⁔(/*this*/ ref fakeEvents c, context.Context _, ж<v1.Event> Ꮡevent, slice<byte> data) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    types.PatchType pt = types.StrategicMergePatchType;
    core.PatchActionImpl action = new(nil);
    if (c.Namespace() != ""u8) {
        action = core.NewPatchAction(c.Resource(), c.Namespace(), @event.Name, pt, data);
    } else {
        action = core.NewPatchAction(c.Resource(), Ꮡevent.of(v1.Event.ᏑObjectMeta).GetNamespace(), @event.Name, pt, data);
    }
    var (obj, err) = c.Fake.Value.Fake.Invokes(new testing_PatchActionImplᴠAction(action), new v1.EventжObject(Ꮡevent));
    if (obj == nil) {
        return (default, err);
    }

    return (obj._<ж<v1.Event>>(), err);
}

internal static (ж<v1.EventList>, error) Search⁔(/*this*/ ref fakeEvents c, ж<runtime.Scheme> scheme, runtime.Object objOrRef) {
    return c.SearchWithContext(context.Background(), scheme, objOrRef);
}

internal static (ж<v1.EventList>, error) SearchWithContext⁔(/*this*/ ref fakeEvents c, context.Context _, ж<runtime.Scheme> scheme, runtime.Object objOrRef) {
    core.ListActionImpl action = new(nil);
    if (c.Namespace() != ""u8) {
        action = core.NewListAction(c.Resource(), c.Kind(), c.Namespace(), new metav1.ListOptions());
    } else {
        action = core.NewListAction(c.Resource(), c.Kind(), v1.NamespaceDefault, new metav1.ListOptions());
    }
    var (obj, err) = c.Fake.Value.Fake.Invokes(new testing_ListActionImplᴠAction(action), new v1.EventListжObject(Ꮡ(new v1.EventList())));
    if (obj == nil) {
        return (default, err);
    }

    return (obj._<ж<v1.EventList>>(), err);
}

internal static fields.Selector GetFieldSelector⁔(/*this*/ ref fakeEvents c, ж<@string> involvedObjectName, ж<@string> involvedObjectNamespace, ж<@string> involvedObjectKind, ж<@string> involvedObjectUID) {
    var action = new core.GenericActionImpl();
    action.Verb = "get-field-selector";
    action.Resource = c.Resource();

    c.Fake.Value.Fake.Invokes(new testing_GenericActionImplᴠAction(action), default);
    return fields.Everything();
}

} // end fake_package

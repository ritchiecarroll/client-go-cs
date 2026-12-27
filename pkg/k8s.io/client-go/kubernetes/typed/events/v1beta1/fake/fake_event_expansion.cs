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

namespace go.k8s.io.client_go.kubernetes.typed.events.v1beta1;

using v1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using core = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

internal static (ж<v1beta1.Event>, error) CreateWithEventNamespace⁔(/*this*/ ref fakeEvents c, ж<v1beta1.Event> @event) {
    var action = core.NewRootCreateAction(c.Resource(), new v1beta1.EventжObject(@event));
    if (c.Namespace() != ""u8) {
        action = core.NewCreateAction(c.Resource(), c.Namespace(), new v1beta1.EventжObject(@event));
    }
    var (obj, err) = c.Fake.Value.Fake.Invokes(new testing_CreateActionImplᴠAction(action), new v1beta1.EventжObject(@event));
    if (obj == nil) {
        return (default, err);
    }

    return (obj._<runtime.Object, ж<v1beta1.Event>>(), err);
}

internal static (ж<v1beta1.Event>, error) UpdateWithEventNamespace⁔(/*this*/ ref fakeEvents c, ж<v1beta1.Event> @event) {
    var action = core.NewRootUpdateAction(c.Resource(), new v1beta1.EventжObject(@event));
    if (c.Namespace() != ""u8) {
        action = core.NewUpdateAction(c.Resource(), c.Namespace(), new v1beta1.EventжObject(@event));
    }
    var (obj, err) = c.Fake.Value.Fake.Invokes(new testing_UpdateActionImplᴠAction(action), new v1beta1.EventжObject(@event));
    if (obj == nil) {
        return (default, err);
    }

    return (obj._<runtime.Object, ж<v1beta1.Event>>(), err);
}

internal static (ж<v1beta1.Event>, error) PatchWithEventNamespace⁔(/*this*/ ref fakeEvents c, ж<v1beta1.Event> Ꮡevent, slice<byte> data) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    types.PatchType pt = types.StrategicMergePatchType;
    var action = core.NewRootPatchAction(c.Resource(), @event.Name, pt, data);
    if (c.Namespace() != ""u8) {
        action = core.NewPatchAction(c.Resource(), c.Namespace(), @event.Name, pt, data);
    }
    var (obj, err) = c.Fake.Value.Fake.Invokes(new testing_PatchActionImplᴠAction(action), new v1beta1.EventжObject(Ꮡevent));
    if (obj == nil) {
        return (default, err);
    }

    return (obj._<runtime.Object, ж<v1beta1.Event>>(), err);
}

} // end fake_package

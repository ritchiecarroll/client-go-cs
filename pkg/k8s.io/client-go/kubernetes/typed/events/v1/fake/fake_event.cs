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

namespace go.k8s.io.client_go.kubernetes.typed.events.v1;

using v1 = global::go.k8s.io.api.events.v1_package;
using eventsv1 = global::go.k8s.io.client_go.applyconfigurations.events.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedeventsv1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeEvents {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.events.v1_package.Event>, ж<k8s.io.api.events.v1_package.EventList>, ж<k8s.io.client_go.applyconfigurations.events.v1_package.EventApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.events.v1_package.Event>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.events.v1_package.EventList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.events.v1_package.EventApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeEventsV1> Fake;
}

internal static typedeventsv1.EventInterface newFakeEvents(ж<FakeEventsV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("events");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("Event");
    return new fakeEventsжEventInterface(Ꮡ(new fakeEvents(
        gentype.NewFakeClientWithListAndApply<ж<v1.Event>, ж<v1.EventList>, ж<eventsv1.EventApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.Event>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.EventList>>, gentype.namedObjectΔshapeDyn<ж<eventsv1.EventApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeEvents.func1")] () => Ꮡ(new v1.Event()),
            [GoFunc("newFakeEvents.func2")] () => Ꮡ(new v1.EventList()),
            [GoFunc("newFakeEvents.func3")] (ж<v1.EventList> dst, ж<v1.EventList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeEvents.func4")] (ж<v1.EventList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeEvents.func5")] (ж<v1.EventList> list, slice<ж<v1.Event>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package

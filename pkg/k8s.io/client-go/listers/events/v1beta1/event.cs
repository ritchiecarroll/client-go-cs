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

namespace go.k8s.io.client_go.listers.events;

using eventsv1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.events.v1beta1_package;

partial class v1beta1_package {

partial interface EventLister {
    (slice<ж<eventsv1beta1.Event>> ret, error err) List(labels.Selector selector);
    EventNamespaceLister Events(@string @namespace);
}

partial struct eventLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.events.v1beta1_package.Event>> ResourceIndexer;
}

public static EventLister NewEventLister(cache.Indexer indexer) {
    return new eventListerжEventLister(Ꮡ(new eventLister(listers.New<ж<eventsv1beta1.Event>, listers.runtimeꓸObjectΔshapeDyn<ж<eventsv1beta1.Event>>>(indexer, eventsv1beta1.Resource("event")))));
}

internal static EventNamespaceLister Events⁔(/*this*/ ref eventLister s, @string @namespace) {
    return new eventNamespaceLister(listers.NewNamespaced<ж<eventsv1beta1.Event>, listers.runtimeꓸObjectΔshapeDyn<ж<eventsv1beta1.Event>>>(s.ResourceIndexer, @namespace));
}

partial interface EventNamespaceLister {
    (slice<ж<eventsv1beta1.Event>> ret, error err) List(labels.Selector selector);
    (ж<eventsv1beta1.Event>, error) Get(@string name);
}

partial struct eventNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.events.v1beta1_package.Event>> ResourceIndexer;
}

} // end v1beta1_package

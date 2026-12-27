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

namespace go.k8s.io.client_go.listers.apps;

using appsv1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.apps.v1beta1_package;

partial class v1beta1_package {

partial interface ControllerRevisionLister {
    (slice<ж<appsv1beta1.ControllerRevision>> ret, error err) List(labels.Selector selector);
    ControllerRevisionNamespaceLister ControllerRevisions(@string @namespace);
}

partial struct controllerRevisionLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.apps.v1beta1_package.ControllerRevision>> ResourceIndexer;
}

public static ControllerRevisionLister NewControllerRevisionLister(cache.Indexer indexer) {
    return new controllerRevisionListerжControllerRevisionLister(Ꮡ(new controllerRevisionLister(listers.New<ж<appsv1beta1.ControllerRevision>, listers.runtimeꓸObjectΔshapeDyn<ж<appsv1beta1.ControllerRevision>>>(indexer, appsv1beta1.Resource("controllerrevision")))));
}

internal static ControllerRevisionNamespaceLister ControllerRevisions⁔(/*this*/ ref controllerRevisionLister s, @string @namespace) {
    return new controllerRevisionNamespaceLister(listers.NewNamespaced<ж<appsv1beta1.ControllerRevision>, listers.runtimeꓸObjectΔshapeDyn<ж<appsv1beta1.ControllerRevision>>>(s.ResourceIndexer, @namespace));
}

partial interface ControllerRevisionNamespaceLister {
    (slice<ж<appsv1beta1.ControllerRevision>> ret, error err) List(labels.Selector selector);
    (ж<appsv1beta1.ControllerRevision>, error) Get(@string name);
}

partial struct controllerRevisionNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.apps.v1beta1_package.ControllerRevision>> ResourceIndexer;
}

} // end v1beta1_package

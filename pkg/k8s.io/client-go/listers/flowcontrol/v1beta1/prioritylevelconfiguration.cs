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

namespace go.k8s.io.client_go.listers.flowcontrol;

using flowcontrolv1beta1 = global::go.k8s.io.api.flowcontrol.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.flowcontrol.v1beta1_package;

partial class v1beta1_package {

partial interface PriorityLevelConfigurationLister {
    (slice<ж<flowcontrolv1beta1.PriorityLevelConfiguration>> ret, error err) List(labels.Selector selector);
    (ж<flowcontrolv1beta1.PriorityLevelConfiguration>, error) Get(@string name);
}

partial struct priorityLevelConfigurationLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.flowcontrol.v1beta1_package.PriorityLevelConfiguration>> ResourceIndexer;
}

public static PriorityLevelConfigurationLister NewPriorityLevelConfigurationLister(cache.Indexer indexer) {
    return new priorityLevelConfigurationListerжPriorityLevelConfigurationLister(Ꮡ(new priorityLevelConfigurationLister(listers.New<ж<flowcontrolv1beta1.PriorityLevelConfiguration>, listers.runtimeꓸObjectΔshapeDyn<ж<flowcontrolv1beta1.PriorityLevelConfiguration>>>(indexer, flowcontrolv1beta1.Resource("prioritylevelconfiguration")))));
}

} // end v1beta1_package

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

using flowcontrolv1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;

partial class v1beta2_package {

partial interface FlowSchemaLister {
    (slice<ж<flowcontrolv1beta2.FlowSchema>> ret, error err) List(labels.Selector selector);
    (ж<flowcontrolv1beta2.FlowSchema>, error) Get(@string name);
}

partial struct flowSchemaLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>> ResourceIndexer;
}

public static FlowSchemaLister NewFlowSchemaLister(cache.Indexer indexer) {
    return new flowSchemaListerжFlowSchemaLister(Ꮡ(new flowSchemaLister(listers.New<ж<flowcontrolv1beta2.FlowSchema>, listers.runtimeꓸObjectΔshapeDyn<ж<flowcontrolv1beta2.FlowSchema>>>(indexer, flowcontrolv1beta2.Resource("flowschema")))));
}

} // end v1beta2_package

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

namespace go.k8s.io.client_go.listers.resource;

using resourcev1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.resource.v1beta1_package;

partial class v1beta1_package {

partial interface ResourceClaimTemplateLister {
    (slice<ж<resourcev1beta1.ResourceClaimTemplate>> ret, error err) List(labels.Selector selector);
    ResourceClaimTemplateNamespaceLister ResourceClaimTemplates(@string @namespace);
}

partial struct resourceClaimTemplateLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.resource.v1beta1_package.ResourceClaimTemplate>> ResourceIndexer;
}

public static ResourceClaimTemplateLister NewResourceClaimTemplateLister(cache.Indexer indexer) {
    return new resourceClaimTemplateListerжResourceClaimTemplateLister(Ꮡ(new resourceClaimTemplateLister(listers.New<ж<resourcev1beta1.ResourceClaimTemplate>, listers.runtimeꓸObjectΔshapeDyn<ж<resourcev1beta1.ResourceClaimTemplate>>>(indexer, resourcev1beta1.Resource("resourceclaimtemplate")))));
}

internal static ResourceClaimTemplateNamespaceLister ResourceClaimTemplates⁔(/*this*/ ref resourceClaimTemplateLister s, @string @namespace) {
    return new resourceClaimTemplateNamespaceLister(listers.NewNamespaced<ж<resourcev1beta1.ResourceClaimTemplate>, listers.runtimeꓸObjectΔshapeDyn<ж<resourcev1beta1.ResourceClaimTemplate>>>(s.ResourceIndexer, @namespace));
}

partial interface ResourceClaimTemplateNamespaceLister {
    (slice<ж<resourcev1beta1.ResourceClaimTemplate>> ret, error err) List(labels.Selector selector);
    (ж<resourcev1beta1.ResourceClaimTemplate>, error) Get(@string name);
}

partial struct resourceClaimTemplateNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.resource.v1beta1_package.ResourceClaimTemplate>> ResourceIndexer;
}

} // end v1beta1_package

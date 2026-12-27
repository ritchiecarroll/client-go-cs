/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internalversion_package {

partial struct ListOptions {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta;
    public labels.Selector LabelSelector;
    public fields.Selector FieldSelector;
    public bool Watch;
    public bool AllowWatchBookmarks;
    public @string ResourceVersion;
    public metav1.ResourceVersionMatch ResourceVersionMatch;
    public ж<int64> TimeoutSeconds;
    public int64 Limit;
    public @string Continue;
    public ж<bool> SendInitialEvents;
    public @string ShardSelector;
}

partial struct List {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta;
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta;
    public slice<runtime.Object> Items;
}

} // end internalversion_package

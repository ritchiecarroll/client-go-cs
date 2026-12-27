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

namespace go.k8s.io.apimachinery.pkg;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using testapigroup = global::go.k8s.io.apimachinery.pkg.apis.testapigroup_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.testapigroup.v1_package;
using Δruntime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using apiserializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis;
using global::go.k8s.io.apimachinery.pkg.apis.testapigroup;
using global::go.k8s.io.apimachinery.pkg.runtime;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;

partial class test_package {

partial struct List {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta;
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta;
    public slice<Δruntime.Object> Items;
}

partial struct ListV1 {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Δruntime.RawExtension> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

public static partial (ж<Δruntime.Scheme>, apiserializer.CodecFactory) TestScheme() {
    var internalGV = new schema.GroupVersion(Group: "", Version: Δruntime.APIVersionInternal);
    var externalGV = new schema.GroupVersion(Group: "", Version: "v1");
    var scheme = Δruntime.NewScheme();

    scheme.AddKnownTypes(internalGV,
        new testapigroup.CarpжObject(Ꮡ(new testapigroup.Carp())),
        new testapigroup.CarpListжObject(Ꮡ(new testapigroup.CarpList())),
        new ListжObject(Ꮡ(new List())));
    scheme.AddKnownTypes(externalGV,
        new v1.CarpжObject(Ꮡ(new v1.Carp())),
        new v1.CarpListжObject(Ꮡ(new v1.CarpList())),
        new ListжObject(Ꮡ(new List())));
    utilruntime.Must(testapigroup.AddToScheme(scheme));
    utilruntime.Must(v1.AddToScheme(scheme));

    var codecs = apiserializer.NewCodecFactory(scheme);
    return (scheme, codecs);
}

} // end test_package

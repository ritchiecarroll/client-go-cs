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

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class v1beta1_package {

public static readonly @string GroupName = "meta.k8s.io"u8;

public static readonly ж<schema.GroupVersion> ᏑSchemeGroupVersion = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: GroupName, Version: "v1beta1"));
public static ref schema.GroupVersion SchemeGroupVersion => ref ((StaticBox<schema.GroupVersion>)ᏑSchemeGroupVersion).ValueSlot;

public static schema.GroupKind Kind(@string kind) {
    return SchemeGroupVersion.WithKind(kind).GroupKind();
}

public static error AddMetaToScheme(ж<runtime.Scheme> Ꮡscheme) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    scheme.AddKnownTypes(SchemeGroupVersion,
        new v1.TableжObject(Ꮡ(new Table())),
        new v1.TableOptionsжObject(Ꮡ(new TableOptions())),
        new v1.PartialObjectMetadataжObject(Ꮡ(new PartialObjectMetadata())),
        new PartialObjectMetadataListжObject(Ꮡ(new PartialObjectMetadataList())));

    return default;
}

public static error RegisterConversions(ж<runtime.Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddGeneratedConversionFunc((ж<PartialObjectMetadataList>)nil, (ж<v1.PartialObjectMetadataList>)nil, [GoFunc("RegisterConversions.func1")] (any a, any b, conversion.Scope scope) => Convert_v1beta1_PartialObjectMetadataList_To_v1_PartialObjectMetadataList(a._<ж<PartialObjectMetadataList>>(), b._<ж<v1.PartialObjectMetadataList>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<v1.PartialObjectMetadataList>)nil, (ж<PartialObjectMetadataList>)nil, [GoFunc("RegisterConversions.func2")] (any a, any b, conversion.Scope scope) => Convert_v1_PartialObjectMetadataList_To_v1beta1_PartialObjectMetadataList(a._<ж<v1.PartialObjectMetadataList>>(), b._<ж<PartialObjectMetadataList>>(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

} // end v1beta1_package

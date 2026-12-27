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

using @unsafe = unsafe_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1beta1_package {

public static error Convert_Slice_string_To_v1beta1_IncludeObjectPolicy(ж<slice<@string>> Ꮡin, ж<IncludeObjectPolicy> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (len(@in) > 0) {
        @out = (IncludeObjectPolicy)(@in)[0];
    }
    return default;
}

public static error Convert_v1beta1_PartialObjectMetadataList_To_v1_PartialObjectMetadataList(ж<PartialObjectMetadataList> Ꮡin, ж<v1.PartialObjectMetadataList> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ListMeta = @in.ListMeta;
    @out.Items = ~Ꮡin.ᏑItems;
    return default;
}

public static error Convert_v1_PartialObjectMetadataList_To_v1beta1_PartialObjectMetadataList(ж<v1.PartialObjectMetadataList> Ꮡin, ж<PartialObjectMetadataList> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ListMeta = @in.ListMeta;
    @out.Items = ~Ꮡin.ᏑItems;
    return default;
}

} // end v1beta1_package

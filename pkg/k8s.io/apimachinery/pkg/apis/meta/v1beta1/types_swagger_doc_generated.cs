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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1beta1_package {

internal static map<@string, @string> map_PartialObjectMetadataList = new map<@string, @string>{
    [""] = "PartialObjectMetadataList contains a list of objects containing only their metadata.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "items contains each of the included items."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PartialObjectMetadataList _) {
    return map_PartialObjectMetadataList;
}

} // end v1beta1_package

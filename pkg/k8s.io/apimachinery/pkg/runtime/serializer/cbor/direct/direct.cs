/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.runtime.serializer.cbor;

using modes = go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal.modes_package;
using github.com.fxamacker.cbor.v2;
using go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal;

partial class direct_package {

public static (slice<byte>, error) Marshal(any src) {
    return modes.Encode.Marshal(src);
}

public static partial error Unmarshal(slice<byte> src, any dst) {
    return modes.Decode.Unmarshal(src, dst);
}

public static partial (@string, error) Diagnose(slice<byte> src) {
    return modes.Diagnostic.Diagnose(src);
}

} // end direct_package

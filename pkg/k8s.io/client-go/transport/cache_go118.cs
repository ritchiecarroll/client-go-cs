/*
Copyright 2022 The Kubernetes Authors.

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

namespace go.k8s.io.client_go;

partial class transport_package {

internal static Action _ᴛ4ʗ;
internal static void initᴛ_ᴛ4ʗ() { _ᴛ4ʗ = isCacheKeyComparable<tlsCacheKey>; }

internal static void isCacheKeyComparable<K>()
    where K : /* k8s.io/client-go/transport.tlsCacheKey */ new()
{
    _ = (Action)(isComparable<K>);
}

internal static void isComparable<T>() { }

} // end transport_package

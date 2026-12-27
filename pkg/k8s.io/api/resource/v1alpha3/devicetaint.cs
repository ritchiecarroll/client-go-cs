/*
Copyright 2025 The Kubernetes Authors.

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

namespace go.k8s.io.api.resource;

using fmt = fmt_package;

partial class v1alpha3_package {

internal static fmt.Stringer _ᴛ1ʗ = new DeviceTaint();

internal static @string String⁔(/*this*/ DeviceTaint t) {
    if (len(t.Effect) == 0) {
        if (len(t.Value) == 0) {
            return fmt.Sprintf("%v"u8, t.Key);
        }
        return fmt.Sprintf("%v=%v:"u8, t.Key, t.Value);
    }
    if (len(t.Value) == 0) {
        return fmt.Sprintf("%v:%v"u8, t.Key, t.Effect);
    }
    return fmt.Sprintf("%v=%v:%v"u8, t.Key, t.Value, t.Effect);
}

} // end v1alpha3_package

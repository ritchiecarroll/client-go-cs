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

namespace go.k8s.io.client_go.tools;

partial class clientcmd_package {

partial struct transformingStringValue {
    internal ж<@string> target;
    internal Func<@string, (@string, error)> transformer;
}

internal static ж<transformingStringValue> newTransformingStringValue(@string val, ж<@string> Ꮡtarget, Func<@string, (@string, error)> transformer) {
    ref var target = ref Ꮡtarget.DerefOrNull();

    target = val;
    return Ꮡ(new transformingStringValue(
        target: Ꮡtarget,
        transformer: transformer
    ));
}

internal static partial error Set⁔(/*this*/ ref transformingStringValue t, @string val) {
    (val, var err) = t.transformer(val);
    if (err != nil) {
        return err;
    }
    t.target.Value = val;
    return default;
}

internal static @string Type⁔(/*this*/ ref transformingStringValue t) {
    return "string";
}

internal static @string String⁔(/*this*/ ref transformingStringValue t) {
    return (@string)(t.target.Value);
}

} // end clientcmd_package

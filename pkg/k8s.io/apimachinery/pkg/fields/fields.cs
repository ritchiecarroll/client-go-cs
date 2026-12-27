/*
Copyright 2015 The Kubernetes Authors.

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

using sort = sort_package;
using strings = strings_package;

partial class fields_package {

partial interface Fields {
    bool /*exists*/ Has(@string field);
    @string /*value*/ Get(@string field);
}

partial struct Set /*map[@string, @string]*/;

internal static @string String⁔(/*this*/ Set ls) {
    var selector = new slice<@string>(0, len(ls));
    foreach (var (key, value) in ls) {
        selector = append(selector, key + "="u8 + value);
    }
    ((sort.StringSlice)selector).Sort();
    return strings.Join(selector, ",");
}

internal static bool Has⁔(/*this*/ Set ls, @string field) {
    var (_, exists) = ls[field, ꟷ];
    return exists;
}

internal static @string Get⁔(/*this*/ Set ls, @string field) {
    return ls[field];
}

internal static Selector AsSelector⁔(/*this*/ Set ls) {
    return SelectorFromSet(ls);
}

} // end fields_package

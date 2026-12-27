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

namespace go.k8s.io.apimachinery.pkg.api;

using strings = strings_package;

partial class operation_package {

partial struct Operation {
    public Type Type;
    public map<@string, bool> Options;
    public Request Request;
}

internal static (bool enabled, bool defined) HasOption⁔(/*this*/ Operation o, @string option) {
    bool enabled = default;
    bool defined = default;

    (enabled, defined) = o.Options[option, ꟷ];
    return (enabled, defined);
}

partial struct Request {
    public slice<@string> Subresources;
}

internal static @string SubresourcePath⁔(/*this*/ Request r) {
    if (len(r.Subresources) == 0) {
        return "/";
    }
    return "/"u8 + strings.Join(r.Subresources, "/");
}

partial struct Type /*num:uint32*/;

public static Type Create => /* iota */ 0;
public static Type Update => 1;

} // end operation_package

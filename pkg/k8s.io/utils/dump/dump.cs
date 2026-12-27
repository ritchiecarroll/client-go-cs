/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.utils;

using spew = github.com.davecgh.go_spew.spew_package;
using github.com.davecgh.go_spew;

partial class dump_package {

internal static ж<spew.ConfigState> prettyPrintConfig = Ꮡ(new spew.ConfigState(
    Indent: "  ",
    DisableMethods: true,
    DisablePointerAddresses: true,
    DisableCapacities: true
));

[GoLazy] partial class lazyᴛprettyPrintConfigForHash { internal static ж<spew.ConfigState> prettyPrintConfigForHash = Ꮡ(new spew.ConfigState(
    Indent: " ",
    SortKeys: true,
    DisableMethods: true,
    SpewKeys: true,
    DisablePointerAddresses: true,
    DisableCapacities: true
)); }

public static @string Pretty(any a) {
    return prettyPrintConfig.Sdump(a);
}

public static @string ForHash(any a) {
    return prettyPrintConfigForHash.Sprintf("%#v", a);
}

public static @string OneLine(any a) {
    return prettyPrintConfig.Sprintf("%#v", a);
}

} // end dump_package

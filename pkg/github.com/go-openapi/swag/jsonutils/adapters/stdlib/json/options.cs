// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils.adapters.stdlib;

partial class json_package {

internal static UntypedInt defaultMaxNestingDepth => 10000;

public delegate options Option(options o);

public partial struct options {
    internal nint maxNestingDepth;
}

internal static options buildOptions(options o, slice<Option> opts) {
    foreach (var (_, apply) in range(opts)) {
        o = apply(o);
    }

    return o;
}

internal static nint maxDepth⁔(/*this*/ options o) {
    if (o.maxNestingDepth <= 0) {
        return defaultMaxNestingDepth;
    }

    return o.maxNestingDepth;
}

public static Option WithMaxNestingDepth(nint depth) {
    return [GoFunc("WithMaxNestingDepth.func1")] (options o) => {
        o.maxNestingDepth = depth;

        return o;
    };
}

} // end json_package

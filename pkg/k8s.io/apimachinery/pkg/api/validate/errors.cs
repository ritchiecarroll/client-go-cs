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

namespace go.k8s.io.apimachinery.pkg.api;

using context = context_package;
using errors = errors_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using ꓸꓸꓸfieldꓸNormalizationRule = variadic<global::go.k8s.io.apimachinery.pkg.util.validation.field_package.NormalizationRule>;

partial class validate_package {

partial struct allDeclarativeEnforcedKeyType {
}

internal static allDeclarativeEnforcedKeyType allDeclarativeEnforcedKey = new allDeclarativeEnforcedKeyType();

public static context.Context WithAllDeclarativeEnforcedForTest(context.Context ctx) {
    return context.WithValue(ctx, allDeclarativeEnforcedKey, true);
}

public static partial bool AllDeclarativeEnforced(context.Context ctx) {
    if (ctx == nil) {
        return false;
    }
    return AreEqual(ctx.Value(allDeclarativeEnforcedKey), true);
}

public static field.ErrorList FilterCoveredHandwrittenErrors(context.Context ctx, field.ErrorList imperativeErrs, field.ErrorList enforcedDeclarativeErrs, bool betaEnabled, params ꓸꓸꓸfieldꓸNormalizationRule rulesʗp) {
    var rules = rulesʗp.slice();

    ref var matcher = ref heap<field.ErrorMatcher>(new field.ErrorMatcher().ByType().ByOrigin().RequireOriginWhenInvalid().ByFieldNormalized(rules), out var Ꮡmatcher);
    var allDeclarativeEnforced = AllDeclarativeEnforced(ctx);
    var enforcedDeclarativeErrsʗ1 = enforcedDeclarativeErrs;
    var matcherʗ1 = matcher;
    return imperativeErrs.Filter([GoFunc("FilterCoveredHandwrittenErrors.func1")] (error e) => {
        ref var fe = ref heap<ж<field.Error>>(out var Ꮡfe);
        if (!errors.As(e, Ꮡfe) || !fe.CoveredByDeclarative) {
            return false;
        }
        if (allDeclarativeEnforced) {
            return true;
        }
        foreach (var (_, dErr) in range<ж<field.Error>>(enforcedDeclarativeErrsʗ1)) {
            if (dErr.IsBeta() && matcherʗ1.Matches(fe, dErr)) {
                return true;
            }
        }
        return false;
    });
}

public static field.ErrorList FilterEnforcedDeclarativeErrors(context.Context ctx, field.ErrorList declarativeErrs, bool betaEnabled) {
    var enforcedDeclarativeErrs = new field.ErrorList(0, len(declarativeErrs));
    var allDeclarativeEnforced = AllDeclarativeEnforced(ctx);
    foreach (var (_, dvErr) in range<ж<field.Error>>(declarativeErrs)) {
        switch (ᐧ) {
        case {} when allDeclarativeEnforced: {
            enforcedDeclarativeErrs = append(enforcedDeclarativeErrs, dvErr);
            break;
        }
        case {} when dvErr.Type == field.ErrorTypeInternal: {
            enforcedDeclarativeErrs = append(enforcedDeclarativeErrs, dvErr);
            break;
        }
        case {} when dvErr.IsBeta(): {
            if (betaEnabled) {
                enforcedDeclarativeErrs = append(enforcedDeclarativeErrs, dvErr);
            }
            break;
        }
        case {} when !dvErr.IsAlpha(): {
            enforcedDeclarativeErrs = append(enforcedDeclarativeErrs, dvErr);
            break;
        }}

    }
    return enforcedDeclarativeErrs;
}

} // end validate_package

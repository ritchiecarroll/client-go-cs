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

namespace go.k8s.io.apimachinery.pkg.util;

using errors = go.errors_package;
using fmt = fmt_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using go;
using go.k8s.io.apimachinery.pkg.util;
using ꓸꓸꓸMatcher = variadic<errors_package.Matcher>;

partial class errors_package {

partial struct MessageCountMap /*map[@string, nint]*/;

partial interface Aggregate :
    error
{
    slice<error> Errors();
    bool Is(error _);
}

public static Aggregate NewAggregate(slice<error> errlist) {
    if (len(errlist) == 0) {
        return default;
    }
    slice<error> errs = default;
    foreach (var (_, e) in range(errlist)) {
        if (e != nil) {
            errs = append(errs, e);
        }
    }
    if (len(errs) == 0) {
        return default;
    }
    return ((aggregate)errs);
}

partial struct aggregate /*[]error*/;

internal static @string Error⁔(/*this*/ aggregate agg) {
    if (len(agg) == 0) {
        return "";
    }
    if (len(agg) == 1) {
        return agg[0].Error();
    }
    var seenerrs = sets.NewString();
    @string result = "";
    var seenerrsʗ1 = seenerrs;
    agg.visit([GoFunc("aggregate.Error.func1")] (error err) => {
        @string msg = err.Error();
        if (seenerrsʗ1.Has(msg)) {
            return false;
        }
        seenerrsʗ1.Insert(msg);
        if (len(seenerrsʗ1) > 1) {
            result += ", "u8;
        }
        result += msg;
        return false;
    });
    if (len(seenerrs) == 1) {
        return result;
    }
    return "["u8 + result + "]"u8;
}

internal static bool Is⁔(/*this*/ aggregate agg, error target) {
    return agg.visit([GoFunc("aggregate.Is.func1")] (error err) => errors.Is(err, target));
}

internal static bool visit⁔(/*this*/ aggregate agg, Func<error, bool> f) {
    foreach (var (_, err) in range<error>(agg)) {
        switch (err.type()) {
        case aggregate errΔ1: {
            {
                var match = errΔ1.visit(f); if (match) {
                    return match;
                }
            }
            break;
        }
        case {} ΔerrΔ1 when ΔerrΔ1._<Aggregate>(out var errΔ1): {
            foreach (var (_, nestedErr) in range(errΔ1.Errors())) {
                var match = f(nestedErr); if (match) {
                    return match;
                }
            }
            break;
        }
        default: {
            var errΔ1 = err;
            {
                var match = f(errΔ1); if (match) {
                    return match;
                }
            }
            break;
        }}
    }

    return false;
}

internal static slice<error> Errors⁔(/*this*/ aggregate agg) {
    return (slice<error>)agg;
}

public delegate bool Matcher(error _);

public static partial error FilterOut(error err, params ꓸꓸꓸMatcher fnsʗp) {
    var fns = fnsʗp.slice();

    if (err == nil) {
        return default;
    }
    var (agg, ok) = err._<Aggregate>(ᐧ); if (ok) {
        return NewAggregate(filterErrors(agg.Errors(), fns.ꓸꓸꓸ));
    }
    if (!matchesError(err, fns.ꓸꓸꓸ)) {
        return err;
    }
    return default;
}

internal static bool matchesError(error err, params ꓸꓸꓸMatcher fnsʗp) {
    var fns = fnsʗp.sslice();

    foreach (var (_, fn) in range(fns)) {
        if (fn(err)) {
            return true;
        }
    }
    return false;
}

internal static slice<error> filterErrors(slice<error> list, params ꓸꓸꓸMatcher fnsʗp) {
    var fns = fnsʗp.slice();

    var result = slice<error>([]);
    foreach (var (_, err) in range(list)) {
        var r = FilterOut(err, fns.ꓸꓸꓸ);
        if (r != nil) {
            result = append(result, r);
        }
    }
    return result;
}

public static Aggregate Flatten(Aggregate agg) {
    var result = slice<error>([]);
    if (agg == nil) {
        return default;
    }
    foreach (var (_, err) in range(agg.Errors())) {
        var (a, ok) = err._<Aggregate>(ᐧ); if (ok) {
            var r = Flatten(a);
            if (r != nil) {
                result = appendꓸꓸꓸ(result, r.Errors());
            }
        } else {
            if (err != nil) {
                result = append(result, err);
            }
        }
    }
    return NewAggregate(result);
}

public static Aggregate CreateAggregateFromMessageCountMap(MessageCountMap m) {
    if (m == nil) {
        return default;
    }
    var result = new slice<error>(0, len(m));
    foreach (var (errStr, count) in m) {
        @string countStr = default;
        if (count > 1) {
            countStr = fmt.Sprintf(" (repeated %v times)"u8, count);
        }
        result = append(result, fmt.Errorf("%v%v"u8, errStr, countStr));
    }
    return NewAggregate(result);
}

public static error Reduce(error err) {
    var (agg, ok) = err._<Aggregate>(ᐧ); if (ok && err != nil) {
        switch (len(agg.Errors())) {
        case 1: {
            return agg.Errors()[0];
        }
        case 0: {
            return default;
        }}

    }
    return err;
}

public static partial Aggregate AggregateGoroutines(params variadic<Func<error>> funcsʗp) {
    var funcs = funcsʗp.sslice();

    var errChan = new channel<error>(len(funcs));
    foreach (var (_, f) in range(funcs)) {
        var errChanʗ1 = errChan;
        goǃ([GoFunc("AggregateGoroutines.func1")] (Func<error> fΔ1) => {
            errChanʗ1.ᐸꟷ(fΔ1());
        }, f);
    }
    var errs = new slice<error>(0);
    for (nint i = 0; i < cap(errChan); i++) {
        var err = ᐸꟷ(errChan); if (err != nil) {
            errs = append(errs, err);
        }
    }
    return NewAggregate(errs);
}

public static error ErrPreconditionViolated = errors.New("precondition is violated");

} // end errors_package

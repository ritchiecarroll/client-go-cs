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

namespace go.k8s.io.apimachinery.pkg.util.validation;

using fmt = fmt_package;
using reflect = reflect_package;
using regexp = regexp_package;
using strings = strings_package;
using io = io_package;
using ꓸꓸꓸany = variadic<any>;

partial class field_package {

partial struct NormalizationRule {
    public ж<regexp.Regexp> Regexp;
    public @string Replacement;
}

partial struct ErrorMatcher {
    internal bool matchType;
    internal bool matchField;
    internal bool matchValue;
    internal bool matchOrigin;
    internal Func<@string, @string, bool> matchDetail;
    internal bool requireOriginWhenInvalid;
    internal bool matchValidationStabilityLevel;
    internal bool matchSource;
    internal bool matchAncestorShortCircuit;
    internal bool matchShortCircuit;
    internal slice<NormalizationRule> normalizationRules;
}

internal static bool isChildPath(@string parent, @string child) {
    if (len(parent) == 0) {
        return false;
    }
    if (len(child) <= len(parent)) {
        return false;
    }
    if (child.slice(0, len(parent)) != parent) {
        return false;
    }
    var sep = child[len(parent)];
    return sep == '.' || sep == '[';
}

internal static partial bool Matches⁔(/*this*/ ErrorMatcher m, ж<Error> Ꮡwant, ж<Error> Ꮡgot) {
    ref var want = ref Ꮡwant.DerefOrNull();
    ref var got = ref Ꮡgot.DerefOrNull();

    @string gotField = got.Field;
    if (want.Field != gotField) {
        gotField = m.normalizePath(gotField);
    }
    if (m.matchAncestorShortCircuit) {
        if (got.ShortCircuit && (isChildPath(gotField, want.Field) || isChildPath(got.Field, want.Field))) {
            return true;
        }
    }

    if (m.matchType && want.Type != got.Type) {
        return false;
    }
    if (m.matchField && want.Field != gotField) {
        return false;
    }
    if (m.matchValue && !reflect.DeepEqual(want.BadValue, got.BadValue)) {
        return false;
    }

    if (m.matchOrigin) {
        if (want.Origin != got.Origin) {
            return false;
        }
        if (m.requireOriginWhenInvalid && want.Type == ErrorTypeInvalid) {
            if (want.Origin == ""u8 || got.Origin == ""u8) {
                return false;
            }
        }
    }
    if (m.matchDetail != nil && !m.matchDetail(want.Detail, got.Detail)) {
        return false;
    }
    if (m.matchValidationStabilityLevel && want.ValidationStabilityLevel != got.ValidationStabilityLevel) {
        return false;
    }
    if (m.matchSource && want.FromImperative != got.FromImperative) {
        return false;
    }
    if (m.matchShortCircuit && want.ShortCircuit != got.ShortCircuit) {
        return false;
    }

    return true;
}

internal static @string normalizePath⁔(/*this*/ ErrorMatcher m, @string path) {
    foreach (var (_, rule) in range(m.normalizationRules)) {
        @string normalized = rule.Regexp.ReplaceAllString(path, rule.Replacement);
        if (normalized != path) {
            return normalized;
        }
    }
    return path;
}

internal static @string Render⁔(/*this*/ ErrorMatcher m, ж<Error> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    ref var buf = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡbuf);

    [GoFunc("ErrorMatcher.Render.func1")] void comma() {
        if (Ꮡbuf.Value.Len() > 0) {
            Ꮡbuf.WriteString(", ");
        }
    }

    if (m.matchType) {
        comma();
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "Type=%q"u8, e.Type);
    }
    if (m.matchField) {
        comma();
        @string normalized = m.normalizePath(e.Field); if (normalized != e.Field) {
            fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "Field=%q (aka %q)"u8, normalized, e.Field);
        } else {
            fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "Field=%q"u8, e.Field);
        }
    }
    if (m.matchValue) {
        comma();
        var (s, ok) = e.BadValue._<@string>(ᐧ); if (ok) {
            fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "Value=%q"u8, s);
        } else {
            var rv = reflect.ValueOf(e.BadValue);
            if (rv.Kind() == reflect.Pointer && !rv.IsNil()) {
                rv = rv.Elem();
            }
            if (rv.IsValid() && rv.CanInterface()) {
                fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "Value=%v"u8, rv.Interface());
            } else {
                fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "Value=%v"u8, e.BadValue);
            }
        }
    }
    if (m.matchOrigin || m.requireOriginWhenInvalid && e.Type == ErrorTypeInvalid) {
        comma();
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "Origin=%q"u8, e.Origin);
    }
    if (m.matchDetail != nil) {
        comma();
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "Detail=%q"u8, e.Detail);
    }
    if (m.matchValidationStabilityLevel) {
        comma();
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "ValidationStabilityLevel=%s"u8, e.ValidationStabilityLevel);
    }
    if (m.matchSource) {
        comma();
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "FromImperative=%t"u8, e.FromImperative);
    }
    if (m.matchShortCircuit) {
        comma();
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "ShortCircuit=%t"u8, e.ShortCircuit);
    }
    return "{"u8 + buf.String() + "}"u8;
}

internal static ErrorMatcher Exactly⁔(/*this*/ ErrorMatcher m) {
    return m.ByType().ByField().ByValue().ByOrigin().ByDetailExact();
}

internal static ErrorMatcher ByType⁔(/*this*/ ErrorMatcher m) {
    m.matchType = true;
    return m;
}

internal static ErrorMatcher ByField⁔(/*this*/ ErrorMatcher m) {
    m.matchField = true;
    return m;
}

internal static ErrorMatcher ByFieldNormalized⁔(/*this*/ ErrorMatcher m, slice<NormalizationRule> rules) {
    m.matchField = true;
    m.normalizationRules = rules;
    return m;
}

internal static ErrorMatcher ByValue⁔(/*this*/ ErrorMatcher m) {
    m.matchValue = true;
    return m;
}

internal static ErrorMatcher ByOrigin⁔(/*this*/ ErrorMatcher m) {
    m.matchOrigin = true;
    return m;
}

internal static ErrorMatcher RequireOriginWhenInvalid⁔(/*this*/ ErrorMatcher m) {
    m.requireOriginWhenInvalid = true;
    return m;
}

internal static ErrorMatcher BySource⁔(/*this*/ ErrorMatcher m) {
    m.matchSource = true;
    return m;
}

internal static ErrorMatcher MatchAncestorShortCircuit⁔(/*this*/ ErrorMatcher m) {
    m.matchAncestorShortCircuit = true;
    return m;
}

internal static ErrorMatcher MatchShortCircuit⁔(/*this*/ ErrorMatcher m) {
    m.matchShortCircuit = true;
    return m;
}

internal static ErrorMatcher ByValidationStabilityLevel⁔(/*this*/ ErrorMatcher m) {
    m.matchValidationStabilityLevel = true;
    return m;
}

internal static ErrorMatcher ByDetailExact⁔(/*this*/ ErrorMatcher m) {
    m.matchDetail = [GoFunc("ErrorMatcher.ByDetailExact.func1")] (@string want, @string got) => got == want;
    return m;
}

internal static ErrorMatcher ByDetailSubstring⁔(/*this*/ ErrorMatcher m) {
    m.matchDetail = [GoFunc("ErrorMatcher.ByDetailSubstring.func1")] (@string want, @string got) => strings.Contains(got, want);
    return m;
}

internal static ErrorMatcher ByDetailRegexp⁔(/*this*/ ErrorMatcher m) {
    m.matchDetail = [GoFunc("ErrorMatcher.ByDetailRegexp.func1")] (@string want, @string got) => regexp.MustCompile(want).MatchString(got);
    return m;
}

partial interface TestIntf {
    void Helper();
    void Errorf(@string format, params ꓸꓸꓸany argsʗp);
}

internal static void Test⁔(/*this*/ ErrorMatcher m, TestIntf tb, ErrorList want, ErrorList got) {
    tb.Helper();

    if (m.matchAncestorShortCircuit) {
        tb.Errorf("matchAncestorShortCircuit is not supported for test");
    }
    var exactly = m.Exactly();

    var seen = new map<@string, bool>{};
    foreach (var (_, g) in range<ж<Error>>(got)) {
        @string key = exactly.Render(g);
        if (seen[key]) {
            tb.Errorf("exact duplicate error:\n%s", key);
        }
        seen[key] = true;
    }

    var remaining = got;
    foreach (var (_, w) in range<ж<Error>>(want)) {
        var tmp = new ErrorList(0, len(remaining));
        var matched = false;
        foreach (var (i, g) in range<ж<Error>>(remaining)) {
            if (m.Matches(w, g)) {
                matched = true;
                if (m.matchOrigin && w.Origin != ""u8) {
                    continue;
                } else {
                    tmp = appendꓸꓸꓸ(tmp, remaining.slice(i + 1));
                    break;
                }
            } else {
                tmp = append(tmp, g);
            }
        }
        if (!matched) {
            tb.Errorf("expected an error matching:\n%s", m.Render(w));
        }
        remaining = tmp;
    }
    if (len(remaining) > 0) {
        foreach (var (_, e) in range<ж<Error>>(remaining)) {
            tb.Errorf("unmatched error:\n%s", exactly.Render(e));
        }
    }
}

} // end field_package

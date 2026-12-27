// SPDX-FileCopyrightText: Copyright (c) 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using errors = errors_package;
using url = net.url_package;
using strings = strings_package;
using Δjsonpointer = go.github.com.go_openapi.jsonpointer_package;
using @internal = go.github.com.go_openapi.jsonreference.internal_package;
using go.github.com.go_openapi;
using go.github.com.go_openapi.jsonreference;
using net;

partial class jsonreference_package {

internal static readonly @string fragmentRune = @"#"u8;

public static error ErrChildURL = errors.New("child url is nil");

partial struct Ref {
    internal ж<url.URL> referenceURL;
    internal Δjsonpointer.Pointer referencePointer;
    public bool HasFullURL;
    public bool HasURLPathOnly;
    public bool HasFragmentOnly;
    public bool HasFileScheme;
    public bool HasFullFilePath;
}

public static (Ref, error) New(@string jsonReferenceString) {
    Ref r = default;
    var err = r.parse(jsonReferenceString);
    return (r, err);
}

public static Ref MustCreateRef(@string @ref) {
    var (r, err) = New(@ref);
    if (err != nil) {
        throw panic(err);
    }

    return r;
}

internal static ж<url.URL> GetURL⁔(/*this*/ ref Ref r) {
    return r.referenceURL;
}

internal static ж<Δjsonpointer.Pointer> GetPointer⁔(/*this*/ ж<Ref> Ꮡr) {
    return Ꮡr.ᏑreferencePointer;
}

internal static @string String⁔(/*this*/ ref Ref r) {
    if (r.referenceURL != nil) {
        return r.referenceURL.String();
    }

    if (r.HasFragmentOnly) {
        return fragmentRune + r.referencePointer.String();
    }

    return r.referencePointer.String();
}

internal static bool IsRoot⁔(/*this*/ ref Ref r) {
    return r.referenceURL != nil && !r.IsCanonical() && !r.HasURLPathOnly && r.referenceURL.Fragment == ""u8;
}

internal static bool IsCanonical⁔(/*this*/ ref Ref r) {
    return (r.HasFileScheme && r.HasFullFilePath) || (!r.HasFileScheme && r.HasFullURL);
}

internal static (ж<Ref>, error) Inherits⁔(/*this*/ ref Ref r, Ref childʗp) {
    ref var child = ref heap(childʗp, out var Ꮡchild);

    var childURL = child.GetURL();
    var parentURL = r.GetURL();
    if (childURL == nil) {
        return (default, ErrChildURL);
    }
    if (parentURL == nil) {
        return (Ꮡchild, default);
    }

    ref var @ref = ref heap<Ref>(out var Ꮡref);
    (@ref, var err) = New(parentURL.ResolveReference(childURL).String());
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡref, default);
}

internal static error parse⁔(/*this*/ ref Ref r, @string jsonReferenceString) {
    var (parsed, err) = url.Parse(jsonReferenceString);
    if (err != nil) {
        return err;
    }

    @internal.NormalizeURL(parsed);

    r.referenceURL = parsed;
    var refURL = r.referenceURL;

    if (refURL.Scheme != ""u8 && refURL.Host != ""u8) {
        r.HasFullURL = true;
    } else {
        if (refURL.Path != ""u8) {
            r.HasURLPathOnly = true;
        } else if (refURL.RawQuery == ""u8 && refURL.Fragment != ""u8) {
            r.HasFragmentOnly = true;
        }
    }

    r.HasFileScheme = refURL.Scheme == "file"u8;
    r.HasFullFilePath = strings.HasPrefix(refURL.Path, "/");

    (r.referencePointer, _) = Δjsonpointer.New(refURL.Fragment);

    return default;
}

} // end jsonreference_package

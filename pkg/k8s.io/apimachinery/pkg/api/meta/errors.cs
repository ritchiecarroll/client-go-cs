/*
Copyright 2014 The Kubernetes Authors.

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

using errors = errors_package;
using fmt = fmt_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;

partial class meta_package {

partial struct AmbiguousResourceError {
    public schema.GroupVersionResource PartialResource;
    public slice<schema.GroupVersionResource> MatchingResources;
    public slice<schema.GroupVersionKind> MatchingKinds;
}

internal static @string Error⁔(/*this*/ ref AmbiguousResourceError e) {
    switch (ᐧ) {
    case {} when len(e.MatchingKinds) > 0 && len(e.MatchingResources) > 0: {
        return fmt.Sprintf("%v matches multiple resources %v and kinds %v"u8, e.PartialResource, e.MatchingResources, e.MatchingKinds);
    }
    case {} when len(e.MatchingKinds) is > 0: {
        return fmt.Sprintf("%v matches multiple kinds %v"u8, e.PartialResource, e.MatchingKinds);
    }
    case {} when len(e.MatchingResources) is > 0: {
        return fmt.Sprintf("%v matches multiple resources %v"u8, e.PartialResource, e.MatchingResources);
    }}

    return fmt.Sprintf("%v matches multiple resources or kinds"u8, e.PartialResource);
}

internal static bool Is⁔(/*this*/ ref AmbiguousResourceError _Δp0, error target) {
    var (_, ok) = target._<ж<AmbiguousResourceError>>(ᐧ);
    return ok;
}

partial struct AmbiguousKindError {
    public schema.GroupVersionKind PartialKind;
    public slice<schema.GroupVersionResource> MatchingResources;
    public slice<schema.GroupVersionKind> MatchingKinds;
}

internal static @string Error⁔(/*this*/ ref AmbiguousKindError e) {
    switch (ᐧ) {
    case {} when len(e.MatchingKinds) > 0 && len(e.MatchingResources) > 0: {
        return fmt.Sprintf("%v matches multiple resources %v and kinds %v"u8, e.PartialKind, e.MatchingResources, e.MatchingKinds);
    }
    case {} when len(e.MatchingKinds) is > 0: {
        return fmt.Sprintf("%v matches multiple kinds %v"u8, e.PartialKind, e.MatchingKinds);
    }
    case {} when len(e.MatchingResources) is > 0: {
        return fmt.Sprintf("%v matches multiple resources %v"u8, e.PartialKind, e.MatchingResources);
    }}

    return fmt.Sprintf("%v matches multiple resources or kinds"u8, e.PartialKind);
}

internal static bool Is⁔(/*this*/ ref AmbiguousKindError _Δp0, error target) {
    var (_, ok) = target._<ж<AmbiguousKindError>>(ᐧ);
    return ok;
}

public static bool IsAmbiguousError(error err) {
    if (err == nil) {
        return false;
    }
    return errors.Is(err, new AmbiguousResourceErrorжerror(Ꮡ(new AmbiguousResourceError()))) || errors.Is(err, new AmbiguousKindErrorжerror(Ꮡ(new AmbiguousKindError())));
}

partial struct NoResourceMatchError {
    public schema.GroupVersionResource PartialResource;
}

internal static @string Error⁔(/*this*/ ref NoResourceMatchError e) {
    return fmt.Sprintf("no matches for %v"u8, e.PartialResource);
}

internal static bool Is⁔(/*this*/ ref NoResourceMatchError _Δp0, error target) {
    var (_, ok) = target._<ж<NoResourceMatchError>>(ᐧ);
    return ok;
}

partial struct NoKindMatchError {
    public schema.GroupKind GroupKind;
    public slice<@string> SearchedVersions;
}

internal static @string Error⁔(/*this*/ ref NoKindMatchError e) {
    var searchedVersions = sets.NewString();
    foreach (var (_, v) in range(e.SearchedVersions)) {
        searchedVersions.Insert(new schema.GroupVersion(Group: e.GroupKind.Group, Version: v).String());
    }

    switch (len(searchedVersions)) {
    case 0: {
        return fmt.Sprintf("no matches for kind %q in group %q"u8, e.GroupKind.Kind, e.GroupKind.Group);
    }
    case 1: {
        var evalᴛ1 = searchedVersions.List();
        return fmt.Sprintf("no matches for kind %q in version %q"u8, e.GroupKind.Kind, evalᴛ1[0]);
    }
    default: {
        var evalᴛ2 = searchedVersions.List();
        return fmt.Sprintf("no matches for kind %q in versions %q"u8, e.GroupKind.Kind, evalᴛ2);
    }}

}

internal static bool Is⁔(/*this*/ ref NoKindMatchError _Δp0, error target) {
    var (_, ok) = target._<ж<NoKindMatchError>>(ᐧ);
    return ok;
}

public static bool IsNoMatchError(error err) {
    if (err == nil) {
        return false;
    }
    return errors.Is(err, new NoResourceMatchErrorжerror(Ꮡ(new NoResourceMatchError()))) || errors.Is(err, new NoKindMatchErrorжerror(Ꮡ(new NoKindMatchError())));
}

} // end meta_package

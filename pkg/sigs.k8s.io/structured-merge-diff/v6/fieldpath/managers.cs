/*
Copyright 2018 The Kubernetes Authors.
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

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using fmt = fmt_package;
using strings = strings_package;
using io = io_package;

partial class fieldpath_package {

partial struct APIVersion /*@string*/;

partial interface VersionedSet {
    ж<Set> Set();
    APIVersion APIVersion();
    bool Applied();
}

partial struct versionedSet {
    internal ж<Set> set;
    internal APIVersion apiVersion;
    internal bool applied;
}

public static VersionedSet NewVersionedSet(ж<Set> set, APIVersion apiVersion, bool applied) {
    return new versionedSet(
        set: set,
        apiVersion: apiVersion,
        applied: applied
    );
}

internal static ж<Set> Set⁔(/*this*/ versionedSet v) {
    return v.set;
}

internal static APIVersion APIVersion⁔(/*this*/ versionedSet v) {
    return v.apiVersion;
}

internal static bool Applied⁔(/*this*/ versionedSet v) {
    return v.applied;
}

partial struct ManagedFields /*map[@string, VersionedSet]*/;

internal static bool ΔEquals⁔(/*this*/ ManagedFields lhs, ManagedFields rhs) {
    if (len(lhs) != len(rhs)) {
        return false;
    }

    foreach (var (manager, left) in lhs) {
        var (right, ok) = rhs[manager, ꟷ];
        if (!ok) {
            return false;
        }
        if (left.APIVersion() != right.APIVersion() || left.Applied() != right.Applied()) {
            return false;
        }
        if (!left.Set().ΔEquals(right.Set())) {
            return false;
        }
    }
    return true;
}

internal static ManagedFields Copy⁔(/*this*/ ManagedFields lhs) {
    var copy = new ManagedFields(new map<@string, VersionedSet>{});
    foreach (var (manager, set) in lhs) {
        copy[manager] = set;
    }
    return copy;
}

internal static ManagedFields Difference⁔(/*this*/ ManagedFields lhs, ManagedFields rhs) {
    var diff = new ManagedFields(new map<@string, VersionedSet>{});

    foreach (var (manager, left) in lhs) {
        var (right, ok) = rhs[manager, ꟷ];
        if (!ok) {
            if (!left.Set().Empty()) {
                diff[manager] = left;
            }
            continue;
        }

        if (left.APIVersion() != right.APIVersion()) {
            diff[manager] = right;
            continue;
        }

        var newSet = left.Set().Difference(right.Set()).Union(right.Set().Difference(left.Set()));
        if (!newSet.Empty()) {
            diff[manager] = NewVersionedSet(newSet, right.APIVersion(), false);
        }
    }

    foreach (var (manager, set) in rhs) {
        var (_, ok) = lhs[manager, ꟷ]; if (ok) {
            continue;
        }
        if (!set.Set().Empty()) {
            diff[manager] = set;
        }
    }

    return diff;
}

internal static @string String⁔(/*this*/ ManagedFields lhs) {
    ref var s = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡs);
    foreach (var (k, v) in lhs) {
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡs), "%s:\n"u8, k);
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡs), "- Applied: %v\n"u8, v.Applied());
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡs), "- APIVersion: %v\n"u8, v.APIVersion());
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡs), "- Set: %v\n"u8, v.Set().OrTypedNil());
    }
    return s.String();
}

} // end fieldpath_package

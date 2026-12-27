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

namespace go.k8s.io.apimachinery.pkg.test;

using fmt = fmt_package;
using regexp = regexp_package;
using sort = sort_package;
using strings = strings_package;
using sync = sync_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using field = go.k8s.io.apimachinery.pkg.util.validation.field_package;
using go.k8s.io.apimachinery.pkg.runtime;
using go.k8s.io.apimachinery.pkg.util;
using go.k8s.io.apimachinery.pkg.util.validation;
using io = io_package;

partial class coverage_package {

partial struct Rule {
    public @string ErrorType;
    public @string Origin;
}

partial struct FieldRules /*map[@string, slice<Rule>]*/;

partial struct ruleKey {
    internal schema.GroupVersionKind gvk;
    internal @string path;
    internal @string errorType;
    internal @string origin;
}

internal static ж<regexp.Regexp> indexKeyRe = regexp.MustCompile(@"\[[^\]]+\]");

internal static readonly ж<sync.Mutex> ᏑrulesMu = new StaticBox<sync.Mutex>(default(sync.Mutex));
internal static ref sync.Mutex rulesMu => ref ((StaticBox<sync.Mutex>)ᏑrulesMu).ValueSlot;
internal static sets.Set<ruleKey> declared = sets.New<ruleKey>();
internal static sets.Set<ruleKey> observed = sets.New<ruleKey>();
internal static @string nilPathString = (((ж<field.Path>)nil)).String();

public static void RegisterDeclaredRules(schema.GroupVersionKind gvk, FieldRules rules) { GoFrame ᒐ = default; try {
    ᏑrulesMu.Lock();
    defer(ᏑrulesMu.Unlock, ref ᒐ);
    foreach (var (path, rs) in rules) {
        foreach (var (_, r) in range(rs)) {
            declared.Insert(new ruleKey(gvk: gvk, path: path, errorType: r.ErrorType, origin: r.Origin));
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void RecordObservedRules(schema.GroupVersionKind gvk, field.ErrorList errs) { GoFrame ᒐ = default; try {
    ᏑrulesMu.Lock();
    defer(ᏑrulesMu.Unlock, ref ᒐ);
    foreach (var (_, e) in range<ж<field.Error>>(errs)) {
        @string path = e.Field;
        if (path == nilPathString) {
            path = "";
        }
        path = indexKeyRe.ReplaceAllString(path, "[*]");
        observed.Insert(new ruleKey(gvk: gvk, path: path, errorType: ((@string)e.Type), origin: e.Origin));
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static error AssertDeclarativeCoverage() {
    ᏑrulesMu.Lock();
    var uncovered = declared.Difference(observed).UnsortedList();
    ᏑrulesMu.Unlock();
    if (len(uncovered) == 0) {
        return default;
    }
    return fmt.Errorf("%d uncovered declarative-validation rules:\n%s"u8, len(uncovered), formatUncovered(uncovered));
}

internal static @string formatUncovered(slice<ruleKey> uncovered) {
    var gvksToRules = new map<schema.GroupVersionKind, slice<ruleKey>>{};
    foreach (var (_, k) in range(uncovered)) {
        gvksToRules[k.gvk] = append(gvksToRules[k.gvk], k);
    }
    var gvks = new slice<schema.GroupVersionKind>(0, len(gvksToRules));
    foreach (var (gvk, _) in gvksToRules) {
        gvks = append(gvks, gvk);
    }
    var gvksʗ1 = gvks;
    sort.Slice(gvks, [GoFunc("formatUncovered.func1")] (nint i, nint j) => {
        if (gvksʗ1[i].Group != gvksʗ1[j].Group) {
            return gvksʗ1[i].Group < gvksʗ1[j].Group;
        }
        if (gvksʗ1[i].Version != gvksʗ1[j].Version) {
            return gvksʗ1[i].Version < gvksʗ1[j].Version;
        }
        return gvksʗ1[i].Kind < gvksʗ1[j].Kind;
    });
    ref var sb = ref heap(new strings.Builder(), out var Ꮡsb);
    foreach (var (_, gvk) in range(gvks)) {
        @string gv = gvk.Group + "/"u8 + gvk.Version;
        if (gvk.Group == ""u8) {
            gv = gvk.Version;
        }
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡsb), "%s, Kind=%s:\n"u8, gv, gvk.Kind);
        var keys = gvksToRules[gvk];
        var keysʗ1 = keys;
        sort.Slice(keys, [GoFunc("formatUncovered.func2")] (nint i, nint j) => {
            if (keysʗ1[i].path != keysʗ1[j].path) {
                return keysʗ1[i].path < keysʗ1[j].path;
            }
            if (keysʗ1[i].errorType != keysʗ1[j].errorType) {
                return keysʗ1[i].errorType < keysʗ1[j].errorType;
            }
            return keysʗ1[i].origin < keysʗ1[j].origin;
        });
        foreach (var (_, k) in range(keys)) {
            if (k.origin != ""u8) {
                fmt.Fprintf(new strings_BuilderжWriter(Ꮡsb), "  %s  %s origin=%q\n"u8, k.path, k.errorType, k.origin);
            } else {
                fmt.Fprintf(new strings_BuilderжWriter(Ꮡsb), "  %s  %s\n"u8, k.path, k.errorType);
            }
        }
    }
    return sb.String();
}

} // end coverage_package

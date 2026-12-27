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
using sort = sort_package;
using strings = strings_package;
using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;

partial class merge_package {

partial struct Conflict {
    public @string Manager;
    public fieldpath.Path Path;
}

internal static error _ᴛ1ʗ = new Conflict();

internal static @string Error⁔(/*this*/ Conflict c) {
    return fmt.Sprintf("conflict with %q: %v"u8, c.Manager, c.Path);
}

internal static bool ΔEquals⁔(/*this*/ Conflict c, Conflict c2) {
    if (c.Manager != c2.Manager) {
        return false;
    }
    return c.Path.ΔEquals(c2.Path);
}

partial struct Conflicts /*[]Conflict*/;

internal static error _ᴛ2ʗ = new Conflicts(new Conflict[]{}.slice());

internal static @string Error⁔(/*this*/ Conflicts conflicts) {
    if (len(conflicts) == 1) {
        return conflicts[0].Error();
    }

    var m = new map<@string, slice<fieldpath.Path>>{};
    foreach (var (_, conflict) in range<Conflict>(conflicts)) {
        m[conflict.Manager] = append(m[conflict.Manager], conflict.Path);
    }

    var managers = slice<@string>([]);
    foreach (var (manager, _) in m) {
        managers = append(managers, manager);
    }

    sort.Strings(managers);

    var messages = slice<@string>([]);
    foreach (var (_, manager) in range(managers)) {
        messages = append(messages, fmt.Sprintf("conflicts with %q:"u8, manager));
        foreach (var (_, path) in range(m[manager])) {
            messages = append(messages, fmt.Sprintf("- %v"u8, path));
        }
    }
    return strings.Join(messages, "\n");
}

internal static bool ΔEquals⁔(/*this*/ Conflicts c, Conflicts c2) {
    if (len(c) != len(c2)) {
        return false;
    }
    foreach (var i in range(len(c))) {
        if (!c[i].ΔEquals(c2[i])) {
            return false;
        }
    }
    return true;
}

internal static ж<fieldpath.Set> ToSet⁔(/*this*/ Conflicts c) {
    var set = fieldpath.NewSet();
    foreach (var (_, conflict) in range(((slice<Conflict>)c))) {
        set.Insert(conflict.Path);
    }
    return set;
}

public static Conflicts ConflictsFromManagers(fieldpath.ManagedFields sets) {
    ref var conflicts = ref heap<slice<Conflict>>(slice<Conflict>([]), out var Ꮡconflicts);

    foreach (var (manager, set) in sets) {
        set.Set().Iterate([GoFunc("ConflictsFromManagers.func1")] (fieldpath.Path p) => {
            var evalᴛ1 = p.Copy();
            Ꮡconflicts.ValueSlot = append(Ꮡconflicts.ValueSlot, new Conflict(
                Manager: manager,
                Path: evalᴛ1
            ));
        });
    }

    return conflicts;
}

} // end merge_package

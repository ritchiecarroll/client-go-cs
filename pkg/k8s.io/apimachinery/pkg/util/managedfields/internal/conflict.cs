/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using json = encoding.json_package;
using fmt = fmt_package;
using sort = sort_package;
using strings = strings_package;
using time = time_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using merge = sigs.k8s.io.structured_merge_diff.v6.merge_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.api;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

public static ж<errors.StatusError> NewConflictError(merge.Conflicts conflicts) {
    var causes = slice<metav1.StatusCause>([]);
    foreach (var (_, conflict) in range<merge.Conflict>(conflicts)) {
        causes = append(causes, new metav1.StatusCause(
            Type: metav1.CauseTypeFieldManagerConflict,
            Message: fmt.Sprintf("conflict with %v"u8, printManager(conflict.Manager)),
            Field: conflict.Path.String()
        ));
    }
    return errors.NewApplyConflict(causes, getConflictMessage(conflicts));
}

internal static @string getConflictMessage(merge.Conflicts conflicts) {
    if (len(conflicts) == 1) {
        return fmt.Sprintf("Apply failed with 1 conflict: conflict with %v: %v"u8, printManager(conflicts[0].Manager), conflicts[0].Path);
    }

    var m = new map<@string, slice<fieldpath.Path>>{};
    foreach (var (_, conflict) in range<merge.Conflict>(conflicts)) {
        m[conflict.Manager] = append(m[conflict.Manager], conflict.Path);
    }

    var uniqueManagers = slice<@string>([]);
    foreach (var (manager, _) in m) {
        uniqueManagers = append(uniqueManagers, manager);
    }

    sort.Strings(uniqueManagers);

    var messages = slice<@string>([]);
    foreach (var (_, manager) in range(uniqueManagers)) {
        messages = append(messages, fmt.Sprintf("conflicts with %v:"u8, printManager(manager)));
        foreach (var (_, path) in range(m[manager])) {
            messages = append(messages, fmt.Sprintf("- %v"u8, path));
        }
    }
    return fmt.Sprintf("Apply failed with %d conflicts: %s"u8, len(conflicts), strings.Join(messages, "\n"));
}

internal static @string printManager(@string manager) {
    var encodedManager = Ꮡ(new metav1.ManagedFieldsEntry());
    var err = json.Unmarshal(slice<byte>(manager), encodedManager.OrTypedNil()); if (err != nil) {
        return fmt.Sprintf("%q"u8, manager);
    }
    @string managerStr = fmt.Sprintf("%q"u8, encodedManager.Manager);
    if (encodedManager.Subresource != ""u8) {
        managerStr = fmt.Sprintf("%s with subresource %q"u8, managerStr, encodedManager.Subresource);
    }
    if (encodedManager.Operation == metav1.ManagedFieldsOperationUpdate) {
        if (encodedManager.Time == nil) {
            return fmt.Sprintf("%s using %v"u8, managerStr, encodedManager.APIVersion);
        }
        var evalᴛ1 = encodedManager.Time.Value.ΔTime.UTC();
        var evalᴛ2 = evalᴛ1.Format(time.RFC3339);
        return fmt.Sprintf("%s using %v at %v"u8, managerStr, encodedManager.APIVersion, evalᴛ2);
    }
    return managerStr;
}

} // end internal_package

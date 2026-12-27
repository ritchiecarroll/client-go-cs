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

namespace go.k8s.io.apimachinery.pkg.api.meta;

using time = time_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using duration = global::go.k8s.io.apimachinery.pkg.util.duration_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class table_package {

public static (slice<metav1.TableRow>, error) MetaToTableRow(runtime.Object obj, Func<runtime.Object, metav1.Object, @string, @string, (slice<any>, error)> rowFn) {
    if (meta.IsListType(obj)) {
        ref var rowsΔ1 = ref heap<slice<metav1.TableRow>>(new slice<metav1.TableRow>(0, 16), out var ᏑrowsΔ1);
        var errΔ1 = meta.EachListItem(obj, [GoFunc("MetaToTableRow.func1")] error (runtime.Object objΔ1) => {
            var (nestedRows, errΔ2) = MetaToTableRow(objΔ1, rowFn);
            if (errΔ2 != nil) {
                return errΔ2;
            }
            ᏑrowsΔ1.ValueSlot = appendꓸꓸꓸ(ᏑrowsΔ1.ValueSlot, nestedRows);
            return default;
        });
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        return (rowsΔ1, default);
    }

    var rows = new slice<metav1.TableRow>(0, 1);
    var (m, err) = meta.Accessor(obj);
    if (err != nil) {
        return (default, err);
    }
    var row = new metav1.TableRow(
        Object: new runtime.RawExtension(Object: obj)
    );
    (row.Cells, err) = rowFn(obj, m, m.GetName(), ConvertToHumanReadableDateType(m.GetCreationTimestamp()));
    if (err != nil) {
        return (default, err);
    }
    rows = append(rows, row);
    return (rows, default);
}

public static @string ConvertToHumanReadableDateType(metav1.Time timestampʗp) {
    ref var timestamp = ref heap(timestampʗp, out var Ꮡtimestamp);

    if (Ꮡtimestamp.IsZero()) {
        return "<unknown>";
    }
    return duration.HumanDuration(time.Since(timestamp.ΔTime));
}

} // end table_package

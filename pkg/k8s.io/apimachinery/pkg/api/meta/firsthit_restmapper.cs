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

using fmt = fmt_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using utilerrors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using errors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using ꓸꓸꓸstring = variadic<@string>;

partial class meta_package {

internal static ResettableRESTMapper _ᴛ1ʗ = new FirstHitRESTMapperжResettableRESTMapper(Ꮡ(new FirstHitRESTMapper()));

partial struct FirstHitRESTMapper {
    /*embed*/ public MultiRESTMapper MultiRESTMapper;
}

internal static @string String⁔(/*this*/ FirstHitRESTMapper m) {
    return fmt.Sprintf("FirstHitRESTMapper{\n\t%v\n}"u8, m.MultiRESTMapper);
}

internal static (schema.GroupVersionResource, error) ResourceFor⁔(/*this*/ FirstHitRESTMapper m, schema.GroupVersionResource resource) {
    var errors = slice<error>([]);
    foreach (var (_, t) in range<RESTMapper>(m.MultiRESTMapper)) {
        var (ret, err) = t.ResourceFor(resource);
        if (err == nil) {
            return (ret, default);
        }
        errors = append(errors, err);
    }

    return (new schema.GroupVersionResource(), collapseAggregateErrors(errors));
}

internal static (schema.GroupVersionKind, error) KindFor⁔(/*this*/ FirstHitRESTMapper m, schema.GroupVersionResource resource) {
    var errors = slice<error>([]);
    foreach (var (_, t) in range<RESTMapper>(m.MultiRESTMapper)) {
        var (ret, err) = t.KindFor(resource);
        if (err == nil) {
            return (ret, default);
        }
        errors = append(errors, err);
    }

    return (new schema.GroupVersionKind(), collapseAggregateErrors(errors));
}

internal static (ж<RESTMapping>, error) RESTMapping⁔(/*this*/ FirstHitRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp.slice();

    var errors = slice<error>([]);
    foreach (var (_, t) in range<RESTMapper>(m.MultiRESTMapper)) {
        var (ret, err) = t.RESTMapping(gk, versions.ꓸꓸꓸ);
        if (err == nil) {
            return (ret, default);
        }
        errors = append(errors, err);
    }

    return (default, collapseAggregateErrors(errors));
}

internal static void Reset⁔(/*this*/ FirstHitRESTMapper m) {
    m.MultiRESTMapper.Reset();
}

internal static error collapseAggregateErrors(slice<error> errors) {
    if (len(errors) == 0) {
        return default;
    }
    if (len(errors) == 1) {
        return errors[0];
    }

    var allNoMatchErrors = true;
    foreach (var (_, err) in range(errors)) {
        allNoMatchErrors = allNoMatchErrors && IsNoMatchError(err);
    }
    if (allNoMatchErrors) {
        return errors[0];
    }

    return utilerrors.NewAggregate(errors);
}

} // end meta_package

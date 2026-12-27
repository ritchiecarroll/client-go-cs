/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.runtime;

using context = context_package;
using testing = global::go.testing_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class testing_package {

public delegate void VersionValidationRunner(ж<testing.T> t, @string gv, field.ErrorList versionValidationErrors);

public static void RunValidationForEachVersion(ж<testing.T> t, ж<runtime.Scheme> scheme, map<@string, bool> options, runtime.Object unversioned, VersionValidationRunner fn, bool ignoreConversionErrors, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp;

    runValidation(t, scheme, options, unversioned, fn, ignoreConversionErrors, subresources.ꓸꓸꓸ);
}

public static void RunUpdateValidationForEachVersion(ж<testing.T> t, ж<runtime.Scheme> scheme, map<@string, bool> options, runtime.Object unversioned, runtime.Object unversionedOld, VersionValidationRunner fn, bool ignoreConversionErrors, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp;

    runUpdateValidation(t, scheme, options, unversioned, unversionedOld, fn, ignoreConversionErrors, subresources.ꓸꓸꓸ);
}

internal static void runValidation(ж<testing.T> t, ж<runtime.Scheme> Ꮡscheme, map<@string, bool> options, runtime.Object unversioned, VersionValidationRunner fn, bool ignoreConversionErrors, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var (unversionedGVKs, _, err) = scheme.ObjectKinds(unversioned);
    if (err != nil) {
        t.Fatal(err);
    }
    foreach (var (_, unversionedGVK) in range(unversionedGVKs)) {
        if (unversionedGVK.Version != runtime.APIVersionInternal) {
            continue;
        }
        var gvs = scheme.VersionsForGroupKind(unversionedGVK.GroupKind());
        foreach (var (_, vᴛ1) in range(gvs)) {
            ref var gv = ref heap(new k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion(), out var Ꮡgv);
            gv = vᴛ1;

            ref var gvk = ref heap<k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersionKind>(gv.WithKind(unversionedGVK.Kind), out var Ꮡgvk);
            var gvʗ1 = gv;
            var gvkʗ1 = gvk;
            var optionsʗ1 = options;
            var subresourcesʗ1 = subresources;
            t.Run(gvk.String(), [GoFunc("runValidation.func1")] (ж<testing.T> tΔ1) => {
                if (gvkʗ1.Version != runtime.APIVersionInternal) {
                    var (versioned, errΔ1) = Ꮡscheme.Value.New(gvkʗ1);
                    if (errΔ1 != nil) {
                        tΔ1.Fatal(errΔ1);
                    }
                    errΔ1 = Ꮡscheme.Value.Convert(unversioned, versioned, default);
                    if (ignoreConversionErrors && errΔ1 != nil) {
                        tΔ1.Skipf("Failed to convert object from internal type to %s: %v", gvkʗ1.Version, errΔ1);
                    } else if (errΔ1 != nil) {
                        tΔ1.Fatal(errΔ1);
                    }
                    fn(tΔ1, gvʗ1.String(), Ꮡscheme.Value.Validate(context.Background(), optionsʗ1, versioned, subresourcesʗ1.ꓸꓸꓸ));
                }
            });
        }
    }
}

internal static void runUpdateValidation(ж<testing.T> t, ж<runtime.Scheme> Ꮡscheme, map<@string, bool> options, runtime.Object unversionedNew, runtime.Object unversionedOld, VersionValidationRunner fn, bool ignoreConversionErrors, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var (unversionedGVKs, _, err) = scheme.ObjectKinds(unversionedNew);
    if (err != nil) {
        t.Fatal(err);
    }
    foreach (var (_, unversionedGVK) in range(unversionedGVKs)) {
        if (unversionedGVK.Version != runtime.APIVersionInternal) {
            continue;
        }
        var gvs = scheme.VersionsForGroupKind(unversionedGVK.GroupKind());
        foreach (var (_, vᴛ1) in range(gvs)) {
            ref var gv = ref heap(new k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion(), out var Ꮡgv);
            gv = vᴛ1;

            ref var gvk = ref heap<k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersionKind>(gv.WithKind(unversionedGVK.Kind), out var Ꮡgvk);
            var gvʗ1 = gv;
            var gvkʗ1 = gvk;
            var optionsʗ1 = options;
            var subresourcesʗ1 = subresources;
            t.Run(gvk.String(), [GoFunc("runUpdateValidation.func1")] (ж<testing.T> tΔ1) => {
                if (gvkʗ1.Version != runtime.APIVersionInternal) {
                    var (versionedNew, errΔ1) = Ꮡscheme.Value.New(gvkʗ1);
                    if (errΔ1 != nil) {
                        tΔ1.Fatal(errΔ1);
                    }
                    errΔ1 = Ꮡscheme.Value.Convert(unversionedNew, versionedNew, default);
                    if (ignoreConversionErrors && errΔ1 != nil) {
                        tΔ1.Skipf("Failed to convert object from internal type to %s: %v", gvkʗ1.Version, errΔ1);
                    } else if (errΔ1 != nil) {
                        tΔ1.Fatal(errΔ1);
                    }
                    runtime.Object versionedOld = default;
                    if (unversionedOld != nil) {
                        (versionedOld, errΔ1) = Ꮡscheme.Value.New(gvkʗ1);
                        if (errΔ1 != nil) {
                            tΔ1.Fatal(errΔ1);
                        }

                        errΔ1 = Ꮡscheme.Value.Convert(unversionedOld, versionedOld, default);
                        if (ignoreConversionErrors && errΔ1 != nil) {
                            tΔ1.Skipf("Failed to convert object from internal type to %s: %v", gvkʗ1.Version, errΔ1);
                        } else if (errΔ1 != nil) {
                            tΔ1.Fatal(errΔ1);
                        }
                    }

                    fn(tΔ1, gvʗ1.String(), Ꮡscheme.Value.ValidateUpdate(context.Background(), optionsʗ1, versionedNew, versionedOld, subresourcesʗ1.ꓸꓸꓸ));
                }
            });
        }
    }
}

} // end testing_package

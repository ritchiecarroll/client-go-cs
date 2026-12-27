/*
Copyright 2020 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta.internalversion;

using fmt = fmt_package;
using internalversion = global::go.k8s.io.apimachinery.pkg.apis.meta.internalversion_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class validation_package {

public static field.ErrorList ValidateListOptions(ж<internalversion.ListOptions> Ꮡoptions, bool isWatchListFeatureEnabled) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    if (options.Watch) {
        return validateWatchOptions(ref (Ꮡoptions).DerefOrNull(), isWatchListFeatureEnabled);
    }
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    metav1.ResourceVersionMatch match = options.ResourceVersionMatch; if (len(match) > 0) {
        if (len(options.ResourceVersion) == 0) {
            allErrs = append(allErrs, field.Forbidden(field.NewPath("resourceVersionMatch"), "resourceVersionMatch is forbidden unless resourceVersion is provided"));
        }
        if (len(options.Continue) > 0) {
            allErrs = append(allErrs, field.Forbidden(field.NewPath("resourceVersionMatch"), "resourceVersionMatch is forbidden when continue is provided"));
        }
        if (match != metav1.ResourceVersionMatchExact && match != metav1.ResourceVersionMatchNotOlderThan) {
            allErrs = append(allErrs, field.NotSupported(field.NewPath("resourceVersionMatch"), match, slice<@string>([(@string)metav1.ResourceVersionMatchExact, (@string)metav1.ResourceVersionMatchNotOlderThan, ""])));
        }
        if (match == metav1.ResourceVersionMatchExact && options.ResourceVersion == "0"u8) {
            allErrs = append(allErrs, field.Forbidden(field.NewPath("resourceVersionMatch"), "resourceVersionMatch \"exact\" is forbidden for resourceVersion \"0\""));
        }
    }
    if (options.SendInitialEvents != nil) {
        allErrs = append(allErrs, field.Forbidden(field.NewPath("sendInitialEvents"), "sendInitialEvents is forbidden for list"));
    }
    return allErrs;
}

internal static field.ErrorList validateWatchOptions(ref internalversion.ListOptions options, bool isWatchListFeatureEnabled) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    metav1.ResourceVersionMatch match = options.ResourceVersionMatch;
    if (options.SendInitialEvents != nil) {
        if (match != metav1.ResourceVersionMatchNotOlderThan) {
            allErrs = append(allErrs, field.Forbidden(field.NewPath("resourceVersionMatch"), fmt.Sprintf("sendInitialEvents requires setting resourceVersionMatch to %s"u8, metav1.ResourceVersionMatchNotOlderThan)));
        }
        if (!isWatchListFeatureEnabled) {
            allErrs = append(allErrs, field.Forbidden(field.NewPath("sendInitialEvents"), "sendInitialEvents is forbidden for watch unless the WatchList feature gate is enabled"));
        }
    }
    if (len(match) > 0) {
        if (options.SendInitialEvents == nil) {
            allErrs = append(allErrs, field.Forbidden(field.NewPath("resourceVersionMatch"), "resourceVersionMatch is forbidden for watch unless sendInitialEvents is provided"));
        }
        if (match != metav1.ResourceVersionMatchNotOlderThan) {
            allErrs = append(allErrs, field.NotSupported(field.NewPath("resourceVersionMatch"), match, slice<@string>([(@string)metav1.ResourceVersionMatchNotOlderThan])));
        }
        if (len(options.Continue) > 0) {
            allErrs = append(allErrs, field.Forbidden(field.NewPath("resourceVersionMatch"), "resourceVersionMatch is forbidden when continue is provided"));
        }
    }
    return allErrs;
}

} // end validation_package

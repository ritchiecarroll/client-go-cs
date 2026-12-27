/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using fmt = fmt_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using eventsv1 = global::go.k8s.io.api.events.v1_package;
using eventsv1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class events_package {

internal static map<schema.GroupVersion, @string> mapping = new map<schema.GroupVersion, @string>{
    [eventsv1.SchemeGroupVersion] = "regarding",
    [eventsv1beta1.SchemeGroupVersion] = "regarding",
    [corev1.SchemeGroupVersion] = "involvedObject"
};

public static (fields.Selector, error) GetFieldSelector(schema.GroupVersion eventsGroupVersion, schema.GroupVersionKind regardingGroupVersionKind, @string regardingName, types.UID regardingUID) {
    var field = new fields.Set(new map<@string, @string>{});

    var (_, ok) = mapping[eventsGroupVersion, ꟷ]; if (!ok) {
        return (default, fmt.Errorf("unknown version %v"u8, eventsGroupVersion));
    }
    @string prefix = mapping[eventsGroupVersion];

    if (len(regardingName) > 0) {
        field[prefix + ".name"u8] = regardingName;
    }

    if (len(regardingGroupVersionKind.Kind) > 0) {
        field[prefix + ".kind"u8] = regardingGroupVersionKind.Kind;
    }

    var regardingGroupVersion = regardingGroupVersionKind.GroupVersion();
    if (!regardingGroupVersion.Empty()) {
        field[prefix + ".apiVersion"u8] = regardingGroupVersion.String();
    }

    if (len(regardingUID) > 0) {
        field[prefix + ".uid"u8] = (@string)regardingUID;
    }

    return (field.AsSelector(), default);
}

} // end events_package

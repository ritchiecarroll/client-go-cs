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

namespace go.k8s.io.client_go.tools.record;

using fmt = fmt_package;
using http = net.http_package;
using uuid = github.com.google.uuid_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using apimachineryvalidation = global::go.k8s.io.apimachinery.pkg.api.validation_package;
using github.com.google;
using global::go.k8s.io.apimachinery.pkg.api;
using net;

partial class util_package {

public static bool ValidateEventType(@string eventtype) {
    switch (ᐧ) {
    case {} when eventtype == v1.EventTypeNormal || eventtype == v1.EventTypeWarning: {
        return true;
    }}

    return false;
}

public static bool IsKeyNotFoundError(error err) {
    var (statusErr, _) = err._<ж<errors.StatusError>>(ᐧ);

    return statusErr != nil && statusErr.Status().Code == http.StatusNotFound;
}

public static @string GenerateEventName(@string refName, int64 unixNano) {
    @string name = fmt.Sprintf("%s.%x"u8, refName, unixNano);
    var errs = apimachineryvalidation.NameIsDNSSubdomain(name, false); if (len(errs) > 0) {
        name = uuid.New().String();
    }
    return name;
}

} // end util_package

// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.jsonpointer;

using reflect = reflect_package;

partial class jsonname_package {

partial interface providerIface {
    (@string, bool) GetGoName(any subject, @string name);
    (@string, bool) GetGoNameForType(reflect.Type tpe, @string name);
}

} // end jsonname_package

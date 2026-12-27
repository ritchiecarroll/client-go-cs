// SPDX-FileCopyrightText: Copyright (c) 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using reflect = reflect_package;

partial class jsonpointer_package {

partial interface JSONPointable {
    (any, error) JSONLookup(@string key);
}

partial interface JSONSetable {
    error JSONSet(@string key, any value);
}

partial interface NameProvider {
    (@string, bool) GetGoName(any subject, @string name);
    (@string, bool) GetGoNameForType(reflect.Type tpe, @string name);
}

} // end jsonpointer_package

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

namespace go.k8s.io.client_go.tools;

using io = io_package;

partial class remotecommand_package {

partial struct readerWrapper {
    internal io.Reader reader;
}

internal static partial (nint, error) Read⁔(/*this*/ readerWrapper r, slice<byte> p) {
    return r.reader.Read(p);
}

} // end remotecommand_package
